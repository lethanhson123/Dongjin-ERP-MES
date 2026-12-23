using RDService.Model;
using RDService.Implement;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace API.Controllers.v1
{
    /// <summary>
    /// Điều chuyển tài sản EAM với chuỗi phê duyệt RAD.
    /// Phiếu nằm ở DB ERP, phiếu duyệt nằm ở DB RAD.
    /// </summary>
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class EAMTransferController : ControllerBase
    {
        private readonly EAMTransferService _transferService;
        private readonly EAMTransferApprovalService _approvalService;
        private readonly IContactPersonLookup _contactPersonLookup;
        private readonly Context.Context.Context _erpContext;
        private readonly ILogger<EAMTransferController> _logger;

        public EAMTransferController(
            EAMTransferService transferService,
            EAMTransferApprovalService approvalService,
            IContactPersonLookup contactPersonLookup,
            Context.Context.Context erpContext,
            ILogger<EAMTransferController> logger)
        {
            _transferService = transferService;
            _approvalService = approvalService;
            _contactPersonLookup = contactPersonLookup;
            _erpContext = erpContext;
            _logger = logger;
        }

        /// <summary>
        /// ID người dùng hiện tại. Token ERP phát ra claim "ID" (xem MembershipService.AuthenticationAsync),
        /// không dùng NameIdentifier/UserId như RADWebApp.
        /// </summary>
        protected long CurrentUserId
        {
            get
            {
                var raw = User?.FindFirst("ID")?.Value
                          ?? User?.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
                          ?? User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                return long.TryParse(raw, out var id) ? id : 0;
            }
        }

        protected string? CurrentUserName =>
            User?.FindFirst("Name")?.Value
            ?? User?.FindFirst(ClaimTypes.Name)?.Value
            ?? User?.Identity?.Name;

        private async Task<(long ErpUserId, int ContactPersonId, string? EmployeeCode, string? FullName)> ResolveCurrentUserAsync()
        {
            var erpUserId = CurrentUserId;
            if (erpUserId <= 0)
                return (0, 0, null, CurrentUserName);

            var membership = await _erpContext.Membership
                .AsNoTracking()
                .Where(x => x.ID == erpUserId && x.Active == true)
                .Select(x => new { x.ID, x.UserName, x.Name })
                .FirstOrDefaultAsync();

            var employeeCode = membership?.UserName;
            if (string.IsNullOrWhiteSpace(employeeCode))
                return (erpUserId, 0, null, membership?.Name ?? CurrentUserName);

            var people = await _contactPersonLookup.FindByEmployeeCodesAsync(new[] { employeeCode });
            if (!people.TryGetValue(employeeCode, out var contactPerson))
                return (erpUserId, 0, employeeCode, membership?.Name ?? CurrentUserName);

            return (erpUserId, (int)contactPerson.Id, employeeCode,
                contactPerson.FullName ?? membership?.Name ?? CurrentUserName);
        }

        private async Task<(long ErpUserId, int ContactPersonId, string? EmployeeCode, string? FullName)> RequireCurrentUserAsync()
        {
            var user = await ResolveCurrentUserAsync();
            if (user.ErpUserId <= 0 || user.ContactPersonId <= 0)
                throw new InvalidOperationException("Không xác định được tài khoản hiện tại trong ContactPerson RAD.");
            return user;
        }

        [HttpPost]
        [Route("GetEligibleAssets")]
        public async Task<object> GetEligibleAssets([FromBody] List<long>? assetIds)
        {
            try
            {
                var data = await _transferService.GetEligibleAssetsAsync(assetIds ?? new List<long>());
                return Ok(new { success = true, data });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        [Route("Preview")]
        public async Task<object> Preview([FromBody] TransferPreviewModel model)
        {
            try
            {
                var currentUser = await RequireCurrentUserAsync();
                var data = await _transferService.BuildPreviewAsync(model, currentUser.ContactPersonId);
                return Ok(new { success = data.CanSubmit, data, message = data.Errors.FirstOrDefault() });
            }
            catch (InvalidOperationException ex)
            {
                // Tài khoản chưa gắn ContactPerson bên RAD: lỗi nghiệp vụ, không phải lỗi hệ thống.
                _logger.LogWarning(ex, "EAMTransfer Preview: current user has no ContactPerson.");
                return Conflict(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "EAMTransfer Preview failed. AssetIds={AssetIds}", string.Join(",", model?.AssetIds ?? new List<long>()));
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        [Route("Create")]
        public async Task<object> Create([FromBody] CreateTransferRequestModel model)
        {
            try
            {
                var currentUser = await RequireCurrentUserAsync();
                var result = await _transferService.CreateAsync(
                    model,
                    currentUser.ContactPersonId,
                    currentUser.EmployeeCode,
                    currentUser.FullName,
                    currentUser.ErpUserId);
                if (result.RequestId <= 0 && !result.Success)
                {
                    return Ok(new { success = false, message = result.Message, data = result });
                }
                if (!result.Success)
                {
                    return Ok(new { success = false, message = result.Message, data = result });
                }
                return Ok(new { success = true, message = result.Message, data = result });
            }
            catch (DbUpdateException ex)
            {
                var detail = GetInnermostExceptionMessage(ex);
                _logger.LogError(ex, "EAMTransfer Create failed while saving ERP/RAD data. AssetIds={AssetIds}, IdempotencyKey={IdempotencyKey}",
                    string.Join(",", model?.AssetIds ?? new List<long>()), model?.IdempotencyKey);
                return StatusCode(500, new { success = false, message = detail });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "EAMTransfer Create failed. AssetIds={AssetIds}, IdempotencyKey={IdempotencyKey}",
                    string.Join(",", model?.AssetIds ?? new List<long>()), model?.IdempotencyKey);
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        private static string GetInnermostExceptionMessage(Exception exception)
        {
            var current = exception;
            while (current.InnerException != null) current = current.InnerException;
            return current.Message;
        }

        [HttpPost]
        [Route("List")]
        public async Task<object> List([FromBody] TransferListQuery query)
        {
            try
            {
                var currentUser = await RequireCurrentUserAsync();
                var data = await _transferService.GetListAsync(query, currentUser.ContactPersonId);
                return Ok(new { success = true, data });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        [Route("GetByID")]
        public async Task<object> GetByID([FromBody] IdRequest model)
        {
            try
            {
                var data = await _transferService.GetDetailAsync(model?.Id ?? 0);
                if (data == null) return Ok(new { success = false, message = "Không tìm thấy phiếu điều chuyển." });
                return Ok(new { success = true, data });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        [Route("GetByAsset")]
        public async Task<object> GetByAsset([FromBody] IdRequest model)
        {
            try
            {
                var data = await _transferService.GetByAssetAsync(model?.AssetId ?? 0);
                return Ok(new { success = true, data });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        [Route("Cancel")]
        public async Task<object> Cancel([FromBody] IdRequest model)
        {
            try
            {
                var currentUser = await RequireCurrentUserAsync();
                var (ok, message) = await _transferService.CancelAsync(model?.Id ?? 0, currentUser.ContactPersonId);
                return Ok(new { success = ok, message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        [Route("ProcessApproval")]
        public async Task<object> ProcessApproval([FromBody] ApprovalActionRequest model)
        {
            try
            {
                if (model == null || model.ApprovalRequestId <= 0)
                {
                    return Ok(new { success = false, message = "Thiếu yêu cầu phê duyệt." });
                }

                var currentUser = await RequireCurrentUserAsync();
                var (ok, message) = await _approvalService.ProcessAsync(
                    model.ApprovalRequestId,
                    currentUser.ContactPersonId,
                    model.IsApproved,
                    model.Comment);


                return Ok(new { success = ok, message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
    }

    public class ApprovalActionRequest
    {
        public int ApprovalRequestId { get; set; }
        public bool IsApproved { get; set; }
        public string? Comment { get; set; }
    }

    public class IdRequest
    {
        public long Id { get; set; }
        public long AssetId { get; set; }
    }
}
