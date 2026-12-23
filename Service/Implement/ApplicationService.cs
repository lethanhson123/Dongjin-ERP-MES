namespace Service.Implement
{
    public class ApplicationService : BaseService<Application, IApplicationRepository>
    , IApplicationService
    {
        private readonly IApplicationRepository _ApplicationRepository;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        private readonly IMembershipApplicationRepository _MembershipApplicationRepository;
        public ApplicationService(IApplicationRepository ApplicationRepository
            , IWebHostEnvironment webHostEnvironment
            , IMembershipApplicationRepository membershipApplicationRepository

            ) : base(ApplicationRepository)
        {
            _ApplicationRepository = ApplicationRepository;
            _WebHostEnvironment = webHostEnvironment;
            _MembershipApplicationRepository = membershipApplicationRepository;
        }
        public override void BaseInitialization(Application model)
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
        public override void InitializationSave(Application model)
        {
            BaseInitialization(model);
            model.Note = model.Note ?? model.Code;
        }
        public virtual async Task<BaseResult<Application>> GetByMembershipID_ActiveToListAsync(BaseParameter<Application> BaseParameter)
        {
            var result = new BaseResult<Application>();
            if (BaseParameter.MembershipID > 0)
            {
                List<long> ListID = await _MembershipApplicationRepository.GetByCondition(o => o.ParentID == BaseParameter.MembershipID && o.Active == BaseParameter.Active).Select(o => o.ApplicationID.Value).ToListAsync();
                if (ListID.Count > 0)
                {
                    result.List = await _ApplicationRepository.GetByCondition(o => ListID.Contains(o.ID) && o.Active == true).ToListAsync();
                }
            }
            return result;
        }
    }
}

