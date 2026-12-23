using Data.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Text;
using Repository.Interface;
using Service.Interface;
using Service.Model;
using API.ZKTeco;
namespace API.ZkemKeeper.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class ZKController : ControllerBase
    {
        private readonly IHRMChamCongLichSuService _HRMChamCongLichSuService;
        private readonly IMembershipRepository _MembershipRepository;
        private readonly IZKTecoAttendanceSyncService _ZKTecoAttendanceSyncService;
        public ZKController(IHRMChamCongLichSuService HRMChamCongLichSuService,
            IMembershipRepository MembershipRepository,
            IZKTecoAttendanceSyncService ZKTecoAttendanceSyncService)
        {
            _HRMChamCongLichSuService = HRMChamCongLichSuService;
            _MembershipRepository = MembershipRepository;
            _ZKTecoAttendanceSyncService = ZKTecoAttendanceSyncService;
        }


        [AllowAnonymous]
        [HttpGet]
        [Route("GetHRMMayChamCongToHRMChamCongLichSuViaZKTest")]
        public virtual Task<BaseResult<HRMChamCongLichSu>> GetHRMMayChamCongToHRMChamCongLichSuViaZKTest(
            [FromQuery] string ip,
            [FromQuery] int port = 4370,
            [FromQuery] DateTime? dateBegin = null,
            [FromQuery] DateTime? dateEnd = null)
        {
            var result = new BaseResult<HRMChamCongLichSu>
            {
                List = new List<HRMChamCongLichSu>()
            };

            if (string.IsNullOrWhiteSpace(ip))
            {
                result.StatusCode = 400;
                result.Message = "IP máy chấm công không được để trống.";
                return Task.FromResult(result);
            }

            if (port <= 0 || port > 4500)
            {
                result.StatusCode = 400;
                result.Message = "Port phải nằm trong khoảng từ 1 đến 4500.";
                return Task.FromResult(result);
            }

            var begin = (dateBegin ?? DateTime.Now).Date;
            var end = (dateEnd ?? begin).Date;
            if (begin > end)
            {
                result.StatusCode = 400;
                result.Message = "dateBegin không được lớn hơn dateEnd.";
                return Task.FromResult(result);
            }

            var logs = ZKTecoReader.ReadAttendanceLogsByDate(
                ip.Trim(), port, 1, begin, end, out var message);

            result.List = logs.Select(log => new HRMChamCongLichSu
            {
                MembershipCode = log.EnrollNumber,
                Date = log.Time,
                Name = ip.Trim()
            }).ToList();
            result.StatusCode = 200;
            result.Message = message;

            return Task.FromResult(result);
        }


        [AllowAnonymous]
        [HttpPost]
        [Route("GetHRMMayChamCongToHRMChamCongLichSuViaZK")]
        public virtual async Task<BaseResult<HRMChamCongLichSu>> GetHRMMayChamCongToHRMChamCongLichSuViaZK()
        {
            var result = new BaseResult<HRMChamCongLichSu> { List = new List<HRMChamCongLichSu>() };
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<HRMChamCongLichSu>>(Request.Form["BaseParameter"]);
                if (BaseParameter == null)
                {
                    result.StatusCode = 400;
                    result.Message = "BaseParameter không hợp lệ.";
                    return result;
                }

                var dateBegin = (BaseParameter.DateBegin ?? DateTime.Now).Date;
                var dateEnd = (BaseParameter.DateEnd ?? DateTime.Now).Date.AddDays(1).AddTicks(-1);
                if (dateBegin > dateEnd)
                {
                    result.StatusCode = 400;
                    result.Message = "DateBegin không được lớn hơn DateEnd.";
                    return result;
                }

                if (!BaseParameter.CompanyID.HasValue && string.IsNullOrWhiteSpace(BaseParameter.CompanyName))
                {
                    result.StatusCode = 400;
                    result.Message = "Vui lòng truyền CompanyID hoặc CompanyName để xác định công ty cần đồng bộ.";
                    return result;
                }

                result.Message = await _ZKTecoAttendanceSyncService.SyncAsync(
                    dateBegin,
                    dateEnd,
                    BaseParameter.CompanyID,
                    BaseParameter.CompanyName,
                    BaseParameter);
                result.StatusCode = 200;
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }

            return result;
        }

        ///// <summary>
        ///// Đồng bộ danh sách nhân viên DJM từ Excel vào bảng Membership.
        ///// File gồm: Mã nhân viên, Tên nhân viên, Mã chấm công.
        ///// </summary>
        //[AllowAnonymous]
        //[HttpPost("UploadMembershipDJM")]
        //[Consumes("multipart/form-data")]
        //[RequestSizeLimit(50 * 1024 * 1024)]
        //public virtual async Task<BaseResult<Membership>> UploadMembershipDJM(IFormFile file)
        //{
        //    const long djmCompanyId = 17;
        //    const string djmCompanyName = "DJM";
        //    var result = new BaseResult<Membership> { List = new List<Membership>() };

        //    try
        //    {
        //        if (file == null || file.Length == 0)
        //        {
        //            result.StatusCode = 400;
        //            result.Message = "Vui lòng upload file Excel.";
        //            return result;
        //        }

        //        var extension = Path.GetExtension(file.FileName);
        //        if (!string.Equals(extension, ".xlsx", StringComparison.OrdinalIgnoreCase))
        //        {
        //            result.StatusCode = 400;
        //            result.Message = "Chỉ hỗ trợ file Excel .xlsx.";
        //            return result;
        //        }

        //        var importedRows = new Dictionary<string, (string Name, int TimeKeepingCode)>(StringComparer.OrdinalIgnoreCase);
        //        var errors = new List<string>();

        //        await using var stream = file.OpenReadStream();
        //        using var package = new ExcelPackage(stream);
        //        var worksheet = package.Workbook.Worksheets.FirstOrDefault();
        //        if (worksheet?.Dimension == null)
        //        {
        //            result.StatusCode = 400;
        //            result.Message = "File Excel không có dữ liệu.";
        //            return result;
        //        }

        //        var startRow = 1;
        //        var firstCell = worksheet.Cells[1, 1].Text.Trim();
        //        if (IsMembershipHeader(firstCell))
        //            startRow = 2;

        //        for (var row = startRow; row <= worksheet.Dimension.End.Row; row++)
        //        {
        //            var userName = worksheet.Cells[row, 1].Text.Trim();
        //            var name = worksheet.Cells[row, 2].Text.Trim();
        //            var timeKeepingText = worksheet.Cells[row, 3].Text.Trim();

        //            if (string.IsNullOrWhiteSpace(userName)
        //                && string.IsNullOrWhiteSpace(name)
        //                && string.IsNullOrWhiteSpace(timeKeepingText))
        //                continue;

        //            if (string.IsNullOrWhiteSpace(userName))
        //            {
        //                errors.Add($"Dòng {row}: Mã nhân viên không được để trống.");
        //                continue;
        //            }

        //            if (string.IsNullOrWhiteSpace(name))
        //            {
        //                errors.Add($"Dòng {row}: Tên nhân viên không được để trống.");
        //                continue;
        //            }

        //            if (!int.TryParse(timeKeepingText, out var timeKeepingCode))
        //            {
        //                errors.Add($"Dòng {row}: Mã chấm công '{timeKeepingText}' không phải số nguyên.");
        //                continue;
        //            }

        //            if (!importedRows.TryAdd(userName, (name, timeKeepingCode)))
        //                errors.Add($"Dòng {row}: Mã nhân viên '{userName}' bị trùng trong file.");
        //        }

        //        if (errors.Count > 0)
        //        {
        //            result.StatusCode = 400;
        //            result.Message = string.Join(" | ", errors);
        //            return result;
        //        }

        //        if (importedRows.Count == 0)
        //        {
        //            result.StatusCode = 400;
        //            result.Message = "File Excel không có nhân viên hợp lệ.";
        //            return result;
        //        }

        //        var existingMembers = await _MembershipRepository
        //            .GetByCondition(member => member.CompanyID == djmCompanyId
        //                && !string.IsNullOrEmpty(member.UserName))
        //            .ToListAsync();
        //        var existingByUserName = existingMembers
        //            .GroupBy(member => member.UserName!.Trim(), StringComparer.OrdinalIgnoreCase)
        //            .ToDictionary(group => group.Key, group => group.First(), StringComparer.OrdinalIgnoreCase);

        //        var inserted = 0;
        //        var updated = 0;
        //        var deactivated = 0;

        //        foreach (var imported in importedRows)
        //        {
        //            if (existingByUserName.TryGetValue(imported.Key, out var member))
        //            {
        //                member.Name = imported.Value.Name;
        //                member.TimeKeepingCode = imported.Value.TimeKeepingCode;
        //                member.CompanyID = djmCompanyId;
        //                member.CompanyName = djmCompanyName;
        //                member.Active = true;
        //                await _MembershipRepository.UpdateAsync(member);
        //                updated++;
        //            }
        //            else
        //            {
        //                member = new Membership
        //                {
        //                    UserName = imported.Key,
        //                    Name = imported.Value.Name,
        //                    TimeKeepingCode = imported.Value.TimeKeepingCode,
        //                    CompanyID = djmCompanyId,
        //                    CompanyName = djmCompanyName,
        //                    Active = true
        //                };
        //                await _MembershipRepository.AddAsync(member);
        //                inserted++;
        //            }

        //            result.List.Add(member);
        //        }

        //        foreach (var member in existingMembers)
        //        {
        //            if (!importedRows.ContainsKey(member.UserName!.Trim()) && member.Active != false)
        //            {
        //                member.Active = false;
        //                await _MembershipRepository.UpdateAsync(member);
        //                deactivated++;
        //            }
        //        }

        //        result.StatusCode = 200;
        //        result.Count = inserted + updated;
        //        result.Message = $"Đồng bộ DJM thành công: thêm mới {inserted}, cập nhật {updated}, vô hiệu hóa {deactivated}.";
        //    }
        //    catch (Exception ex)
        //    {
        //        result.StatusCode = 500;
        //        result.Message = $"Lỗi upload dữ liệu Membership DJM: {ex.Message}";
        //    }

        //    return result;
        //}

        //private static bool IsMembershipHeader(string value)
        //{
        //    var normalized = value.Trim().ToLowerInvariant();
        //    return normalized.Contains("mã")
        //        || normalized.Contains("ma")
        //        || normalized.Contains("employee")
        //        || normalized.Contains("nhân viên")
        //        || normalized.Contains("nhan vien");
        //}


    }
}
