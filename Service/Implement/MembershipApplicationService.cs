namespace Service.Implement
{
    public class MembershipApplicationService : BaseService<MembershipApplication, IMembershipApplicationRepository>
    , IMembershipApplicationService
    {
        private readonly IMembershipApplicationRepository _MembershipApplicationRepository;
        private readonly IMembershipRepository _MembershipRepository;
        private readonly IApplicationRepository _ApplicationRepository;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public MembershipApplicationService(IMembershipApplicationRepository MembershipApplicationRepository
            , IMembershipRepository MembershipRepository
            , IApplicationRepository ApplicationRepository
            , IWebHostEnvironment WebHostEnvironment

            ) : base(MembershipApplicationRepository)
        {
            _MembershipApplicationRepository = MembershipApplicationRepository;
            _MembershipRepository = MembershipRepository;
            _ApplicationRepository = ApplicationRepository;
            _WebHostEnvironment = WebHostEnvironment;
        }
        public override void BaseInitialization(MembershipApplication model)
        {
            string folderPathRoot = Path.Combine(_WebHostEnvironment.WebRootPath, model.GetType().Name);
            bool isFolderExists = System.IO.Directory.Exists(folderPathRoot);
            if (!isFolderExists)
            {
                System.IO.Directory.CreateDirectory(folderPathRoot);
            }
            string fileName = model.GetType().Name + ".json";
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
        public override void Initialization(MembershipApplication model)
        {
            BaseInitialization(model);
        }
        public override async Task<BaseResult<MembershipApplication>> SaveAsync(BaseParameter<MembershipApplication> BaseParameter)
        {
            var result = new BaseResult<MembershipApplication>();
            var ModelCheck = await GetByCondition(o => o.ParentID == BaseParameter.BaseModel.ParentID && o.ApplicationID == BaseParameter.BaseModel.ApplicationID).FirstOrDefaultAsync();
            SetModelByModelCheck(BaseParameter.BaseModel, ModelCheck);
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
            }
            return result;
        }
        public override async Task<BaseResult<MembershipApplication>> GetByParentIDToListAsync(BaseParameter<MembershipApplication> BaseParameter)
        {
            var result = new BaseResult<MembershipApplication>();
            var ListApplication = await _ApplicationRepository.GetByActiveToListAsync(true);
            var ListApplicationID = ListApplication.Select(o => o.ID).ToList();
            result.ListFilter = await _MembershipApplicationRepository.GetByCondition(o => o.ParentID == BaseParameter.ParentID && !ListApplicationID.Contains(o.ApplicationID ?? 0)).ToListAsync();
            await _MembershipApplicationRepository.RemoveRangeAsync(result.ListFilter);
            foreach (var Application in ListApplication)
            {
                var MembershipApplication = new MembershipApplication();
                MembershipApplication.ApplicationID = Application.ID;
                MembershipApplication.ApplicationName = Application.Name;
                MembershipApplication.Name = Application.Name;
                MembershipApplication.Code = Application.Code;
                MembershipApplication.Description = Application.Description;
                MembershipApplication.FileName = Application.FileName;
                MembershipApplication.SortOrder = Application.SortOrder;
                MembershipApplication.ParentID = BaseParameter.ParentID;
                BaseParameter.BaseModel = MembershipApplication;
                await SaveAsync(BaseParameter);
            }
            result.List = await _MembershipApplicationRepository.GetByParentIDToListAsync(BaseParameter.ParentID.Value);
            return result;
        }
        public virtual async Task<BaseResult<MembershipApplication>> CreateAutoAsync(BaseParameter<MembershipApplication> BaseParameter)
        {
            var result = new BaseResult<MembershipApplication>();
            var ListMembership = await _MembershipRepository.GetAllToListAsync();
            var ListApplication = await _ApplicationRepository.GetByCondition(o => o.IsAll == true).ToListAsync();
            var ListMembershipApplication = await _MembershipApplicationRepository.GetAllToListAsync();

            var ListMembershipApplicationAdd = new List<MembershipApplication>();
            var ListMembershipApplicationUpdate = new List<MembershipApplication>();

            foreach (var Membership in ListMembership)
            {
                foreach (var Application in ListApplication)
                {
                    var MembershipApplication = new MembershipApplication();
                    MembershipApplication.ApplicationID = Application.ID;
                    MembershipApplication.ApplicationName = Application.Name;
                    MembershipApplication.Name = Application.Name;
                    MembershipApplication.Code = Application.Code;
                    MembershipApplication.Description = Application.Description;
                    MembershipApplication.FileName = Application.FileName;
                    MembershipApplication.SortOrder = Application.SortOrder;
                    MembershipApplication.ParentID = Membership.ID;
                    MembershipApplication.Active = true;
                    var MembershipApplicationCheck = ListMembershipApplication.FirstOrDefault(o => o.ParentID == MembershipApplication.ParentID && o.ApplicationID == MembershipApplication.ApplicationID);
                    if (MembershipApplicationCheck == null)
                    {
                        ListMembershipApplicationAdd.Add(MembershipApplication);
                    }
                    else
                    {
                        ListMembershipApplicationUpdate.Add(MembershipApplication);
                    }
                }
            }
            await _MembershipApplicationRepository.AddRangeAsync(ListMembershipApplicationAdd);
            await _MembershipApplicationRepository.UpdateRangeAsync(ListMembershipApplicationUpdate);
            return result;
        }
    }
}

