
namespace Service.Implement
{
    public class HRMChamCongBarcodeService : BaseService<HRMChamCongBarcode, IHRMChamCongBarcodeRepository>
    , IHRMChamCongBarcodeService
    {
        private readonly IHRMChamCongBarcodeRepository _HRMChamCongBarcodeRepository;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        private readonly ICategoryDepartmentRepository _CategoryDepartmentRepository;
        public HRMChamCongBarcodeService(IHRMChamCongBarcodeRepository HRMChamCongBarcodeRepository
            , IWebHostEnvironment webHostEnvironment
            , ICategoryDepartmentRepository CategoryDepartmentRepository
            ) : base(HRMChamCongBarcodeRepository)
        {
            _HRMChamCongBarcodeRepository = HRMChamCongBarcodeRepository;
            _WebHostEnvironment = webHostEnvironment;
            _CategoryDepartmentRepository = CategoryDepartmentRepository;
        }
        public override void InitializationSave(HRMChamCongBarcode model)
        {
            BaseInitialization(model);
            model.CompanyID = model.CompanyID ?? GlobalHelper.CompanyID;
            model.SortOrder = model.SortOrder ?? 1;
            model.Active = model.Active ?? true;
            model.Code = model.Code ?? GlobalHelper.InitializationDateTimeCode + GlobalHelper.InitializationGUICode;
            model.Name = model.Name ?? GlobalHelper.HRMChamCongSite;
            model.Display = model.Display ?? model.Name + model.Code;
            model.FileName = QRCodeHelper.CreateQRCodeViaString(model.Display);
            if (model.CategoryDepartmentID > 0)
            {
                var CategoryDepartment = _CategoryDepartmentRepository.GetByID(model.CategoryDepartmentID.Value);
                if (CategoryDepartment.ID > 0)
                {
                    model.CategoryDepartmentName = CategoryDepartment.Name;
                }
            }
        }
        public virtual async Task<BaseResult<HRMChamCongBarcode>> GetBySearchString_RandomToListAsync(BaseParameter<HRMChamCongBarcode> BaseParameter)
        {
            var result = new BaseResult<HRMChamCongBarcode>();
            result.List = new List<HRMChamCongBarcode>();
            BaseParameter.Action = 1;
            for (int i = 0; i < BaseParameter.Action; i++)
            {
                var HRMChamCongBarcode = new HRMChamCongBarcode();
                HRMChamCongBarcode.Code = GlobalHelper.InitializationDateTimeCode + GlobalHelper.InitializationGUICode;
                HRMChamCongBarcode.Name = GlobalHelper.HRMChamCongSite;
                HRMChamCongBarcode.Display = HRMChamCongBarcode.Name + HRMChamCongBarcode.Code;
                HRMChamCongBarcode.FileName = QRCodeHelper.CreateQRCodeViaString(HRMChamCongBarcode.Display);
                result.List.Add(HRMChamCongBarcode);
            }
            return result;
        }
        public virtual async Task<BaseResult<HRMChamCongBarcode>> GetByCategoryDepartmentID_SearchString_RandomToListAsync(BaseParameter<HRMChamCongBarcode> BaseParameter)
        {
            var result = new BaseResult<HRMChamCongBarcode>();
            result.List = new List<HRMChamCongBarcode>();
            if (!string.IsNullOrEmpty(BaseParameter.SearchString) && BaseParameter.CategoryDepartmentID > 0)
            {
                //var Date = GlobalHelper.InitializationDateTime;
                //string sql = "DELETE FROM HRMChamCongBarcode WHERE YEAR(UpdateDate)=YEAR(NOW()) AND MONTH(UpdateDate)=MONTH(NOW()) AND DAY(UpdateDate)!=DAY(NOW())";
                //await MySQLHelper.ExecuteNonQueryAsync(GlobalHelper.ERP_MariaDBConectionString, sql);


                BaseParameter.SearchString = BaseParameter.SearchString.Trim();
                BaseParameter.Action = 10;
                BaseParameter.CompanyID = BaseParameter.CompanyID ?? GlobalHelper.CompanyID;
                if (BaseParameter.CompanyID < 16)
                {
                    BaseParameter.CompanyID = GlobalHelper.CompanyID;
                }
                for (int i = 0; i < BaseParameter.Action; i++)
                {
                    var HRMChamCongBarcode = new HRMChamCongBarcode();
                    HRMChamCongBarcode.CompanyID = BaseParameter.CompanyID;
                    HRMChamCongBarcode.CategoryDepartmentID = BaseParameter.CategoryDepartmentID;
                    HRMChamCongBarcode.Note = BaseParameter.SearchString;
                    HRMChamCongBarcode.SortOrder = HRMChamCongBarcode.SortOrder ?? 1;
                    HRMChamCongBarcode.Active = HRMChamCongBarcode.Active ?? true;
                    HRMChamCongBarcode.Code = HRMChamCongBarcode.Code ?? GlobalHelper.InitializationDateTimeCode + GlobalHelper.InitializationGUICode;
                    HRMChamCongBarcode.Name = HRMChamCongBarcode.Name ?? GlobalHelper.HRMChamCongSite;
                    HRMChamCongBarcode.Display = HRMChamCongBarcode.Display ?? HRMChamCongBarcode.Name + HRMChamCongBarcode.Code;
                    HRMChamCongBarcode.FileName = QRCodeHelper.CreateQRCodeViaString(HRMChamCongBarcode.Display);
                    if (HRMChamCongBarcode.CategoryDepartmentID > 0)
                    {
                        var CategoryDepartment = _CategoryDepartmentRepository.GetByID(HRMChamCongBarcode.CategoryDepartmentID.Value);
                        if (CategoryDepartment.ID > 0)
                        {
                            HRMChamCongBarcode.CategoryDepartmentName = CategoryDepartment.Name;
                        }
                    }
                    //var BaseParameterHRMChamCongBarcode = new BaseParameter<HRMChamCongBarcode>();
                    //BaseParameterHRMChamCongBarcode.BaseModel = HRMChamCongBarcode;
                    //await SaveAsync(BaseParameterHRMChamCongBarcode);
                    result.List.Add(HRMChamCongBarcode);

                }
                //result.List = await GetByCondition(o => o.Note == BaseParameter.SearchString && o.Active == true && o.UpdateDate != null && o.UpdateDate.Value.Date == GlobalHelper.InitializationDateTime.Date).OrderByDescending(o => o.ID).Take(BaseParameter.Action.Value).ToListAsync();
            }
            return result;
        }
        public virtual async Task<BaseResult<HRMChamCongBarcode>> GetCodeAsync(BaseParameter<HRMChamCongBarcode> BaseParameter)
        {
            var result = new BaseResult<HRMChamCongBarcode>();
            result.BaseModel = new HRMChamCongBarcode();
            result.BaseModel.Code = GlobalHelper.InitializationDateTimeCode + GlobalHelper.InitializationGUICode;
            return result;
        }
    }
}

