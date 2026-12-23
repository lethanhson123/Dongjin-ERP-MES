using Microsoft.IdentityModel.Tokens;

namespace Service.Implement
{
    public class ChatService : BaseService<Chat, IChatRepository>
    , IChatService
    {
        private readonly IChatRepository _ChatRepository;
        private readonly IWebHostEnvironment _WebHostEnvironment;

        public ChatService(IChatRepository ChatRepository
            , IWebHostEnvironment webHostEnvironment


            ) : base(ChatRepository)
        {
            _ChatRepository = ChatRepository;
            _WebHostEnvironment = webHostEnvironment;

        }
        public override async Task<BaseResult<Chat>> SaveAsync(BaseParameter<Chat> BaseParameter)
        {
            var result = new BaseResult<Chat>();
            if (!string.IsNullOrEmpty(BaseParameter.Code))
            {
                if (BaseParameter.BaseModel != null)
                {
                    BaseParameter.BaseModel.UpdateDate = GlobalHelper.InitializationDateTime;
                    result.BaseModel = new Chat();
                    string folderPathRoot = Path.Combine(_WebHostEnvironment.WebRootPath, result.BaseModel.GetType().Name);
                    bool isFolderExists = System.IO.Directory.Exists(folderPathRoot);
                    if (!isFolderExists)
                    {
                        System.IO.Directory.CreateDirectory(folderPathRoot);
                    }
                    string fileName = BaseParameter.Code + ".json";
                    string path = Path.Combine(folderPathRoot, fileName);
                    string jsonString = File.ReadAllText(path);
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };
                    result.List = System.Text.Json.JsonSerializer.Deserialize<List<Chat>>(jsonString, options);
                    if (!string.IsNullOrEmpty(BaseParameter.BaseModel.Description))
                    {
                        for (int i = 0; i < BaseParameter.BaseModel.Description.Split(';').Length; i++)
                        {
                            var Description = BaseParameter.BaseModel.Description.Split(';')[i];
                            if (!string.IsNullOrEmpty(Description))
                            {
                                var ChatAdd = new Chat();
                                ChatAdd.Code = BaseParameter.BaseModel.Code;
                                ChatAdd.UpdateDate = BaseParameter.BaseModel.UpdateDate;
                                ChatAdd.ParentID = BaseParameter.BaseModel.ParentID;
                                ChatAdd.ParentName = BaseParameter.BaseModel.ParentName;
                                ChatAdd.FileName = BaseParameter.BaseModel.FileName;

                                ChatAdd.IsSpecial = true;
                                ChatAdd.Name = Description;
                                try
                                {
                                    ChatAdd.URL = BaseParameter.BaseModel.URL.Split(';')[i];
                                    ChatAdd.FTP = BaseParameter.BaseModel.FTP.Split(';')[i];
                                    ChatAdd.FileExtension = BaseParameter.BaseModel.FileExtension.Split(';')[i];
                                    switch (ChatAdd.FileExtension)
                                    {
                                        case ".png":
                                        case ".jpg":
                                        case ".jpeg":
                                        case ".webp":
                                        case ".gif":
                                        case ".bmp":
                                            ChatAdd.Description = $"<a target='_blank' href='{ChatAdd.URL}' title='{ChatAdd.URL}'><img src='{ChatAdd.URL}' title='{ChatAdd.URL}' alt='{ChatAdd.URL}' width='300' height='200' /></a>";
                                            break;
                                        case ".mp4":
                                        case ".webm":
                                        case ".mov":
                                        case ".avi":
                                            fileName = ChatAdd.Code + "_" + GlobalHelper.InitializationDateTimeCode + ".jpg";
                                            folderPathRoot = Path.Combine(_WebHostEnvironment.WebRootPath, GlobalHelper.Upload, ChatAdd.GetType().Name, ChatAdd.Code);
                                            isFolderExists = System.IO.Directory.Exists(folderPathRoot);
                                            if (!isFolderExists)
                                            {
                                                System.IO.Directory.CreateDirectory(folderPathRoot);
                                            }
                                            var outputImagePath = Path.Combine(folderPathRoot, fileName);
                                            VideoHelper.MediaToolkitGetFirstFrame(ChatAdd.FTP, outputImagePath);
                                            var URL = GlobalHelper.URLSite + "/" + GlobalHelper.Upload + "/" + ChatAdd.GetType().Name + "/" + ChatAdd.Code + "/" + fileName;
                                            ChatAdd.Description = $"<a target='_blank' href='{ChatAdd.URL}' title='{ChatAdd.URL}'><img src='{URL}' title='{URL}' alt='{URL}' width='300' height='400' /><h6 style='color: #ffffff;'>Video</h6></a>";
                                            //ChatAdd.Description = $"<a target='_blank' href='{ChatAdd.URL}' title='{ChatAdd.URL}'><video src='{ChatAdd.URL}' controls width='300'></video></a>";
                                            break;
                                        default:
                                            ChatAdd.Description = $"<a style='color: #ffffff !important;' target='_blank' href='{ChatAdd.URL}' title='{ChatAdd.URL}'>[File]{ChatAdd.Name}</a>";
                                            break;
                                    }
                                }
                                catch (Exception ex)
                                {
                                    string mes = ex.Message;
                                }
                                result.List.Add(ChatAdd);
                            }
                        }
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(BaseParameter.BaseModel.Name))
                        {
                            if (BaseParameter.BaseModel.Name.Contains("http://") || BaseParameter.BaseModel.Name.Contains("https://"))
                            {
                                BaseParameter.BaseModel.IsSpecial = true;
                                BaseParameter.BaseModel.Description = "<a style='color: #ffffff !important;' target='_blank' href='" + BaseParameter.BaseModel.Name + "' title='" + BaseParameter.BaseModel.Name + "'>" + BaseParameter.BaseModel.Name + "</a>";
                            }
                            if (BaseParameter.BaseModel.Name.Contains("<img"))
                            {
                                string pattern = "src=\"([^\"]+)\"";
                                Match match = Regex.Match(BaseParameter.BaseModel.Name, pattern);
                                var ImageValue = GlobalHelper.InitializationString;
                                fileName = BaseParameter.BaseModel.Code + "_" + GlobalHelper.InitializationDateTimeCode + ".jpg";
                                folderPathRoot = Path.Combine(_WebHostEnvironment.WebRootPath, GlobalHelper.Upload, BaseParameter.BaseModel.GetType().Name, BaseParameter.BaseModel.Code);
                                isFolderExists = System.IO.Directory.Exists(folderPathRoot);
                                if (!isFolderExists)
                                {
                                    System.IO.Directory.CreateDirectory(folderPathRoot);
                                }
                                var outputImagePath = Path.Combine(folderPathRoot, fileName);
                                if (match.Success)
                                {
                                    ImageValue = match.Groups[1].Value;
                                    ImageHelper.SaveBase64Image(ImageValue, outputImagePath);
                                }
                                BaseParameter.BaseModel.URL = GlobalHelper.URLSite + "/" + GlobalHelper.Upload + "/" + BaseParameter.BaseModel.GetType().Name + "/" + BaseParameter.BaseModel.Code + "/" + fileName;
                                BaseParameter.BaseModel.Name = GlobalHelper.InitializationString;
                                BaseParameter.BaseModel.IsSpecial = true;
                                BaseParameter.BaseModel.Description = $"<a target='_blank' href='{BaseParameter.BaseModel.URL}' title='{BaseParameter.BaseModel.URL}'><img src='{BaseParameter.BaseModel.URL}' title='{BaseParameter.BaseModel.URL}' alt='{BaseParameter.BaseModel.URL}' width='300' height='200' /></a>";
                                //BaseParameter.BaseModel.Description = "<a style='color: #ffffff !important;' target='_blank' href='" + ImageValue + "'>" + BaseParameter.BaseModel.Name + "</a>";
                            }
                            result.List.Add(BaseParameter.BaseModel);
                        }
                    }


                    string json = JsonConvert.SerializeObject(result.List);
                    using (FileStream fs = new FileStream(path, FileMode.Create))
                    {
                        using (StreamWriter w = new StreamWriter(fs, Encoding.UTF8))
                        {
                            w.WriteLine(json);
                        }
                    }

                    if (BaseParameter.BaseModel.ParentID > 0)
                    {
                        var ChatHistory = new ChatHistory();
                        folderPathRoot = Path.Combine(_WebHostEnvironment.WebRootPath, ChatHistory.GetType().Name);
                        fileName = BaseParameter.BaseModel.ParentID + ".json";
                        path = Path.Combine(folderPathRoot, fileName);
                        jsonString = File.ReadAllText(path);
                        options = new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        };
                        var ListChatHistory = System.Text.Json.JsonSerializer.Deserialize<List<ChatHistory>>(jsonString, options);
                        if (ListChatHistory != null && ListChatHistory.Count > 0)
                        {
                            for (var i = 0; i < ListChatHistory.Count; i++)
                            {
                                if (ListChatHistory[i].Code == BaseParameter.Code)
                                {
                                    ListChatHistory[i].UpdateDate = GlobalHelper.InitializationDateTime;
                                    ListChatHistory[i].Description = BaseParameter.BaseModel.ParentName + ": " + BaseParameter.BaseModel.Name;
                                    ListChatHistory[i].RowVersion = ListChatHistory[i].RowVersion ?? 0;
                                    ListChatHistory[i].RowVersion = ListChatHistory[i].RowVersion + 1;

                                    if (ListChatHistory[i].ListChatMembership != null && ListChatHistory[i].ListChatMembership.Count > 1)
                                    {
                                        foreach (var Membership in ListChatHistory[i].ListChatMembership)
                                        {
                                            var ChatHistory001 = new ChatHistory();
                                            folderPathRoot = Path.Combine(_WebHostEnvironment.WebRootPath, ChatHistory001.GetType().Name);
                                            fileName = Membership.ID + ".json";
                                            path = Path.Combine(folderPathRoot, fileName);
                                            jsonString = File.ReadAllText(path);
                                            options = new JsonSerializerOptions
                                            {
                                                PropertyNameCaseInsensitive = true
                                            };

                                            var ListChatHistory001 = System.Text.Json.JsonSerializer.Deserialize<List<ChatHistory>>(jsonString, options);
                                            if (ListChatHistory001 != null && ListChatHistory001.Count > 0)
                                            {
                                                for (var j = 0; j < ListChatHistory.Count; j++)
                                                {
                                                    if (ListChatHistory001[j].Code == BaseParameter.Code)
                                                    {
                                                        ListChatHistory001[j].UpdateDate = GlobalHelper.InitializationDateTime;
                                                        ListChatHistory001[j].Description = BaseParameter.BaseModel.ParentName + ": " + BaseParameter.BaseModel.Name;
                                                        ListChatHistory001[j].RowVersion = ListChatHistory001[j].RowVersion ?? 0;
                                                        ListChatHistory001[j].RowVersion = ListChatHistory001[j].RowVersion + 1;
                                                        j = ListChatHistory001.Count;
                                                    }
                                                }
                                                folderPathRoot = Path.Combine(_WebHostEnvironment.WebRootPath, ChatHistory001.GetType().Name);
                                                fileName = Membership.ID + ".json";
                                                path = Path.Combine(folderPathRoot, fileName);
                                                json = JsonConvert.SerializeObject(ListChatHistory001);
                                                using (FileStream fs = new FileStream(path, FileMode.Create))
                                                {
                                                    using (StreamWriter w = new StreamWriter(fs, Encoding.UTF8))
                                                    {
                                                        w.WriteLine(json);
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    i = ListChatHistory.Count;
                                }
                            }
                            folderPathRoot = Path.Combine(_WebHostEnvironment.WebRootPath, ChatHistory.GetType().Name);
                            fileName = BaseParameter.BaseModel.ParentID + ".json";
                            path = Path.Combine(folderPathRoot, fileName);
                            json = JsonConvert.SerializeObject(ListChatHistory);
                            using (FileStream fs = new FileStream(path, FileMode.Create))
                            {
                                using (StreamWriter w = new StreamWriter(fs, Encoding.UTF8))
                                {
                                    w.WriteLine(json);
                                }
                            }


                        }

                    }
                }
            }
            return result;
        }
        public override async Task<BaseResult<Chat>> GetByCodeToListAsync(BaseParameter<Chat> BaseParameter)
        {
            var result = new BaseResult<Chat>();
            if (!string.IsNullOrEmpty(BaseParameter.Code))
            {
                result.BaseModel = new Chat();
                string folderPathRoot = Path.Combine(_WebHostEnvironment.WebRootPath, result.BaseModel.GetType().Name);
                bool isFolderExists = System.IO.Directory.Exists(folderPathRoot);
                if (!isFolderExists)
                {
                    System.IO.Directory.CreateDirectory(folderPathRoot);
                }
                string fileName = BaseParameter.Code + ".json";
                string path = Path.Combine(folderPathRoot, fileName);
                bool isFileExists = System.IO.File.Exists(path);
                if (!isFileExists)
                {
                    result.List = new List<Chat>();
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
                result.List = System.Text.Json.JsonSerializer.Deserialize<List<Chat>>(jsonString, options);
            }
            return result;
        }
    }
}

