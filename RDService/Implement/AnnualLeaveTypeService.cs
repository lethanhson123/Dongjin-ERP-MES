using Microsoft.Extensions.Logging;
using RDData.Model;
using RDService.Interface;
using RDService.Model;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace RDService.Implement;

public sealed class AnnualLeaveTypeService : IAnnualLeaveTypeService
{
    private const string LeaveTypeCode = "LEAVE_TYPE";
    private readonly RDContext.Context.Context _context;
    private readonly ILogger<AnnualLeaveTypeService> _logger;

    public AnnualLeaveTypeService(
        RDContext.Context.Context context,
        ILogger<AnnualLeaveTypeService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<BaseResult<AnnualLeaveTypeItem>> GetByLeaveTypeAsync(
        BaseParameter<AnnualLeaveTypeItem>? baseParameter = null,
        CancellationToken cancellationToken = default)
    {
        var result = new BaseResult<AnnualLeaveTypeItem>
        {
            List = new List<AnnualLeaveTypeItem>()
        };

        try
        {
            var leaveTypeGroup = await _context.LookupItem
                .AsNoTracking()
                .Where(item => item.ParentId == null && item.IsActive && item.Code == LeaveTypeCode)
                .Select(item => new { item.Id })
                .FirstOrDefaultAsync(cancellationToken);

            if (leaveTypeGroup == null)
            {
                result.StatusCode = 404;
                result.Message = $"Không tìm thấy nhóm LookupItem có Code '{LeaveTypeCode}'.";
                return result;
            }

            result.List = await _context.LookupItem
                .AsNoTracking()
                .Where(item => item.ParentId == leaveTypeGroup.Id && item.IsActive)
                .OrderBy(item => item.SortOrder)
                .ThenBy(item => item.Id)
                .Select(item => new AnnualLeaveTypeItem
                {
                    Id = item.Id,
                    ParentId = item.ParentId,
                    Code = item.Code,
                    NameVN = item.NameVN,
                    NameEN = item.NameEN,
                    NameKR = item.NameKR,
                    Description = item.Description,
                    SortOrder = item.SortOrder,
                    Properties = item.Properties,
                    Icon = item.Icon,
                    IsActive = item.IsActive,
                    IsDeduct = GetIsDeduct(item.Properties)
                })
                .ToListAsync(cancellationToken);

            result.Count = result.List.Count;
            result.StatusCode = 200;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Could not load annual leave types from LookupItem.");
            result.StatusCode = 500;
            result.Message = ex.Message;
        }

        return result;
    }

    public async Task<BaseResult<AnnualLeaveTypeItem>> GetAllAndEmptyToListAsync(
        CancellationToken cancellationToken = default)
    {
        var result = new BaseResult<AnnualLeaveTypeItem>
        {
            List = new List<AnnualLeaveTypeItem>()
        };

        try
        {
            var leaveTypeGroupId = await GetLeaveTypeGroupIdAsync(cancellationToken);
            if (leaveTypeGroupId == null)
            {
                result.StatusCode = 404;
                result.Message = $"Không tìm thấy nhóm LookupItem có Code '{LeaveTypeCode}'.";
                return result;
            }

            result.List = await _context.LookupItem
                .AsNoTracking()
                .Where(item => item.ParentId == leaveTypeGroupId.Value)
                .OrderByDescending(item => item.SortOrder)
                .ThenByDescending(item => item.Id)
                .Select(item => new AnnualLeaveTypeItem
                {
                    Id = item.Id,
                    ParentId = item.ParentId,
                    Code = item.Code,
                    NameVN = item.NameVN,
                    NameEN = item.NameEN,
                    NameKR = item.NameKR,
                    Description = item.Description,
                    SortOrder = item.SortOrder,
                    Properties = item.Properties,
                    Icon = item.Icon,
                    IsActive = item.IsActive,
                    IsDeduct = GetIsDeduct(item.Properties)
                })
                .ToListAsync(cancellationToken);

            result.List.Insert(0, new AnnualLeaveTypeItem
            {
                Id = 0,
                ParentId = leaveTypeGroupId.Value,
                Code = string.Empty,
                NameVN = string.Empty,
                NameEN = string.Empty,
                NameKR = string.Empty,
                SortOrder = 1,
                IsActive = true,
                IsDeduct = false
            });

            result.Count = result.List.Count;
            result.StatusCode = 200;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Could not load annual leave types for management.");
            result.StatusCode = 500;
            result.Message = ex.Message;
        }

        return result;
    }

    public async Task<BaseResult<AnnualLeaveTypeItem>> SaveAsync(
        BaseParameter<AnnualLeaveTypeItem> baseParameter,
        string employeeCode,
        CancellationToken cancellationToken = default)
    {
        var result = new BaseResult<AnnualLeaveTypeItem>();
        var annualLeaveType = baseParameter.BaseModel;

        if (annualLeaveType == null)
        {
            result.StatusCode = 400;
            result.Message = "Thiếu dữ liệu loại phép cần lưu.";
            return result;
        }

        if (string.IsNullOrWhiteSpace(employeeCode))
        {
            result.StatusCode = 401;
            result.Message = "Không tìm thấy mã nhân viên ERP của người dùng hiện tại.";
            return result;
        }

        employeeCode = employeeCode.Trim();

        annualLeaveType.Code = annualLeaveType.Code?.Trim() ?? string.Empty;
        annualLeaveType.NameVN = annualLeaveType.NameVN?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(annualLeaveType.Code))
        {
            result.StatusCode = 400;
            result.Message = "Mã loại phép không được để trống.";
            return result;
        }

        if (string.IsNullOrWhiteSpace(annualLeaveType.NameVN))
        {
            result.StatusCode = 400;
            result.Message = "Tên loại phép tiếng Việt không được để trống.";
            return result;
        }

        try
        {
            var leaveTypeGroupId = await GetLeaveTypeGroupIdAsync(cancellationToken);
            if (leaveTypeGroupId == null)
            {
                result.StatusCode = 404;
                result.Message = $"Không tìm thấy nhóm LookupItem có Code '{LeaveTypeCode}'.";
                return result;
            }

            var duplicateCodeExists = await _context.LookupItem
                .AnyAsync(item =>
                    item.ParentId == leaveTypeGroupId.Value &&
                    item.Code == annualLeaveType.Code &&
                    item.Id != annualLeaveType.Id,
                    cancellationToken);

            if (duplicateCodeExists)
            {
                result.StatusCode = 409;
                result.Message = "Mã loại phép đã tồn tại.";
                return result;
            }

            var properties = SetDeductProperty(annualLeaveType.Properties, annualLeaveType.IsDeduct);
            if (properties == null)
            {
                result.StatusCode = 400;
                result.Message = "Properties hiện có không phải JSON object hợp lệ; không thể giữ lại các thuộc tính khác.";
                return result;
            }

            var currentUserName = baseParameter.UserName;
            LookupItem lookupItem;

            if (annualLeaveType.Id == 0)
            {
                var maximumSortOrder = await _context.LookupItem
                    .Where(item => item.ParentId == leaveTypeGroupId.Value)
                    .Select(item => (int?)item.SortOrder)
                    .MaxAsync(cancellationToken) ?? 0;

                lookupItem = new LookupItem
                {
                    ParentId = leaveTypeGroupId.Value,
                    Code = annualLeaveType.Code,
                    NameVN = annualLeaveType.NameVN,
                    NameEN = annualLeaveType.NameEN?.Trim() ?? string.Empty,
                    NameKR = annualLeaveType.NameKR?.Trim() ?? string.Empty,
                    Description = annualLeaveType.Description,
                    SortOrder = maximumSortOrder + 10,
                    Properties = properties,
                    Icon = annualLeaveType.Icon,
                    IsActive = annualLeaveType.IsActive,
                    CreatedDate = DateTime.Now,
                    CreatedBy = currentUserName,
                    CreatedByEmployeeCode = employeeCode
                };

                _context.LookupItem.Add(lookupItem);
            }
            else
            {
                lookupItem = await _context.LookupItem
                    .FirstOrDefaultAsync(item =>
                        item.Id == annualLeaveType.Id &&
                        item.ParentId == leaveTypeGroupId.Value,
                        cancellationToken);

                if (lookupItem == null)
                {
                    result.StatusCode = 404;
                    result.Message = "Không tìm thấy loại phép cần cập nhật trong nhóm LEAVE_TYPE.";
                    return result;
                }

                lookupItem.Code = annualLeaveType.Code;
                lookupItem.NameVN = annualLeaveType.NameVN;
                lookupItem.NameEN = annualLeaveType.NameEN?.Trim() ?? string.Empty;
                lookupItem.NameKR = annualLeaveType.NameKR?.Trim() ?? string.Empty;
                lookupItem.Description = annualLeaveType.Description;
                lookupItem.Properties = properties;
                lookupItem.Icon = annualLeaveType.Icon;
                lookupItem.IsActive = annualLeaveType.IsActive;
                lookupItem.UpdatedDate = DateTime.Now;
                lookupItem.UpdatedBy = currentUserName;
                lookupItem.UpdatedByEmployeeCode = employeeCode;
            }

            await _context.SaveChangesAsync(cancellationToken);

            result.BaseModel = new AnnualLeaveTypeItem
            {
                Id = lookupItem.Id,
                ParentId = lookupItem.ParentId,
                Code = lookupItem.Code,
                NameVN = lookupItem.NameVN,
                NameEN = lookupItem.NameEN,
                NameKR = lookupItem.NameKR,
                Description = lookupItem.Description,
                SortOrder = lookupItem.SortOrder,
                Properties = lookupItem.Properties,
                Icon = lookupItem.Icon,
                IsActive = lookupItem.IsActive,
                IsDeduct = annualLeaveType.IsDeduct
            };
            result.StatusCode = 200;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Could not save annual leave type to LookupItem.");
            result.StatusCode = 500;
            result.Message = ex.Message;
        }

        return result;
    }

    private async Task<int?> GetLeaveTypeGroupIdAsync(CancellationToken cancellationToken)
    {
        return await _context.LookupItem
            .AsNoTracking()
            .Where(item => item.ParentId == null && item.Code == LeaveTypeCode)
            .Select(item => (int?)item.Id)
            .FirstOrDefaultAsync(cancellationToken);
    }

    private static bool GetIsDeduct(string? properties)
    {
        if (string.IsNullOrWhiteSpace(properties))
        {
            return false;
        }

        try
        {
            using var document = JsonDocument.Parse(properties);
            return document.RootElement.ValueKind == JsonValueKind.Object &&
                   document.RootElement.TryGetProperty("deduct", out var deductElement) &&
                   deductElement.ValueKind == JsonValueKind.True;
        }
        catch (System.Text.Json.JsonException)
        {
            return false;
        }
    }

    private static string? SetDeductProperty(string? properties, bool isDeduct)
    {
        JsonObject propertiesObject;

        if (string.IsNullOrWhiteSpace(properties))
        {
            propertiesObject = new JsonObject();
        }
        else
        {
            try
            {
                var parsedProperties = JsonNode.Parse(properties);
                if (parsedProperties is not JsonObject parsedObject)
                {
                    return null;
                }

                propertiesObject = parsedObject;
            }
            catch (System.Text.Json.JsonException)
            {
                return null;
            }
        }

        propertiesObject["deduct"] = isDeduct;
        return propertiesObject.ToJsonString();
    }
}
