namespace Service.Implement
{
    public class CategoryMenuService : BaseService<CategoryMenu, ICategoryMenuRepository>
    , ICategoryMenuService
    {
        private readonly ICategoryMenuRepository _CategoryMenuRepository;
        private readonly IMembershipMenuRepository _MembershipMenuRepository;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public CategoryMenuService(ICategoryMenuRepository CategoryMenuRepository
            , IMembershipMenuRepository MembershipMenuRepository
            , IWebHostEnvironment WebHostEnvironment
            ) : base(CategoryMenuRepository)
        {
            _CategoryMenuRepository = CategoryMenuRepository;
            _MembershipMenuRepository = MembershipMenuRepository;
            _WebHostEnvironment = WebHostEnvironment;
        }
        public override void BaseInitialization(CategoryMenu model)
        {
            string folderPathRoot = Path.Combine(_WebHostEnvironment.WebRootPath, model.GetType().Name);
            bool isFolderExists = System.IO.Directory.Exists(folderPathRoot);
            if (!isFolderExists)
            {
                System.IO.Directory.CreateDirectory(folderPathRoot);
            }
            string fileName = model.GetType().Name + "_" + GlobalHelper.InitializationDateTimeCode + ".json";
            string path = Path.Combine(folderPathRoot, fileName);
            bool isFileExists = System.IO.File.Exists(path);
            if (!isFileExists)
            {
                var List = GetAllToList();
                string json = JsonConvert.SerializeObject(List);
                using (FileStream fs = new FileStream(path, FileMode.Create))
                {
                    using (StreamWriter w = new StreamWriter(fs, Encoding.UTF8))
                    {
                        w.WriteLine(json);
                    }
                }
            }
        }
        public override void Initialization(CategoryMenu model)
        {
            BaseInitialization(model);
            model.ParentName = GlobalHelper.InitializationString;
            if (model.ParentID > 0)
            {
                var Parent = _CategoryMenuRepository.GetByID(model.ParentID.Value);
                model.ParentName = Parent.NameEnglish;
            }
        }

        public virtual async Task<BaseResult<CategoryMenu>> GetByMembershipID_ActiveToListAsync(BaseParameter<CategoryMenu> BaseParameter)
        {
            var result = new BaseResult<CategoryMenu>();
            if (BaseParameter.MembershipID > 0)
            {
                List<long> ListMembershipMenuID = await _MembershipMenuRepository.GetByCondition(o => o.ParentID == BaseParameter.MembershipID && o.Active == BaseParameter.Active).Select(o => o.CategoryMenuID.Value).ToListAsync();
                if (ListMembershipMenuID.Count > 0)
                {
                    result.List = await _CategoryMenuRepository.GetByCondition(o => ListMembershipMenuID.Contains(o.ID) && o.Active == BaseParameter.Active && o.SortOrder < 1000000).ToListAsync();
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<CategoryMenu>> GetByMembershipID_ApplicationIDToListAsync(BaseParameter<CategoryMenu> BaseParameter)
        {
            var result = new BaseResult<CategoryMenu>();
            if (BaseParameter.MembershipID > 0 && BaseParameter.ApplicationID > 0)
            {
                List<long> ListMembershipMenuID = await _MembershipMenuRepository.GetByCondition(o => o.ParentID == BaseParameter.MembershipID && o.ApplicationID == BaseParameter.ApplicationID).Select(o => o.CategoryMenuID.Value).ToListAsync();
                if (ListMembershipMenuID.Count > 0)
                {
                    result.List = await _CategoryMenuRepository.GetByCondition(o => ListMembershipMenuID.Contains(o.ID) && o.ApplicationID == BaseParameter.ApplicationID && o.SortOrder < 100000).ToListAsync();
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<CategoryMenu>> GetByMembershipID_ApplicationID_ActiveToListAsync(BaseParameter<CategoryMenu> BaseParameter)
        {
            var result = new BaseResult<CategoryMenu>();
            if (BaseParameter.MembershipID > 0 && BaseParameter.ApplicationID > 0)
            {
                List<long> ListMembershipMenuID = await _MembershipMenuRepository.GetByCondition(o => o.ParentID == BaseParameter.MembershipID && o.ApplicationID == BaseParameter.ApplicationID && o.Active == BaseParameter.Active).Select(o => o.CategoryMenuID.Value).ToListAsync();
                if (ListMembershipMenuID.Count > 0)
                {
                    result.List = await _CategoryMenuRepository.GetByCondition(o => ListMembershipMenuID.Contains(o.ID) && o.Active == BaseParameter.Active && o.SortOrder < 1000000).ToListAsync();
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<CategoryMenu>> GetByApplicationIDToListAsync(BaseParameter<CategoryMenu> BaseParameter)
        {
            var result = new BaseResult<CategoryMenu>();
            if (BaseParameter.ApplicationID > 0)
            {
                result.List = await _CategoryMenuRepository.GetByCondition(o => o.ApplicationID == BaseParameter.ApplicationID && o.SortOrder < 100000).ToListAsync();
            }
            return result;
        }
        public virtual async Task<BaseResult<CategoryMenu>> GetByApplicationIDAndEmptyToListAsync(BaseParameter<CategoryMenu> BaseParameter)
        {
            var result = new BaseResult<CategoryMenu>();
            result.List = new List<CategoryMenu>();
            if (BaseParameter.ApplicationID > 0)
            {
                result.List = await _CategoryMenuRepository.GetByCondition(o => o.ApplicationID == BaseParameter.ApplicationID).ToListAsync();
            }
            var CategoryMenu = new CategoryMenu();
            result.List.Add(CategoryMenu);
            return result;
        }
    }
}

