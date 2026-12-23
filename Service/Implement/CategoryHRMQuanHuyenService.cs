namespace Service.Implement
{
    public class CategoryHRMQuanHuyenService : BaseService<CategoryHRMQuanHuyen, ICategoryHRMQuanHuyenRepository>
    , ICategoryHRMQuanHuyenService
    {
        private readonly ICategoryHRMQuanHuyenRepository _CategoryHRMQuanHuyenRepository;
        private readonly ICategoryHRMTinhThanhRepository _CategoryHRMTinhThanhRepository;
        public CategoryHRMQuanHuyenService(ICategoryHRMQuanHuyenRepository CategoryHRMQuanHuyenRepository, ICategoryHRMTinhThanhRepository CategoryHRMTinhThanhRepository) : base(CategoryHRMQuanHuyenRepository)
        {
            _CategoryHRMQuanHuyenRepository = CategoryHRMQuanHuyenRepository;
            _CategoryHRMTinhThanhRepository = CategoryHRMTinhThanhRepository;
        }
        public override void InitializationSave(CategoryHRMQuanHuyen model)
        {
            BaseInitialization(model);
            if (model.ParentID > 0)
            {
                var CategoryHRMTinhThanh = _CategoryHRMTinhThanhRepository.GetByID(model.ParentID.Value);
                model.ParentName = CategoryHRMTinhThanh.Name;
            }
            else
            {
                if (!string.IsNullOrEmpty(model.ParentName))
                {
                    var CategoryHRMTinhThanh = _CategoryHRMTinhThanhRepository.GetByName(model.ParentName);
                    if (CategoryHRMTinhThanh.ID == 0)
                    {
                        CategoryHRMTinhThanh.Active = true;
                        CategoryHRMTinhThanh.Name = model.ParentName;
                        _CategoryHRMTinhThanhRepository.Add(CategoryHRMTinhThanh);
                    }
                    model.ParentID = CategoryHRMTinhThanh.ID;
                }
            }
        }
        public override async Task<BaseResult<CategoryHRMQuanHuyen>> SaveAsync(BaseParameter<CategoryHRMQuanHuyen> BaseParameter)
        {
            var result = new BaseResult<CategoryHRMQuanHuyen>();
            InitializationSave(BaseParameter.BaseModel);
            var ModelCheck = await GetByCondition(o => o.ParentID == BaseParameter.BaseModel.ParentID && o.Code == BaseParameter.BaseModel.Code && o.Name == BaseParameter.BaseModel.Name).FirstOrDefaultAsync();
            SetModelByModelCheck(BaseParameter.BaseModel, ModelCheck);
            if (BaseParameter.BaseModel.ID > 0)
            {
                result = await UpdateAsync(BaseParameter);
            }
            else
            {
                result = await AddAsync(BaseParameter);
            }
            return result;
        }
    }
}

