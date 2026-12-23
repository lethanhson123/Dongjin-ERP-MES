namespace Service.Implement
{
    public class IQC_NGService : BaseService<BOM, IBOMRepository>
    , IIQC_NGService
    {
        private readonly IBOMRepository _BOMRepository;
        private readonly IIQC_NGRepository _IQC_NGRepository;
        private readonly IWarehouseInputDetailBarcodeRepository _WarehouseInputDetailBarcodeRepository;

        public IQC_NGService(IBOMRepository bOMRepository, IIQC_NGRepository IQC_NGRepository, IWarehouseInputDetailBarcodeRepository warehouseInputDetailBarcodeRepository) : base(bOMRepository)
        {
            _BOMRepository = bOMRepository;
            _IQC_NGRepository = IQC_NGRepository;
            _WarehouseInputDetailBarcodeRepository = warehouseInputDetailBarcodeRepository;
        }
        public virtual async Task<BaseResult<IQC_NG>> GetByCompanyID_Begin_End_SearchStringToListAsync(BaseParameter<IQC_NG> BaseParameter)
        {
            var result = new BaseResult<IQC_NG>();
            result.List = new List<IQC_NG>();
            BaseParameter.DateBegin = BaseParameter.DateBegin ?? GlobalHelper.InitializationDateTime;
            BaseParameter.DateEnd = BaseParameter.DateEnd ?? GlobalHelper.InitializationDateTime;
            if (BaseParameter.CompanyID > 0)
            {
                if (!string.IsNullOrEmpty(BaseParameter.SearchString))
                {
                    BaseParameter.SearchString = BaseParameter.SearchString.Trim();
                    if (BaseParameter.SearchString.Contains("$$"))
                    {
                        var MariaDBConectionString = GlobalHelper.MESConectionStringByCompanyID(BaseParameter.CompanyID.Value);
                        switch (BaseParameter.CompanyID)
                        {
                            case 16:
                                result.List = await _IQC_NGRepository.GetByCondition(o => o.Barcode == BaseParameter.SearchString).ToListAsync();
                                break;
                            case 17:
                                string sql = @"select * from IQC_NG where Barcode='" + BaseParameter.ID + "'";
                                DataSet ds = MySQLHelper.FillDataSetBySQL(MariaDBConectionString, sql);
                                for (int i = 0; i < ds.Tables.Count; i++)
                                {
                                    DataTable dt = ds.Tables[i];
                                    result.List.AddRange(SQLHelper.ToList<IQC_NG>(dt));
                                }
                                break;
                        }
                    }
                }
                else
                {
                    var MariaDBConectionString = GlobalHelper.MESConectionStringByCompanyID(BaseParameter.CompanyID.Value);
                    switch (BaseParameter.CompanyID)
                    {
                        case 16:
                            result.List = await _IQC_NGRepository.GetByCondition(o => o.CreateDate != null && o.CreateDate.Value.Date >= BaseParameter.DateBegin.Value.Date && o.CreateDate.Value.Date <= BaseParameter.DateEnd.Value.Date).ToListAsync();
                            break;
                        case 17:
                            string sql = @"select * from IQC_NG where CreateDate between '" + BaseParameter.DateBegin.Value.ToString("yyyy-MM-dd 00:00:00") + "' and '" + BaseParameter.DateEnd.Value.ToString("yyyy-MM-dd 23:59:59") + "'";
                            DataSet ds = MySQLHelper.FillDataSetBySQL(MariaDBConectionString, sql);
                            for (int i = 0; i < ds.Tables.Count; i++)
                            {
                                DataTable dt = ds.Tables[i];
                                result.List.AddRange(SQLHelper.ToList<IQC_NG>(dt));
                            }
                            break;
                    }
                }
                if (BaseParameter.Active == true)
                {
                    result.List = result.List.Where(o => o.NGQty > 0).ToList();
                }
                BaseParameter.CategoryDepartmentID = 23;
                switch (BaseParameter.CompanyID)
                {
                    case 17:
                        BaseParameter.CategoryDepartmentID = 188;
                        break;
                }
                var ListBarcode = result.List.Select(o => o.Barcode).Distinct().ToList();
                var ListWarehouseInputDetailBarcode = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID && ListBarcode.Contains(o.Barcode)).ToListAsync();

                result.List01 = new List<IQC_NG>();
                var IQC_NG = new IQC_NG();
                IQC_NG.MaterialCode = "Quantity";
                IQC_NG.NGQty = (double)ListWarehouseInputDetailBarcode.Sum(o => o.Quantity);
                result.List01.Add(IQC_NG);

                IQC_NG = new IQC_NG();
                IQC_NG.MaterialCode = "Parent";
                IQC_NG.NGQty = ListWarehouseInputDetailBarcode.Select(o => o.ParentID).Distinct().ToList().Count;
                result.List01.Add(IQC_NG);

                IQC_NG = new IQC_NG();
                IQC_NG.MaterialCode = "PART NO";
                IQC_NG.NGQty = ListWarehouseInputDetailBarcode.Select(o => o.MaterialID).Distinct().ToList().Count;
                result.List01.Add(IQC_NG);

                IQC_NG = new IQC_NG();
                IQC_NG.MaterialCode = "NG";
                IQC_NG.NGQty = result.List.Sum(o => o.NGQty);
                result.List01.Add(IQC_NG);

                result.List01 = result.List01.OrderByDescending(o => o.NGQty).ToList();
            }
            return result;
        }

        public virtual async Task<BaseResult<IQC_NG>> CreateAutoAsync(BaseParameter<IQC_NG> BaseParameter)
        {
            var result = new BaseResult<IQC_NG>();
            BaseParameter.CategoryDepartmentID = 23;
            result.List = await _IQC_NGRepository.GetAllToListAsync();
            var ListBarcode = result.List.Select(o => o.Barcode).Distinct().ToList();
            var ListWarehouseInputDetailBarcode = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID && ListBarcode.Contains(o.Barcode) && (o.QuantityOutput == null || o.QuantityOutput == 0)).ToListAsync();

            foreach (var WarehouseInputDetailBarcode in ListWarehouseInputDetailBarcode)
            {
                var ListIQC_NG = result.List.Where(o => o.Barcode == WarehouseInputDetailBarcode.Barcode).ToList();
                WarehouseInputDetailBarcode.IsQC = true;
                WarehouseInputDetailBarcode.QuantityIQCNG = (decimal)ListIQC_NG.Sum(o => o.NGQty);
                WarehouseInputDetailBarcode.QuantityOutput = WarehouseInputDetailBarcode.QuantityOutput ?? 0;
                WarehouseInputDetailBarcode.QuantityInventory = WarehouseInputDetailBarcode.Quantity - WarehouseInputDetailBarcode.QuantityOutput - WarehouseInputDetailBarcode.QuantityIQCNG;
            }
            await _WarehouseInputDetailBarcodeRepository.UpdateRangeAsync(ListWarehouseInputDetailBarcode);
            return result;
        }
    }
}

