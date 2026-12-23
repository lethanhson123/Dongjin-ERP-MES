using Service.Implement;

namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class HRMCaLamViecKeHoachController : BaseController<HRMCaLamViecKeHoach, IHRMCaLamViecKeHoachService>
    {
        private readonly Context.Context.Context _context;
        private readonly IHRMCaLamViecKeHoachService _HRMCaLamViecKeHoachService;
        private readonly IHRMCaLamViecKeHoachRepository _HRMCaLamViecKeHoachRepository;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public HRMCaLamViecKeHoachController(IHRMCaLamViecKeHoachService HRMCaLamViecKeHoachService, IWebHostEnvironment WebHostEnvironment, Context.Context.Context context) : base(HRMCaLamViecKeHoachService, WebHostEnvironment)
        {
            _HRMCaLamViecKeHoachService = HRMCaLamViecKeHoachService;
            _WebHostEnvironment = WebHostEnvironment;
            _context = context;
        }


        [HttpPost]
        [Route("GetByCompanyIDAndCategoryPhongBanIDAndDateToListAsync")]
        public async Task<BaseResult<HRMCaLamViecKeHoach>> GetByCompanyIDAndCategoryPhongBanIDAndDateToListAsync()
        {
            var result = new BaseResult<HRMCaLamViecKeHoach>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMCaLamViecKeHoach>>(Request.Form["BaseParameter"]);
                result = await _HRMCaLamViecKeHoachService.GetByCompanyIDAndCategoryPhongBanIDAndDateToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }



        [HttpPost]
        [Route("GetByCompanyIDAndCategoryPhongBanIDAndDateToExcelAsync")]
        public async Task<BaseResult<HRMCaLamViecKeHoach>> GetByCompanyIDAndCategoryPhongBanIDAndDateToExcelAsync()
        {
            var result = new BaseResult<HRMCaLamViecKeHoach>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMCaLamViecKeHoach>>(Request.Form["BaseParameter"]);
                result = await _HRMCaLamViecKeHoachService.GetByCompanyIDAndCategoryPhongBanIDAndDateToExcelAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }

        [HttpPost]
        [Route("Save20260930Async")]
        public async Task<BaseResult<HRMCaLamViecKeHoach>> Save20260930Async()
        {
            var result = new BaseResult<HRMCaLamViecKeHoach>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMCaLamViecKeHoach>>(Request.Form["BaseParameter"]);
                result = await _HRMCaLamViecKeHoachService.Save20260930Async(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }


        [HttpPost]
        [Route("Save20261007")]
        public async Task<BaseResult<HRMCaLamViecKeHoach>> Save20261007()
        {

            var result = new BaseResult<HRMCaLamViecKeHoach>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMCaLamViecKeHoach>>(Request.Form["BaseParameter"]);
                if (BaseParameter != null)
                {
                    if (BaseParameter.CompanyID > 0)
                    {
                        var file = Request.Form.Files[0];
                        if (file == null || file.Length == 0)
                        {
                        }
                        if (file != null)
                        {
                            string fileExtension = Path.GetExtension(file.FileName);
                            BaseParameter.BaseModel = new HRMCaLamViecKeHoach();
                            BaseParameter.BaseModel.FileName = BaseParameter.BaseModel.GetType().Name + "_" + BaseParameter.BaseModel.ID + "_" + GlobalHelper.InitializationDateTimeCode0001 + fileExtension;
                            string folderPath = Path.Combine(_WebHostEnvironment.WebRootPath, GlobalHelper.Upload, BaseParameter.BaseModel.GetType().Name);
                            bool isFolderExists = System.IO.Directory.Exists(folderPath);

                            if (!isFolderExists)
                            {
                                System.IO.Directory.CreateDirectory(folderPath);
                            }

                            var physicalPath = Path.Combine(folderPath, BaseParameter.BaseModel.FileName);
                            using (var stream = new FileStream(physicalPath, FileMode.Create))
                            {
                                file.CopyTo(stream);
                            }

                            FileInfo fileLocation = new FileInfo(physicalPath);

                            if (fileLocation.Length > 0)
                            {
                                using (ExcelPackage package = new ExcelPackage(fileLocation))
                                {
                                    if (package.Workbook.Worksheets.Count > 0)
                                    {
                                        ExcelWorksheet workSheet = package.Workbook.Worksheets[1];
                                        if (workSheet != null)
                                        {
                                            int totalRows = workSheet.Dimension.Rows;
                                            for (int j = 2; j <= totalRows; j++)
                                            {
                                                var HRMCaLamViecKeHoach = new HRMCaLamViecKeHoach();

                                                if (workSheet.Cells["B" + j].Value != null)
                                                {
                                                    HRMCaLamViecKeHoach.MembershipCode = workSheet.Cells["B" + j].Value.ToString().Trim();
                                                }
                                                if (HRMCaLamViecKeHoach.MembershipCode != null)
                                                {
                                                    var membership = await _context.Membership.AsNoTracking().FirstOrDefaultAsync(item => item.UserName == HRMCaLamViecKeHoach.MembershipCode);
                                                    HRMCaLamViecKeHoach.MembershipID = (int)membership.ID;
                                                    HRMCaLamViecKeHoach.MembershipName = membership.Name;
                                                    HRMCaLamViecKeHoach.CompanyID = membership.CompanyID;
                                                }
                                                if (HRMCaLamViecKeHoach.CompanyID != null)
                                                {
                                                    var company = await _context.Company.AsNoTracking().FirstOrDefaultAsync(item => item.ID == HRMCaLamViecKeHoach.CompanyID);
                                                    HRMCaLamViecKeHoach.CompanyName = company.Name;
                                                }
                                                if (workSheet.Cells["C" + j].Value != null)
                                                {
                                                    HRMCaLamViecKeHoach.CategoryHRMCaLamViecName = workSheet.Cells["C" + j].Value.ToString().Trim();
                                                }
                                                if (HRMCaLamViecKeHoach.CategoryHRMCaLamViecName != null)
                                                {
                                                    var CategoryHRMCaLamViec = await _context.CategoryHRMCaLamViec.AsNoTracking().FirstOrDefaultAsync(item => item.Name == HRMCaLamViecKeHoach.CategoryHRMCaLamViecName);
                                                    HRMCaLamViecKeHoach.CategoryHRMCaLamViecID = (int)CategoryHRMCaLamViec.ID;
                                                }
                                                if (workSheet.Cells["D" + j].Value != null)
                                                {
                                                    HRMCaLamViecKeHoach.CategoryHRMCaLamViecName = workSheet.Cells["D" + j].Value.ToString().Trim();
                                                }
                                                BaseParameter.BaseModel = HRMCaLamViecKeHoach;
                                                await _HRMCaLamViecKeHoachRepository.Save20260930Async(BaseParameter.BaseModel);
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch
            {

            }


            return result;

        }

        [HttpPost]
        [Route("Save20261007Async")]
        public virtual async Task<BaseResult<HRMCaLamViecKeHoach>> Save20261007Async()
        {
            var result = new BaseResult<HRMCaLamViecKeHoach>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMCaLamViecKeHoach>>(Request.Form["BaseParameter"]);
                result = await _HRMCaLamViecKeHoachService.Save20261007Async(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }

        [HttpPost]
        [Route("SaveListAsync")]
        public override async Task<BaseResult<HRMCaLamViecKeHoach>> SaveListAsync()
        {
            var result = new BaseResult<HRMCaLamViecKeHoach>
            {
                List = new List<HRMCaLamViecKeHoach>()
            };

            try
            {
                var baseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMCaLamViecKeHoach>>(
                    Request.Form["BaseParameter"]);

                if (baseParameter?.List == null || baseParameter.List.Count == 0)
                {
                    result.StatusCode = 400;
                    result.Message = "Danh sách kế hoạch ca làm việc không được để trống.";
                    return result;
                }

                var saveResult = await _HRMCaLamViecKeHoachService.SaveListAsync(baseParameter);
                result.List = saveResult.List;
                result.StatusCode = saveResult.StatusCode;
                result.Message = saveResult.Message;
                return result;
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }

            return result;
        }

        [HttpPost]
        [RequestSizeLimit(512 * 1024 * 1024)]
        [Route("ReadExcelToListAsync")]
        public virtual async Task<BaseResult<HRMCaLamViecKeHoach>> ReadExcelToListAsync()
        {
            var result = new BaseResult<HRMCaLamViecKeHoach>();
            result.List = new List<HRMCaLamViecKeHoach>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMCaLamViecKeHoach>>(Request.Form["BaseParameter"]);
                if (Request.Form.Files.Count > 0)
                {
                    var file = Request.Form.Files[0];
                    if (file != null && file.Length > 0)
                    {
                        string fileExtension = Path.GetExtension(file.FileName);
                        string fileName = "CaLamViec_" + GlobalHelper.InitializationDateTimeCode0001 + fileExtension;
                        string folderPath = Path.Combine(_WebHostEnvironment.WebRootPath, GlobalHelper.Upload, "HRMCaLamViecKeHoach");
                        bool isFolderExists = System.IO.Directory.Exists(folderPath);
                        if (!isFolderExists)
                        {
                            System.IO.Directory.CreateDirectory(folderPath);
                        }
                        var physicalPath = Path.Combine(folderPath, fileName);
                        using (var stream = new FileStream(physicalPath, FileMode.Create))
                        {
                            file.CopyTo(stream);
                        }
                        FileInfo fileLocation = new FileInfo(physicalPath);
                        if (fileLocation.Length > 0)
                        {
                            var ListHRMCaLamViecKeHoach = new List<HRMCaLamViecKeHoach>();
                            using (ExcelPackage package = new ExcelPackage(fileLocation))
                            {
                                if (package.Workbook.Worksheets.Count > 0)
                                {
                                    ExcelWorksheet workSheet = package.Workbook.Worksheets[1];
                                    if (workSheet != null && workSheet.Dimension != null)
                                    {
                                       
                                        int totalRows = workSheet.Dimension.End.Row;

                                        for (int j = 2; j <= totalRows; j++)
                                        {
                                            var HRMCaLamViecKeHoach = new HRMCaLamViecKeHoach();

                                            if (workSheet.Cells["B" + j].Value != null)
                                            {
                                                HRMCaLamViecKeHoach.MembershipCode = workSheet.Cells["B" + j].Value.ToString().Trim();
                                            }

                                            if (workSheet.Cells["C" + j].Value != null)
                                            {
                                                HRMCaLamViecKeHoach.CategoryHRMCaLamViecName = workSheet.Cells["C" + j].Value.ToString().Trim();
                                            }

                                            HRMCaLamViecKeHoach.Date = GlobalHelper.ReadExcelDate(workSheet.Cells["D" + j].Value, workSheet.Cells["D" + j].Text);
                                            HRMCaLamViecKeHoach.DateEnd = GlobalHelper.ReadExcelDate(workSheet.Cells["E" + j].Value, workSheet.Cells["E" + j].Text);

                                            if (!string.IsNullOrEmpty(HRMCaLamViecKeHoach.MembershipCode))
                                            {
                                                ListHRMCaLamViecKeHoach.Add(HRMCaLamViecKeHoach);
                                            }
                                        }
                                    }
                                }
                            }
                            var BaseParameterRead = new BaseParameter<HRMCaLamViecKeHoach>();
                            BaseParameterRead.List = ListHRMCaLamViecKeHoach;
                            result = await _HRMCaLamViecKeHoachService.ReadExcelToListAsync(BaseParameterRead);
                        }
                        if (System.IO.File.Exists(physicalPath))
                        {
                            System.IO.File.Delete(physicalPath);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }
    }
}
