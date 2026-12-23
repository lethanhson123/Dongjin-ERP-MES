namespace Service.Implement
{
    public class HRMNhanSuKeHoachCaLamViecDetailService : BaseService<HRMNhanSuKeHoachCaLamViecDetail, IHRMNhanSuKeHoachCaLamViecDetailRepository>
    , IHRMNhanSuKeHoachCaLamViecDetailService
    {
        private readonly IHRMNhanSuKeHoachCaLamViecDetailRepository _HRMNhanSuKeHoachCaLamViecDetailRepository;
        private readonly IHRMNhanSuKeHoachCaLamViecRepository _HRMNhanSuKeHoachCaLamViecRepository;
        private readonly IMembershipRepository _MembershipRepository;
        private readonly ICategoryHRMCaLamViecRepository _CategoryHRMCaLamViecRepository;
        public HRMNhanSuKeHoachCaLamViecDetailService(IHRMNhanSuKeHoachCaLamViecDetailRepository HRMNhanSuKeHoachCaLamViecDetailRepository
            , IHRMNhanSuKeHoachCaLamViecRepository HRMNhanSuKeHoachCaLamViecRepository
            , IMembershipRepository MembershipRepository
            , ICategoryHRMCaLamViecRepository CategoryHRMCaLamViecRepository
            ) : base(HRMNhanSuKeHoachCaLamViecDetailRepository)
        {
            _HRMNhanSuKeHoachCaLamViecDetailRepository = HRMNhanSuKeHoachCaLamViecDetailRepository;
            _HRMNhanSuKeHoachCaLamViecRepository = HRMNhanSuKeHoachCaLamViecRepository;
            _MembershipRepository = MembershipRepository;
            _CategoryHRMCaLamViecRepository = CategoryHRMCaLamViecRepository;
        }

        public override HRMNhanSuKeHoachCaLamViecDetail SetModelByModelCheck(HRMNhanSuKeHoachCaLamViecDetail Model, HRMNhanSuKeHoachCaLamViecDetail ModelCheck)
        {
            if (ModelCheck != null)
            {
                if (ModelCheck.ID > 0)
                {
                    Model.ID = ModelCheck.ID;
                    Model.CreateUserID = ModelCheck.CreateUserID;
                    Model.CreateUserName = ModelCheck.CreateUserName;
                    Model.CreateUserCode = ModelCheck.CreateUserCode;
                    Model.CreateDate = ModelCheck.CreateDate;
                    Model.Active = Model.Active ?? ModelCheck.Active;
                    Model.SortOrder = Model.SortOrder ?? ModelCheck.SortOrder;
                    Model.CompanyID = Model.CompanyID ?? ModelCheck.CompanyID;
                    Model.CategoryDepartmentID = Model.CategoryDepartmentID ?? ModelCheck.CategoryDepartmentID;
                    Model.CategoryProcessID = Model.CategoryProcessID ?? ModelCheck.CategoryProcessID;
                    Model.CategoryDepartmentName = Model.CategoryDepartmentName ?? ModelCheck.CategoryDepartmentName;
                    Model.CategoryProcessName = Model.CategoryProcessName ?? ModelCheck.CategoryProcessName;
                    Model.MembershipID = Model.MembershipID ?? ModelCheck.MembershipID;
                    Model.MembershipCode = Model.MembershipCode ?? ModelCheck.MembershipCode;
                    Model.MembershipName = Model.MembershipName ?? ModelCheck.MembershipName;
                }
            }
            return Model;
        }
        public override async Task<BaseResult<HRMNhanSuKeHoachCaLamViecDetail>> SaveAsync(BaseParameter<HRMNhanSuKeHoachCaLamViecDetail> BaseParameter)
        {
            var result = new BaseResult<HRMNhanSuKeHoachCaLamViecDetail>();
            if (BaseParameter != null && BaseParameter.BaseModel != null)
            {
                var ModelCheck = await GetByCondition(o => o.ParentID == BaseParameter.BaseModel.ParentID && o.MembershipID == BaseParameter.BaseModel.MembershipID && o.CategoryDepartmentID == BaseParameter.BaseModel.CategoryDepartmentID && o.CategoryProcessID == BaseParameter.BaseModel.CategoryProcessID).FirstOrDefaultAsync();
                SetModelByModelCheck(BaseParameter.BaseModel, ModelCheck);
                if (BaseParameter.BaseModel.ID > 0)
                {
                    result = await UpdateAsync(BaseParameter);
                }
                else
                {
                    result = await AddAsync(BaseParameter);
                }
            }
            return result;
        }
        public override async Task<BaseResult<HRMNhanSuKeHoachCaLamViecDetail>> GetByParentIDToListAsync(BaseParameter<HRMNhanSuKeHoachCaLamViecDetail> BaseParameter)
        {
            var result = new BaseResult<HRMNhanSuKeHoachCaLamViecDetail>();
            result.List = new List<HRMNhanSuKeHoachCaLamViecDetail>();
            if (BaseParameter.ParentID > 0 && BaseParameter.CategoryDepartmentID > 0 && BaseParameter.CategoryProcessID > 0)
            {
                result.List = await GetByCondition(o => o.ParentID == BaseParameter.ParentID).ToListAsync();
                if (result.List.Count == 0)
                {
                    result.List = new List<HRMNhanSuKeHoachCaLamViecDetail>();
                    var ListMembership = await _MembershipRepository.GetByCondition(o => o.Active == true && o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID && o.CategoryProcessID == BaseParameter.CategoryProcessID).ToListAsync();
                    foreach (var Membership in ListMembership)
                    {
                        var HRMNhanSuKeHoachCaLamViecDetail = new HRMNhanSuKeHoachCaLamViecDetail();
                        HRMNhanSuKeHoachCaLamViecDetail.ParentID = BaseParameter.ParentID;
                        HRMNhanSuKeHoachCaLamViecDetail.CategoryDepartmentID = BaseParameter.CategoryDepartmentID;
                        HRMNhanSuKeHoachCaLamViecDetail.CategoryProcessID = BaseParameter.CategoryProcessID;
                        HRMNhanSuKeHoachCaLamViecDetail.MembershipID = Membership.ID;
                        HRMNhanSuKeHoachCaLamViecDetail.MembershipCode = Membership.UserName;
                        HRMNhanSuKeHoachCaLamViecDetail.MembershipName = Membership.Name;
                        HRMNhanSuKeHoachCaLamViecDetail.CategoryHRMCaLamViecID = 16;
                        result.List.Add(HRMNhanSuKeHoachCaLamViecDetail);
                    }
                    await _HRMNhanSuKeHoachCaLamViecDetailRepository.AddRangeAsync(result.List);
                }
                result.List = await GetByCondition(o => o.ParentID == BaseParameter.ParentID).ToListAsync();
            }
            return result;
        }

        public virtual async Task<BaseResult<HRMNhanSuKeHoachCaLamViecDetail>> SaveListAsync(BaseParameter<HRMNhanSuKeHoachCaLamViecDetail> BaseParameter)
        {
            var result = new BaseResult<HRMNhanSuKeHoachCaLamViecDetail>();
            if (BaseParameter.CompanyID > 0 && BaseParameter.ParentID > 0 && BaseParameter.List != null && BaseParameter.List.Count > 0)
            {
                var ListMembership = await _MembershipRepository.GetByCondition(o => o.Active == true && o.CompanyID == BaseParameter.CompanyID).ToListAsync();
                foreach (var HRMNhanSuKeHoachCaLamViecDetail in BaseParameter.List)
                {
                    if (!string.IsNullOrEmpty(HRMNhanSuKeHoachCaLamViecDetail.MembershipCode))
                    {
                        HRMNhanSuKeHoachCaLamViecDetail.MembershipCode = HRMNhanSuKeHoachCaLamViecDetail.MembershipCode.Trim();
                        var Membership = ListMembership.Where(o => o.UserName == HRMNhanSuKeHoachCaLamViecDetail.MembershipCode).FirstOrDefault();
                        if (Membership != null && Membership.ID > 0)
                        {
                            HRMNhanSuKeHoachCaLamViecDetail.MembershipID = Membership.ID;
                            HRMNhanSuKeHoachCaLamViecDetail.MembershipName = Membership.Name;
                            if (HRMNhanSuKeHoachCaLamViecDetail.ID > 0)
                            {
                                await _HRMNhanSuKeHoachCaLamViecDetailRepository.UpdateAsync(HRMNhanSuKeHoachCaLamViecDetail);
                            }
                            else
                            {
                                await _HRMNhanSuKeHoachCaLamViecDetailRepository.AddAsync(HRMNhanSuKeHoachCaLamViecDetail);
                            }
                        }

                    }
                }
                await SyncAsync(BaseParameter);
            }
            return result;
        }
        public virtual async Task<BaseResult<HRMNhanSuKeHoachCaLamViecDetail>> SyncAsync(BaseParameter<HRMNhanSuKeHoachCaLamViecDetail> BaseParameter)
        {
            var result = new BaseResult<HRMNhanSuKeHoachCaLamViecDetail>();
            await SyncParentAsync(BaseParameter);
            return result;
        }
        public virtual async Task<BaseResult<HRMNhanSuKeHoachCaLamViecDetail>> SyncParentAsync(BaseParameter<HRMNhanSuKeHoachCaLamViecDetail> BaseParameter)
        {
            var result = new BaseResult<HRMNhanSuKeHoachCaLamViecDetail>();
            if (BaseParameter.ParentID > 0)
            {
                var HRMNhanSuKeHoachCaLamViec = await _HRMNhanSuKeHoachCaLamViecRepository.GetByIDAsync(BaseParameter.ParentID.Value);
                if (HRMNhanSuKeHoachCaLamViec.ID > 0)
                {
                    var ListHRMNhanSuKeHoachCaLamViecDetail = await GetByCondition(o => o.ParentID == BaseParameter.ParentID).ToListAsync();

                    var ListCategoryHRMCaLamViec = await _CategoryHRMCaLamViecRepository.GetByCondition(o => o.Active == true).ToListAsync();
                    var ListCategoryHRMCaLamViec01 = ListCategoryHRMCaLamViec.Where(o => o.IsSync != true).ToList();
                    var ListCategoryHRMCaLamViec02 = ListCategoryHRMCaLamViec.Where(o => o.IsSync == true).ToList();

                    var ListCategoryHRMCaLamViec01ID = ListCategoryHRMCaLamViec01.Select(o => o.ID).ToList();
                    var ListCategoryHRMCaLamViec02ID = ListCategoryHRMCaLamViec02.Select(o => o.ID).ToList();
                    var ListHRMNhanSuKeHoachCaLamViecDetail01 = ListHRMNhanSuKeHoachCaLamViecDetail.Where(o => ListCategoryHRMCaLamViec01ID.Contains(o.CategoryHRMCaLamViecID ?? 0)).ToList();
                    var ListHRMNhanSuKeHoachCaLamViecDetail02 = ListHRMNhanSuKeHoachCaLamViecDetail.Where(o => ListCategoryHRMCaLamViec02ID.Contains(o.CategoryHRMCaLamViecID ?? 0)).ToList();
                    switch (HRMNhanSuKeHoachCaLamViec.Action)
                    {
                        case 1:
                            HRMNhanSuKeHoachCaLamViec.Quantity04 = ListHRMNhanSuKeHoachCaLamViecDetail01.Count;
                            HRMNhanSuKeHoachCaLamViec.Quantity05 = ListHRMNhanSuKeHoachCaLamViecDetail02.Count;
                            HRMNhanSuKeHoachCaLamViec.Quantity03 = HRMNhanSuKeHoachCaLamViec.Quantity04 + HRMNhanSuKeHoachCaLamViec.Quantity05;
                            HRMNhanSuKeHoachCaLamViec.Quantity06 = HRMNhanSuKeHoachCaLamViec.Quantity03 - HRMNhanSuKeHoachCaLamViec.Quantity02;
                            break;
                    }
                    await _HRMNhanSuKeHoachCaLamViecRepository.UpdateAsync(HRMNhanSuKeHoachCaLamViec);
                }
            }
            return result;
        }
    }
}

