namespace Service.Implement
{
    public class ChatHistoryService : BaseService<ChatHistory, IChatHistoryRepository>
    , IChatHistoryService
    {
        private readonly IChatHistoryRepository _ChatHistoryRepository;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        private readonly IMembershipRepository _MembershipRepository;
        private readonly ICategoryHRMPhongBanRepository _CategoryHRMPhongBanRepository;
        public ChatHistoryService(IChatHistoryRepository ChatHistoryRepository
            , IWebHostEnvironment webHostEnvironment

            , IMembershipRepository MembershipRepository
            , ICategoryHRMPhongBanRepository CategoryHRMPhongBanRepository


            ) : base(ChatHistoryRepository)
        {
            _ChatHistoryRepository = ChatHistoryRepository;
            _WebHostEnvironment = webHostEnvironment;

            _MembershipRepository = MembershipRepository;
            _CategoryHRMPhongBanRepository = CategoryHRMPhongBanRepository;
        }
        public virtual ChatMembership CovertMembershipToChatMembership(Membership Membership)
        {
            var ChatMembership = new ChatMembership();
            ChatMembership.ID = Membership.ID;
            ChatMembership.IsOffice = Membership.IsOffice;
            ChatMembership.Active = Membership.Active;
            ChatMembership.Name = Membership.Name;
            ChatMembership.Code = Membership.Code;
            ChatMembership.UserName = Membership.UserName;
            ChatMembership.Search = Membership.Search;
            ChatMembership.FileName = Membership.FileName;
            ChatMembership.CompanyID = Membership.CompanyID;
            ChatMembership.CompanyName = Membership.CompanyName;
            ChatMembership.CategoryHRMPhongBanID = Membership.CategoryHRMPhongBanID;
            ChatMembership.CategoryHRMPhongBanName = Membership.CategoryHRMPhongBanName;
            return ChatMembership;
        }
        public virtual List<ChatMembership> CovertListMembershipToChatMembership(List<Membership> ListMembership)
        {
            var ListChatMembership = new List<ChatMembership>();
            foreach (var Membership in ListMembership)
            {
                ListChatMembership.Add(CovertMembershipToChatMembership(Membership));
            }
            return ListChatMembership;
        }
        public virtual async Task<BaseResult<ChatHistory>> CreateAutoAsync(BaseParameter<ChatHistory> BaseParameter)
        {
            var result = new BaseResult<ChatHistory>();
            result.BaseModel = new ChatHistory();
            var ListMembership = await _MembershipRepository.GetByCondition(o => o.CompanyID == 16 && o.Active == true).ToListAsync();
            var ListCategoryHRMPhongBan = await _CategoryHRMPhongBanRepository.GetByCondition(o => o.Active == true).ToListAsync();
            foreach (var Membership in ListMembership)
            {
                var ListChatHistory = new List<ChatHistory>();

                var ChatHistory = new ChatHistory();
                ChatHistory.UpdateDate = GlobalHelper.InitializationDateTime;
                ChatHistory.SortOrder = 0;
                ChatHistory.RowVersion = 0;
                ChatHistory.Code = Membership.ID.ToString();
                ChatHistory.Name = "Dongjin AI";
                ChatHistory.Description = "Hãy trò chuyện với tôi";
                ChatHistory.FileName = "http://192.168.103.221:150/Image/logo.png";
                ChatHistory.ListChatMembership = new List<ChatMembership>();
                ChatHistory.ListChatMembership.Add(CovertMembershipToChatMembership(Membership));
                ListChatHistory.Add(ChatHistory);

                //ChatHistory = new ChatHistory();
                //ChatHistory.UpdateDate = GlobalHelper.InitializationDateTime;
                //ChatHistory.SortOrder = 100;
                //ChatHistory.RowVersion = 0;
                //ChatHistory.Code = "55e23931-45bf-4adf-9a46-98e247d6f463";
                //ChatHistory.Name = "DJG Office";
                //ChatHistory.Description = "Hãy trò chuyện với tôi";
                //ChatHistory.FileName = "http://192.168.103.221:150/Image/logo.png";
                //ChatHistory.ListChatMembership = CovertListMembershipToChatMembership(ListMembership.Where(o => o.IsOffice == true).ToList());
                //ListChatHistory.Add(ChatHistory);

                var CategoryHRMPhongBan = ListCategoryHRMPhongBan.Where(o => o.ID == Membership.CategoryHRMPhongBanID).FirstOrDefault();
                if (CategoryHRMPhongBan != null && CategoryHRMPhongBan.ID > 0)
                {
                    ChatHistory = new ChatHistory();
                    ChatHistory.UpdateDate = GlobalHelper.InitializationDateTime;
                    ChatHistory.SortOrder = 100;
                    ChatHistory.RowVersion = 0;
                    ChatHistory.Code = GlobalHelper.InitializationGUICode;
                    ChatHistory.Name = CategoryHRMPhongBan.Name;
                    ChatHistory.Description = "Hãy trò chuyện với tôi";
                    ChatHistory.FileName = "http://192.168.103.221:150/Image/logo.png";
                    ChatHistory.ListChatMembership = CovertListMembershipToChatMembership(ListMembership.Where(o => o.CategoryHRMPhongBanID == Membership.CategoryHRMPhongBanID).ToList());
                    ListChatHistory.Add(ChatHistory);
                }



                string folderPathRoot = Path.Combine(_WebHostEnvironment.WebRootPath, result.BaseModel.GetType().Name);
                bool isFolderExists = System.IO.Directory.Exists(folderPathRoot);
                if (!isFolderExists)
                {
                    System.IO.Directory.CreateDirectory(folderPathRoot);
                }
                string fileName = Membership.ID + ".json";
                string path = Path.Combine(folderPathRoot, fileName);
                string json = JsonConvert.SerializeObject(ListChatHistory);
                using (FileStream fs = new FileStream(path, FileMode.Create))
                {
                    using (StreamWriter w = new StreamWriter(fs, Encoding.UTF8))
                    {
                        w.WriteLine(json);
                    }
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<ChatHistory>> GetByMembershipIDToListAsync(BaseParameter<ChatHistory> BaseParameter)
        {
            var result = new BaseResult<ChatHistory>();
            if (BaseParameter.ID > 0)
            {
                result.BaseModel = new ChatHistory();
                string folderPathRoot = Path.Combine(_WebHostEnvironment.WebRootPath, result.BaseModel.GetType().Name);
                bool isFolderExists = System.IO.Directory.Exists(folderPathRoot);
                if (!isFolderExists)
                {
                    System.IO.Directory.CreateDirectory(folderPathRoot);
                }
                string fileName = BaseParameter.ID + ".json";
                string path = Path.Combine(folderPathRoot, fileName);
                bool isFileExists = System.IO.File.Exists(path);
                if (!isFileExists)
                {
                    result.List = new List<ChatHistory>();
                    string json = JsonConvert.SerializeObject(result.List);
                    using (FileStream fs = new FileStream(path, FileMode.Create))
                    {
                        using (StreamWriter w = new StreamWriter(fs, Encoding.UTF8))
                        {
                            w.WriteLine(json);
                        }
                    }
                }
                string jsonString = File.ReadAllText(path);
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };
                result.List = System.Text.Json.JsonSerializer.Deserialize<List<ChatHistory>>(jsonString, options);
            }
            return result;
        }
    }
}

