using RDData.Model;
using RDService.Interface;

namespace API.Controllers.v1;

[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
public class ApprovalOvertimeEmployeeController : BaseController
{
    private readonly IApprovalOvertimeEmployeeService _approvalOvertimeEmployeeService;
    private readonly ILogger<ApprovalOvertimeEmployeeController> _logger;

    public ApprovalOvertimeEmployeeController(
        IApprovalOvertimeEmployeeService approvalOvertimeEmployeeService,
        ILogger<ApprovalOvertimeEmployeeController> logger)
    {
        _approvalOvertimeEmployeeService = approvalOvertimeEmployeeService;
        _logger = logger;
    }

    [HttpPost]
    [Route("GetFilterOptionsAsync")]
    public async Task<ActionResult<HRMTangCaFilterOptionsDto>> GetFilterOptionsAsync()
    {
        try
        {
            var serializedFilter = Request.Form["BaseParameter"].ToString();
            var filter = JsonConvert.DeserializeObject<HRMTangCaReportFilterDto>(serializedFilter);
            if (filter == null)
            {
                return BadRequest(new { Message = "Thông tin bộ lọc option không hợp lệ." });
            }

            var result = await _approvalOvertimeEmployeeService
                .GetFilterOptionsAsync(filter.CompanyId, filter.Language);
            return Ok(result);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Lỗi khi tải danh sách option bộ phận tăng ca.");
            return StatusCode(500, new
            {
                StatusCode = 500,
                Message = "Không thể tải danh sách option bộ phận tăng ca."
            });
        }
    }

    [HttpPost]
    [Route("GetEmployeeOptionsAsync")]
    public async Task<ActionResult<HRMTangCaEmployeeOptionsPagedDto>> GetEmployeeOptionsAsync()
    {
        try
        {
            var filter = JsonConvert.DeserializeObject<HRMTangCaEmployeeOptionsFilterDto>(
                Request.Form["BaseParameter"].ToString());
            if (filter == null)
            {
                return BadRequest(new { Message = "Thông tin bộ lọc nhân viên không hợp lệ." });
            }
            return Ok(await _approvalOvertimeEmployeeService.GetEmployeeOptionsAsync(filter));
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { Message = exception.Message });
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Lỗi tải option nhân viên tăng ca.");
            return StatusCode(500, new { Message = "Không thể tải danh sách nhân viên tăng ca." });
        }
    }

    [HttpPost]
    [Route("GetEmployeeDepartmentOptionsAsync")]
    public async Task<ActionResult<List<HRMTangCaDepartmentOptionDto>>> GetEmployeeDepartmentOptionsAsync()
    {
        try
        {
            var filter = JsonConvert.DeserializeObject<HRMTangCaEmployeeFilterDto>(
                Request.Form["BaseParameter"].ToString());
            if (filter == null)
            {
                return BadRequest(new { Message = "Thông tin bộ lọc bộ phận không hợp lệ." });
            }
            return Ok(await _approvalOvertimeEmployeeService.GetEmployeeDepartmentOptionsAsync(filter));
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { Message = exception.Message });
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Lỗi tải option bộ phận nhân viên tăng ca.");
            return StatusCode(500, new { Message = "Không thể tải danh sách bộ phận tăng ca." });
        }
    }

    [HttpPost]
    [Route("GetEmployeeRequestDepartmentOptionsAsync")]
    public async Task<ActionResult<List<HRMTangCaRequestDepartmentOptionDto>>> GetEmployeeRequestDepartmentOptionsAsync()
    {
        try
        {
            var filter = JsonConvert.DeserializeObject<HRMTangCaEmployeeFilterDto>(
                Request.Form["BaseParameter"].ToString());
            if (filter == null)
            {
                return BadRequest(new { Message = "Thông tin bộ lọc bộ phận yêu cầu không hợp lệ." });
            }
            return Ok(await _approvalOvertimeEmployeeService.GetEmployeeRequestDepartmentOptionsAsync(filter));
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { Message = exception.Message });
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Lỗi tải option bộ phận yêu cầu tăng ca.");
            return StatusCode(500, new { Message = "Không thể tải danh sách bộ phận yêu cầu tăng ca." });
        }
    }

    [HttpPost]
    [Route("GetApprovedEmployeesToListAsync")]
    public async Task<ActionResult<HRMTangCaEmployeePagedDto>> GetApprovedEmployeesToListAsync()
    {
        try
        {
            var serializedFilter = Request.Form["BaseParameter"].ToString();
            var filter = JsonConvert.DeserializeObject<HRMTangCaEmployeeFilterDto>(serializedFilter);
            if (filter == null)
            {
                return BadRequest(new { Message = "Thông tin bộ lọc nhân viên không hợp lệ." });
            }

            var result = await _approvalOvertimeEmployeeService.GetApprovedEmployeesPagedAsync(filter);
            return Ok(result);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { Message = exception.Message });
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Lỗi khi tải danh sách các ca tăng ca.");
            return StatusCode(500, new
            {
                StatusCode = 500,
                Message = "Không thể tải danh sách các ca tăng ca."
            });
        }
    }

    [HttpPost]
    [Route("GetApprovedReportAsync")]
    public async Task<ActionResult<HRMTangCaReportDto>> GetApprovedReportAsync()
    {
        try
        {
            var serializedFilter = Request.Form["BaseParameter"].ToString();
            var filter = JsonConvert.DeserializeObject<HRMTangCaReportFilterDto>(serializedFilter);
            if (filter == null)
            {
                return BadRequest(new { Message = "Thông tin bộ lọc báo cáo không hợp lệ." });
            }

            var result = await _approvalOvertimeEmployeeService.GetApprovedReportAsync(filter);
            return Ok(result);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Lỗi khi tải báo cáo tăng ca.");
            return StatusCode(500, new
            {
                StatusCode = 500,
                Message = "Không thể tải báo cáo tăng ca."
            });
        }
    }

    [HttpPost]
    [Route("ExportApprovedEmployeesAsync")]
    public async Task<IActionResult> ExportApprovedEmployeesAsync()
    {
        try
        {
            var serializedFilter = Request.Form["BaseParameter"].ToString();
            var filter = JsonConvert.DeserializeObject<HRMTangCaEmployeeFilterDto>(serializedFilter);
            if (filter == null)
            {
                return BadRequest(new { Message = "Thông tin bộ lọc xuất chi tiết tăng ca không hợp lệ." });
            }

            var companyCode = Request.Form["CompanyCode"].ToString();
            var export = await _approvalOvertimeEmployeeService
                .ExportApprovedEmployeesAsync(filter, companyCode);
            if (export == null)
            {
                return NotFound(new { Message = "Không có dữ liệu chi tiết tăng ca phù hợp để xuất." });
            }

            return File(export.Content, export.ContentType, export.FileName);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { Message = exception.Message });
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Lỗi khi xuất chi tiết tăng ca ra Excel.");
            return StatusCode(500, new
            {
                StatusCode = 500,
                Message = "Không thể xuất chi tiết tăng ca ra Excel."
            });
        }
    }
}
