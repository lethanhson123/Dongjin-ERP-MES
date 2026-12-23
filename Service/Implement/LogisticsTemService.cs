namespace Service.Implement
{
    public class LogisticsTemService : BaseService<LogisticsTem, ILogisticsTemRepository>
    , ILogisticsTemService
    {
        private readonly ILogisticsTemRepository _LogisticsTemRepository;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public LogisticsTemService(ILogisticsTemRepository LogisticsTemRepository, IWebHostEnvironment webHostEnvironment) : base(LogisticsTemRepository)
        {
            _LogisticsTemRepository = LogisticsTemRepository;
            _WebHostEnvironment = webHostEnvironment;
        }
        public virtual async Task<BaseResult<LogisticsTem>> GetByDate_SearchStringFilterToListAsync(BaseParameter<LogisticsTem> BaseParameter)
        {
            var result = new BaseResult<LogisticsTem>();
            result.List = new List<LogisticsTem>();
            if (BaseParameter.Date == null)
            {
                BaseParameter.Date = GlobalHelper.InitializationDateTime;
            }
            result.ListFilter = await GetByCondition(o => o.Date != null && o.Date.Value.Date == BaseParameter.Date.Value.Date).GroupBy(o => o.Note).Select(o => o.FirstOrDefault()).ToListAsync();
            if (!string.IsNullOrEmpty(BaseParameter.SearchStringFilter))
            {
                BaseParameter.SearchStringFilter = BaseParameter.SearchStringFilter.Trim();
                result.List = await GetByCondition(o => o.Date != null && o.Date.Value.Date == BaseParameter.Date.Value.Date && o.Note == BaseParameter.SearchStringFilter).ToListAsync();
            }
            else
            {
                result.List = await GetByCondition(o => o.Date != null && o.Date.Value.Date == BaseParameter.Date.Value.Date).ToListAsync();
            }
            return result;
        }
        public virtual async Task<BaseResult<LogisticsTem>> PrintByListAsync(BaseParameter<LogisticsTem> BaseParameter)
        {
            var result = new BaseResult<LogisticsTem>();
            string SheetName = this.GetType().Name;
            if (BaseParameter != null)
            {
                if (BaseParameter.List != null && BaseParameter.List.Count > 0)
                {
                    StringBuilder HTMLContent = new StringBuilder();
                    foreach (var item in BaseParameter.List)
                    {
                        if (item.Quantity == null)
                        {
                            item.Quantity = 1;
                        }
                        var MaterialName = item.MaterialName ?? GlobalHelper.InitializationString;
                        var MaterialCode = item.MaterialCode ?? GlobalHelper.InitializationString;
                        var Quantity = item.Quantity.Value.ToString("N0") ?? GlobalHelper.InitializationString;
                        var CategoryUnitName = item.CategoryUnitName ?? GlobalHelper.InitializationString;
                        var CategoryLocationName = item.CategoryLocationName ?? GlobalHelper.InitializationString;
                        for (int i = 0; i < item.Quantity01; i++)
                        {
                            HTMLContent.AppendLine(GlobalHelper.CreateHTMLLogisticsTem(_WebHostEnvironment.WebRootPath, MaterialName, MaterialCode, Quantity, CategoryUnitName, CategoryLocationName));
                        }
                    }

                    var ListID = BaseParameter.List.Select(o => o.ID).ToList();

                    string HTMLEmpty = GlobalHelper.InitializationString;
                    string physicalPathOpen = Path.Combine(_WebHostEnvironment.WebRootPath, GlobalHelper.HTML, "Empty.html");
                    using (FileStream fs = new FileStream(physicalPathOpen, FileMode.Open))
                    {
                        using (StreamReader r = new StreamReader(fs, Encoding.UTF8))
                        {
                            HTMLEmpty = r.ReadToEnd();
                        }
                    }
                    HTMLEmpty = HTMLEmpty.Replace(@"[Content]", HTMLContent.ToString());

                    string fileName = SheetName + "_" + GlobalHelper.InitializationDateTimeCode + ".html";
                    string physicalPathCreate = Path.Combine(_WebHostEnvironment.WebRootPath, GlobalHelper.Download, SheetName);
                    Directory.CreateDirectory(physicalPathCreate);
                    GlobalHelper.DeleteFilesByPath(physicalPathCreate);
                    string filePath = Path.Combine(physicalPathCreate, fileName);
                    using (FileStream fs = new FileStream(filePath, FileMode.Create))
                    {
                        using (StreamWriter w = new StreamWriter(fs, Encoding.UTF8))
                        {
                            await w.WriteLineAsync(HTMLEmpty);
                        }
                    }
                    result.Message = GlobalHelper.URLSite + "/" + GlobalHelper.Download + "/" + SheetName + "/" + fileName;
                }
            }
            return result;
        }
    }
}

