namespace Service.Implement
{
    public class CategoryChuyenLapRapService : BaseService<CategoryChuyenLapRap, ICategoryChuyenLapRapRepository>
    , ICategoryChuyenLapRapService
    {
        private readonly ICategoryChuyenLapRapRepository _CategoryChuyenLapRapRepository;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public CategoryChuyenLapRapService(ICategoryChuyenLapRapRepository CategoryChuyenLapRapRepository, IWebHostEnvironment webHostEnvironment) : base(CategoryChuyenLapRapRepository)
        {
            _CategoryChuyenLapRapRepository = CategoryChuyenLapRapRepository;
            _WebHostEnvironment = webHostEnvironment;
        }
        public override void BaseInitialization(CategoryChuyenLapRap model)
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
    }
}

