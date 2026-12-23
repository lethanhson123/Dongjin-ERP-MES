using HelperMySQL;
using MESData.Model;

namespace Repository.Implement
{
    public class ProductionOrderOutputScheduleRepository : BaseRepository<ProductionOrderOutputSchedule>
    , IProductionOrderOutputScheduleRepository
    {
        private readonly Context.Context.Context _context;

        public ProductionOrderOutputScheduleRepository(Context.Context.Context context) : base(context)
        {
            _context = context;
        }
        public Task<long?> GetPlanIDByScheduleIDAsync(long scheduleID)
        {
            return _context.Set<ProductionOrderOutputSchedule>()
                .AsNoTracking()
                .Where(schedule => schedule.ID == scheduleID)
                .Select(schedule => schedule.ProductionOrderProductionPlanID)
                .FirstOrDefaultAsync();
        }

        public virtual async Task<int> UpdateActualByIDAsync(long ID)
        {
            var result = 0;
            var ProductionOrderOutputSchedule = await GetByIDAsync(ID);
            if (ProductionOrderOutputSchedule.ID > 0)
            {
                var MariaDBConectionString = GlobalHelper.MESConectionStringByCompanyID(ProductionOrderOutputSchedule.CompanyID.Value);
                var Listtrackmtim = new List<trackmtim>();
                var sql = @"SELECT * FROM tdpdmtim WHERE ProductionOrderOutputScheduleID=" + ProductionOrderOutputSchedule.ID;
                var ds = await MySQLHelper.FillDataSetBySQLAsync(MariaDBConectionString, sql);
                for (int i = 0; i < ds.Tables.Count; i++)
                {
                    DataTable dt = ds.Tables[i];
                    Listtrackmtim.AddRange(SQLHelper.ToList<trackmtim>(dt));
                }
                ProductionOrderOutputSchedule.QuantityActual = Listtrackmtim.Count;
                ProductionOrderOutputSchedule.QuantityGAP = ProductionOrderOutputSchedule.Quantity - ProductionOrderOutputSchedule.QuantityActual;
                result = await UpdateAsync(ProductionOrderOutputSchedule);

                var ProductionOrderProductionPlan = await _context.Set<ProductionOrderProductionPlan>().AsNoTracking().Where(o => o.ID == ProductionOrderOutputSchedule.ProductionOrderProductionPlanID).FirstOrDefaultAsync();
                if (ProductionOrderProductionPlan != null && ProductionOrderProductionPlan.ID > 0)
                {
                    var type = ProductionOrderProductionPlan.GetType();

                    for (int i = 1; i <= 105; i++)
                    {
                        string Index = i.ToString("D2");
                        var DateProp = type.GetProperty($"Date{Index}");
                        var QuantityActualProp = type.GetProperty($"QuantityActual{Index}");

                        if (DateProp != null)
                        {
                            var DateValue = (DateTime)DateProp.GetValue(ProductionOrderProductionPlan);
                            if (DateValue != null && DateValue.Date == ProductionOrderOutputSchedule.Begin.Value.Date)
                            {
                                QuantityActualProp.SetValue(ProductionOrderProductionPlan, ProductionOrderOutputSchedule.QuantityActual);
                            }
                        }
                    }
                    SQLHelper.InitializationQuantity00105<ProductionOrderProductionPlan>(ProductionOrderProductionPlan);
                    SQLHelper.InitializationQuantityActual00105<ProductionOrderProductionPlan>(ProductionOrderProductionPlan);
                    SQLHelper.InitializationQuantityGAP105<ProductionOrderProductionPlan>(ProductionOrderProductionPlan);

                    _context.Set<ProductionOrderProductionPlan>().Update(ProductionOrderProductionPlan);
                    result = await _context.SaveChangesAsync();
                }
            }
            return result;
        }
    }
}

