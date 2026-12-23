using RDData.Model;
using RDService.Interface;

namespace API.Controllers.v1;

[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
public class ApprovalOvertimeController : BaseController
{
    private readonly IApprovalOvertimeService _approvalOvertimeService;
    private readonly ILogger<ApprovalOvertimeController> _logger;

    public ApprovalOvertimeController(
        IApprovalOvertimeService approvalOvertimeService,
        ILogger<ApprovalOvertimeController> logger)
    {
        _approvalOvertimeService = approvalOvertimeService;
        _logger = logger;
    }

    [HttpPost]
    [Route("GetApprovedOrdersToListAsync")]
    public async Task<ActionResult<HRMTangCaOrderPagedDto>> GetApprovedOrdersToListAsync()
    {
        try
        {
            var serializedFilter = Request.Form["BaseParameter"].ToString();
            var filter = JsonConvert.DeserializeObject<HRMTangCaFilterDto>(serializedFilter);
            if (filter == null)
            {
                return BadRequest(new { Message = "Thông tin bộ lọc không hợp lệ." });
            }

            var result = await _approvalOvertimeService.GetApprovedOrdersPagedAsync(filter);
            return Ok(result);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Lỗi khi tải danh sách đơn tăng ca đã duyệt.");
            return StatusCode(500, new
            {
                StatusCode = 500,
                Message = "Không thể tải danh sách đơn tăng ca."
            });
        }
    }

    [HttpPost]
    [Route("ExportApprovedOrdersAsync")]
    public async Task<IActionResult> ExportApprovedOrdersAsync()
    {
        try
        {
            var serializedFilter = Request.Form["BaseParameter"].ToString();
            var filter = JsonConvert.DeserializeObject<HRMTangCaFilterDto>(serializedFilter);
            if (filter == null)
            {
                return BadRequest(new { Message = "Thông tin bộ lọc xuất danh sách đơn không hợp lệ." });
            }

            var companyCode = Request.Form["CompanyCode"].ToString();
            var export = await _approvalOvertimeService.ExportApprovedOrdersAsync(filter, companyCode);
            if (export == null)
            {
                return NotFound(new { Message = "Không có dữ liệu đơn tăng ca phù hợp để xuất." });
            }

            return File(export.Content, export.ContentType, export.FileName);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Lỗi khi xuất danh sách đơn tăng ca ra Excel.");
            return StatusCode(500, new
            {
                StatusCode = 500,
                Message = "Không thể xuất danh sách đơn tăng ca ra Excel."
            });
        }
    }
}
