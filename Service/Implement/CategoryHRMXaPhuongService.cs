namespace Service.Implement
{
    public class CategoryHRMXaPhuongService : BaseService<CategoryHRMXaPhuong, ICategoryHRMXaPhuongRepository>
    , ICategoryHRMXaPhuongService
    {
        private readonly ICategoryHRMXaPhuongRepository _CategoryHRMXaPhuongRepository;
        private readonly ICategoryHRMTinhThanhRepository _CategoryHRMTinhThanhRepository;
        private readonly ICategoryHRMQuanHuyenRepository _CategoryHRMQuanHuyenRepository;
        public CategoryHRMXaPhuongService(ICategoryHRMXaPhuongRepository CategoryHRMXaPhuongRepository
            , ICategoryHRMTinhThanhRepository CategoryHRMTinhThanhRepository
            , ICategoryHRMQuanHuyenRepository CategoryHRMQuanHuyenRepository
            ) : base(CategoryHRMXaPhuongRepository)
        {
            _CategoryHRMXaPhuongRepository = CategoryHRMXaPhuongRepository;
            _CategoryHRMTinhThanhRepository = CategoryHRMTinhThanhRepository;
            _CategoryHRMQuanHuyenRepository = CategoryHRMQuanHuyenRepository;
        }
        public override void InitializationSave(CategoryHRMXaPhuong model)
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
            if (model.CategoryHRMQuanHuyenID > 0)
            {
                var CategoryHRMQuanHuyen = _CategoryHRMQuanHuyenRepository.GetByID(model.CategoryHRMQuanHuyenID.Value);
                model.CategoryHRMQuanHuyenName = CategoryHRMQuanHuyen.Name;
            }
            else
            {
                if (!string.IsNullOrEmpty(model.CategoryHRMQuanHuyenName))
                {
                    var CategoryHRMQuanHuyen = _CategoryHRMQuanHuyenRepository.GetByName(model.CategoryHRMQuanHuyenName);
                    if (CategoryHRMQuanHuyen.ID == 0)
                    {
                        CategoryHRMQuanHuyen.Active = true;
                        CategoryHRMQuanHuyen.Name = model.CategoryHRMQuanHuyenName;
                        _CategoryHRMQuanHuyenRepository.Add(CategoryHRMQuanHuyen);
                    }
                    model.CategoryHRMQuanHuyenID = CategoryHRMQuanHuyen.ID;
                }
            }
        }
        public override async Task<BaseResult<CategoryHRMXaPhuong>> SaveAsync(BaseParameter<CategoryHRMXaPhuong> BaseParameter)
        {
            var result = new BaseResult<CategoryHRMXaPhuong>();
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

