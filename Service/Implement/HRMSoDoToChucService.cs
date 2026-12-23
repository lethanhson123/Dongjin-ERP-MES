namespace Service.Implement
{
    public class HRMSoDoToChucService : BaseService<HRMSoDoToChuc, IHRMSoDoToChucRepository>
    , IHRMSoDoToChucService
    {
        private readonly IHRMSoDoToChucRepository _HRMSoDoToChucRepository;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        private readonly IMembershipRepository _MembershipRepository;
        private readonly ICategoryDepartmentRepository _CategoryDepartmentRepository;
        private readonly ICategoryPositionRepository _CategoryPositionRepository;
        private readonly ICategoryHRMPhongBanRepository _CategoryHRMPhongBanRepository;
        public HRMSoDoToChucService(IHRMSoDoToChucRepository HRMSoDoToChucRepository
            , IWebHostEnvironment webHostEnvironment
            , IMembershipRepository MembershipRepository
            , ICategoryDepartmentRepository CategoryDepartmentRepository
            , ICategoryPositionRepository CategoryPositionRepository
            , ICategoryHRMPhongBanRepository CategoryHRMPhongBanRepository
            ) : base(HRMSoDoToChucRepository)
        {
            _HRMSoDoToChucRepository = HRMSoDoToChucRepository;
            _WebHostEnvironment = webHostEnvironment;
            _MembershipRepository = MembershipRepository;
            _CategoryDepartmentRepository = CategoryDepartmentRepository;
            _CategoryPositionRepository = CategoryPositionRepository;
            _CategoryHRMPhongBanRepository = CategoryHRMPhongBanRepository;

            _CategoryHRMPhongBanRepository = CategoryHRMPhongBanRepository;
        }
        public override void InitializationSave(HRMSoDoToChuc model)
        {
            model.Active = model.Active ?? true;
            model.ParentID = model.ParentID ?? 0;
            model.CompanyID = model.CompanyID ?? GlobalHelper.CompanyID;
            model.Note = model.Note ?? "grey";
            //if (model.CategoryDepartmentID > 0)
            //{
            //    var CategoryDepartment = _CategoryDepartmentRepository.GetByID(model.CategoryDepartmentID.Value);
            //    model.CategoryDepartmentName = CategoryDepartment.Code;
            //    model.CategoryDepartmentName01 = CategoryDepartment.Name;
            //    model.CategoryDepartmentName02 = CategoryDepartment.Display;
            //    model.CategoryDepartmentName03 = CategoryDepartment.Description;
            //    model.CategoryDepartmentSortOrder = CategoryDepartment.SortOrder;
            //}
            if (model.CategoryPositionID > 0)
            {
                var CategoryPosition = _CategoryPositionRepository.GetByID(model.CategoryPositionID.Value);
                model.CategoryPositionName = CategoryPosition.Code;
                model.CategoryPositionName01 = CategoryPosition.Name;
                model.CategoryPositionName02 = CategoryPosition.Display;
                model.CategoryPositionName03 = CategoryPosition.Description;
                model.CategoryPositionSortOrder = CategoryPosition.SortOrder;
            }
            if (model.CategoryHRMPhongBanID > 0)
            {
                var CategoryHRMPhongBan = _CategoryHRMPhongBanRepository.GetByID(model.CategoryHRMPhongBanID.Value);
                model.CategoryHRMPhongBanName = CategoryHRMPhongBan.Code;
                model.CategoryHRMPhongBanName01 = CategoryHRMPhongBan.Name;
                model.CategoryHRMPhongBanName02 = CategoryHRMPhongBan.Display;
                model.CategoryHRMPhongBanName03 = CategoryHRMPhongBan.Description;
            }
            if (model.MembershipID > 0)
            {
                var Membership = _MembershipRepository.GetByID(model.MembershipID.Value);
                model.MembershipCode = Membership.UserName;
                model.MembershipFileName = Membership.FileName;
                if (string.IsNullOrEmpty(model.MembershipName))
                {
                    model.MembershipName = Membership.Name;
                }
                if (Membership.CategoryHRMPhongBanID > 0)
                {
                    var CategoryHRMPhongBan = _CategoryHRMPhongBanRepository.GetByID(Membership.CategoryHRMPhongBanID.Value);
                    model.CategoryDepartmentID = CategoryHRMPhongBan.ID;
                    model.CategoryDepartmentName = CategoryHRMPhongBan.Code;
                    model.CategoryDepartmentName01 = CategoryHRMPhongBan.Name;
                    model.CategoryDepartmentName02 = CategoryHRMPhongBan.Description;
                    model.CategoryDepartmentName03 = CategoryHRMPhongBan.Display;
                    model.CategoryDepartmentSortOrder = CategoryHRMPhongBan.SortOrder;
                }

                //Membership.CategoryDepartmentID = model.CategoryDepartmentID;
                //Membership.CategoryDepartmentName = model.CategoryDepartmentName02 + " / " + model.CategoryDepartmentName03;
                //Membership.CategoryPositionID = model.CategoryPositionID;
                //Membership.CategoryPositionName = model.CategoryPositionName02 + " / " + model.CategoryPositionName03;
                //Membership.CategoryHRMChucDanhName = model.Mission02 + " / " + model.Mission03;
                //_MembershipRepository.Update(Membership);
            }

        }
        public override async Task<BaseResult<HRMSoDoToChuc>> SaveAsync(BaseParameter<HRMSoDoToChuc> BaseParameter)
        {
            var result = new BaseResult<HRMSoDoToChuc>();
            InitializationSave(BaseParameter.BaseModel);
            if (BaseParameter.BaseModel.ID > 0)
            {
                result = await UpdateAsync(BaseParameter);
            }
            else
            {
                result = await AddAsync(BaseParameter);
            }
            if (result.BaseModel.ID > 0)
            {
                try
                {
                    BaseParameter.BaseModel = result.BaseModel;
                    await SyncAsync(BaseParameter);
                }
                catch (Exception ex)
                {
                    string mes = ex.Message;
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<HRMSoDoToChuc>> SyncAsync(BaseParameter<HRMSoDoToChuc> BaseParameter)
        {
            var result = new BaseResult<HRMSoDoToChuc>();
            if (BaseParameter.BaseModel != null)
            {
                if (BaseParameter.BaseModel.ID > 0)
                {
                    string sql = @"DELETE FROM HRMSoDoToChuc WHERE Active<>1";
                    await MySQLHelper.ExecuteNonQueryAsync(GlobalHelper.ERP_MariaDBConectionString, sql);

                    for (int i = 0; i < 10; i++)
                    {
                        sql = @"DELETE FROM HRMSoDoToChuc WHERE ParentID>0 AND ParentID NOT IN (SELECT ID FROM HRMSoDoToChuc)";
                        await MySQLHelper.ExecuteNonQueryAsync(GlobalHelper.ERP_MariaDBConectionString, sql);
                    }
                }
            }
            return result;
        }
        public override async Task<BaseResult<HRMSoDoToChuc>> GetByCompanyIDAndActiveToListAsync(BaseParameter<HRMSoDoToChuc> BaseParameter)
        {
            var result = new BaseResult<HRMSoDoToChuc>();
            if (BaseParameter.CompanyID > 0)
            {
                result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.Active == BaseParameter.Active).OrderBy(o => o.CategoryDepartmentSortOrder).OrderBy(o => o.CategoryPositionSortOrder).OrderBy(o => o.ParentID).ToListAsync();
                if (result.List.Count > 0)
                {
                    //var ListCategoryDepartmentID = result.List.Select(o => o.CategoryDepartmentID).Distinct().ToList();
                    //result.ListFilter = new List<HRMSoDoToChuc>();
                    //foreach (var CategoryDepartmentID in ListCategoryDepartmentID)
                    //{
                    //    result.ListFilter.AddRange(result.List.Where(o => o.CategoryDepartmentID == CategoryDepartmentID).ToList());
                    //}
                    //result.ListFilter = result.ListFilter.OrderBy(o => o.CategoryDepartmentSortOrder).OrderBy(o => o.CategoryPositionSortOrder).OrderBy(o => o.ParentID).ToList();
                    //result.BaseModel = result.List[0];
                    //result.ListFilter = result.List.Where(o => o.ID == result.BaseModel.ID).ToList();
                }
            }
            return result;
        }
        public async Task<BaseResult<HRMSoDoToChuc>> GetByCompanyIDAndActiveToListAsync20261214(BaseParameter<HRMSoDoToChuc> BaseParameter)
        {
            var result = new BaseResult<HRMSoDoToChuc>();
            if (BaseParameter.CompanyID > 0)
            {
                result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.Active == BaseParameter.Active).OrderBy(o => o.CategoryDepartmentSortOrder).OrderBy(o => o.CategoryPositionSortOrder).OrderBy(o => o.ParentID).ToListAsync();
                if (result.List.Count > 0)
                {
                    //var ListCategoryDepartmentID = result.List.Select(o => o.CategoryDepartmentID).Distinct().ToList();
                    //result.ListFilter = new List<HRMSoDoToChuc>();
                    //foreach (var CategoryDepartmentID in ListCategoryDepartmentID)
                    //{
                    //    result.ListFilter.AddRange(result.List.Where(o => o.CategoryDepartmentID == CategoryDepartmentID).ToList());
                    //}
                    //result.ListFilter = result.ListFilter.OrderBy(o => o.CategoryDepartmentSortOrder).OrderBy(o => o.CategoryPositionSortOrder).OrderBy(o => o.ParentID).ToList();
                    //result.BaseModel = result.List[0];
                    //result.ListFilter = result.List.Where(o => o.ID == result.BaseModel.ID).ToList();
                }
            }
            return result;
        }
    }
}
