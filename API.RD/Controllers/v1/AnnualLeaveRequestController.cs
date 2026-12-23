namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class AnnualLeaveRequestController : BaseController<AnnualLeaveRequest, IAnnualLeaveRequestService>
    {
        private readonly IAnnualLeaveRequestService _AnnualLeaveRequestService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public AnnualLeaveRequestController(IAnnualLeaveRequestService AnnualLeaveRequestService, IWebHostEnvironment WebHostEnvironment) : base(AnnualLeaveRequestService, WebHostEnvironment)
        {
            _AnnualLeaveRequestService = AnnualLeaveRequestService;
            _WebHostEnvironment = WebHostEnvironment;
        }

        [HttpPost]
        [Route("SaveFullAsync")]
        public virtual async Task<BaseResult<AnnualLeaveRequest>> SaveFullAsync()
        {
            var result = new BaseResult<AnnualLeaveRequest>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<AnnualLeaveSaveModel>>(Request.Form["BaseParameter"]);
                result = await _AnnualLeaveRequestService.SaveFullAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }

        [HttpPost]
        [Route("GetByCompanyID_DateBegin_DateEnd_SearchStringToListAsync")]
        public virtual async Task<BaseResult<AnnualLeaveRequest>> GetByCompanyID_DateBegin_DateEnd_SearchStringToListAsync()
        {
            var result = new BaseResult<AnnualLeaveRequest>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<AnnualLeaveRequest>>(Request.Form["BaseParameter"]);
                var filter = JsonConvert.DeserializeObject<AnnualLeaveRequestFilter>(Request.Form["BaseParameter"].ToString());
                result = await _AnnualLeaveRequestService.GetByCompanyID_DateBegin_DateEnd_SearchStringToListAsync(BaseParameter, filter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }

        [HttpPost]
        [Route("GetPagedListAsync")]
        public virtual async Task<BaseResult<AnnualLeaveRequest>> GetPagedListAsync()
        {
            try
            {
                var filter = JsonConvert.DeserializeObject<AnnualLeaveRequestFilter>(
                    Request.Form["BaseParameter"].ToString());
                if (filter == null)
                {
                    return new BaseResult<AnnualLeaveRequest>
                    {
                        StatusCode = 400,
                        Message = "Thông tin bộ lọc đơn nghỉ phép không hợp lệ."
                    };
                }

                return await _AnnualLeaveRequestService.GetPagedListAsync(filter);
            }
            catch (Exception exception)
            {
                return new BaseResult<AnnualLeaveRequest>
                {
                    StatusCode = 500,
                    Message = exception.Message
                };
            }
        }

        [HttpPost]
        [Route("GetByDateBegin_DateEnd_SearchStringToListAsync")]
        public virtual async Task<BaseResult<AnnualLeaveRequest>> GetByDateBegin_DateEnd_SearchStringToListAsync()
        {
            var result = new BaseResult<AnnualLeaveRequest>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<AnnualLeaveRequest>>(Request.Form["BaseParameter"]);
                result = await _AnnualLeaveRequestService.GetByDateBegin_DateEnd_SearchStringToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }


        [HttpPost]
        [Route("GetDepartmentOptionsAsync")]
        public virtual async Task<ActionResult<List<AnnualLeaveDepartmentOptionDto>>> GetDepartmentOptionsAsync()
        {
            var baseParameter = JsonConvert.DeserializeObject<BaseParameter<AnnualLeaveRequest>>(
                Request.Form["BaseParameter"].ToString());
            return Ok(await _AnnualLeaveRequestService.GetDepartmentOptionsAsync(baseParameter));
        }

        [HttpPost]
        [Route("GetEmployeeOptionsAsync")]
        public async Task<ActionResult<BaseResult<AnnualLeaveRequestEmployeeOptionDto>>> GetEmployeeOptionsAsync()
        {
            try
            {
                var filter = JsonConvert.DeserializeObject<AnnualLeaveRequestFilter>(
                    Request.Form["BaseParameter"].ToString());
                if (filter == null || filter.CompanyID <= 0)
                {
                    return BadRequest(new { Message = "Thông tin bộ lọc nhân viên không hợp lệ." });
                }
                return Ok(await _AnnualLeaveRequestService.GetEmployeeOptionsAsync(filter));
            }
            catch (Exception)
            {
                return StatusCode(500, new { Message = "Không thể tải danh sách nhân viên nghỉ phép." });
            }
        }

        [HttpPost]
        [Route("GetByCompanyID_DateBegin_DateEnd_SearchStringToExcelAsync")]
        public virtual async Task<IActionResult> GetByCompanyID_DateBegin_DateEnd_SearchStringToExcelAsync()
        {
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<AnnualLeaveRequest>>(Request.Form["BaseParameter"]);
                if (BaseParameter == null)
                {
                    return BadRequest(new { Message = "Thông tin bộ lọc xuất Excel không hợp lệ." });
                }

                var filter = JsonConvert.DeserializeObject<AnnualLeaveRequestFilter>(Request.Form["BaseParameter"].ToString());
                var export = await _AnnualLeaveRequestService.GetByCompanyID_DateBegin_DateEnd_SearchStringToExcelAsync(BaseParameter, filter);
                if (export == null)
                {
                    return NotFound(new { Message = "Không có dữ liệu nghỉ phép phù hợp để xuất." });
                }

                return File(export.Content, export.ContentType, export.FileName);
            }
            catch (Exception)
            {
                return StatusCode(500, new { Message = "Không thể xuất dữ liệu nghỉ phép ra Excel." });
            }
        }

     
    }
}
