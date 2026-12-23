using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using RDData.Model;
using RDRepository.Interface;
using RDService.Interface;
using RDService.Model;

namespace RDService.Implement;

public sealed class LookupItemService : ILookupItemService
{
    private const string LeaveTypeCode = "LEAVE_TYPE";
    private readonly ILookupItemRepository _lookupItemRepository;
    private readonly IMembershipRepository _membershipRepository;
    private readonly ILogger<LookupItemService> _logger;

    public LookupItemService(
        ILookupItemRepository lookupItemRepository,
        IMembershipRepository membershipRepository,
        ILogger<LookupItemService> logger)
    {
        _lookupItemRepository = lookupItemRepository;
        _membershipRepository = membershipRepository;
        _logger = logger;
    }

    public async Task<BaseResult<AnnualLeaveTypeItem>> GetActiveLeaveTypesAsync(
        string language,
        CancellationToken cancellationToken = default)
    {
        var result = new BaseResult<AnnualLeaveTypeItem>
        {
            List = new List<AnnualLeaveTypeItem>()
        };

        try
        {
            var groupId = await _lookupItemRepository.GetLeaveTypeGroupIdAsync(cancellationToken);
            if (!groupId.HasValue)
            {
                result.StatusCode = 404;
                result.Message = $"Không tìm thấy nhóm LookupItem có Code '{LeaveTypeCode}'.";
                return result;
            }

            var lookupItems = await _lookupItemRepository.GetActiveLeaveTypesAsync(groupId.Value, cancellationToken);
            result.List = lookupItems.Select(MapToAnnualLeaveTypeItem).ToList();
            result.List.ForEach(item => item.DisplayName = GetLocalizedLeaveTypeName(item, language));
            result.Count = result.List.Count;
            result.StatusCode = 200;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Không thể tải danh sách loại nghỉ đang hoạt động từ LookupItem.");
            result.StatusCode = 500;
            result.Message = exception.Message;
        }

        return result;
    }

    private static string GetLocalizedLeaveTypeName(AnnualLeaveTypeItem item, string? language)
    {
        return language?.ToLowerInvariant() switch
        {
            "vi" or "vn" => item.NameVN,
            "kr" or "ko" => item.NameKR,
            _ => item.NameEN
        };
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
            var leaveTypeGroupId = await _lookupItemRepository.GetLeaveTypeGroupIdAsync(cancellationToken);
            if (!leaveTypeGroupId.HasValue)
            {
                result.StatusCode = 404;
                result.Message = $"Không tìm thấy nhóm LookupItem có Code '{LeaveTypeCode}'.";
                return result;
            }

            var lookupItems = await _lookupItemRepository.GetByParentIdForManagementAsync(
                leaveTypeGroupId.Value,
                cancellationToken);
            result.List = lookupItems.Select(MapToAnnualLeaveTypeItem).ToList();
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
        catch (Exception exception)
        {
            _logger.LogError(exception, "Không thể tải danh sách loại phép từ LookupItem.");
            result.StatusCode = 500;
            result.Message = exception.Message;
        }

        return result;
    }

    public async Task<BaseResult<AnnualLeaveTypeItem>> SaveAnnualLeaveTypeAsync(
        BaseParameter<AnnualLeaveTypeItem> baseParameter,
        long updatedByMembershipId,
        CancellationToken cancellationToken = default)
    {
        var result = new BaseResult<AnnualLeaveTypeItem>();
        var annualLeaveType = baseParameter?.BaseModel;
        if (annualLeaveType == null)
        {
            result.StatusCode = 400;
            result.Message = "Thiếu dữ liệu loại phép cần lưu.";
            return result;
        }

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
            var membership = updatedByMembershipId > 0
                ? await _membershipRepository.GetByCondition(employee =>
                        employee.ID == updatedByMembershipId && employee.Active == true)
                    .FirstOrDefaultAsync()
                : null;
            if (string.IsNullOrWhiteSpace(membership?.UserName))
            {
                result.StatusCode = 401;
                result.Message = "Không tìm thấy mã nhân viên ERP của người dùng hiện tại.";
                return result;
            }

            var leaveTypeGroupId = await _lookupItemRepository.GetLeaveTypeGroupIdAsync(cancellationToken);
            if (!leaveTypeGroupId.HasValue)
            {
                result.StatusCode = 404;
                result.Message = $"Không tìm thấy nhóm LookupItem có Code '{LeaveTypeCode}'.";
                return result;
            }

            if (await _lookupItemRepository.CodeExistsAsync(
                    leaveTypeGroupId.Value,
                    annualLeaveType.Code,
                    annualLeaveType.Id,
                    cancellationToken))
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
            var now = DateTime.Now;
            LookupItem lookupItem;
            if (annualLeaveType.Id == 0)
            {
                var maximumSortOrder = await _lookupItemRepository.GetMaximumSortOrderAsync(
                    leaveTypeGroupId.Value,
                    cancellationToken);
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
                    CreatedDate = now,
                    CreatedBy = currentUserName,
                    CreatedByEmployeeCode = membership.UserName
                };
                await _lookupItemRepository.AddAsync(lookupItem, cancellationToken);
            }
            else
            {
                lookupItem = await _lookupItemRepository.GetByIdAndParentIdAsync(
                    annualLeaveType.Id,
                    leaveTypeGroupId.Value,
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
                lookupItem.UpdatedDate = now;
                lookupItem.UpdatedBy = currentUserName;
                lookupItem.UpdatedByEmployeeCode = membership.UserName;
                await _lookupItemRepository.SaveChangesAsync(cancellationToken);
            }

            result.BaseModel = MapToAnnualLeaveTypeItem(lookupItem);
            result.StatusCode = 200;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Không thể lưu loại phép vào LookupItem.");
            result.StatusCode = 500;
            result.Message = exception.Message;
        }

        return result;
    }

    private static AnnualLeaveTypeItem MapToAnnualLeaveTypeItem(LookupItem lookupItem)
    {
        return new AnnualLeaveTypeItem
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
            IsDeduct = GetIsDeduct(lookupItem.Properties)
        };
    }

    private static bool GetIsDeduct(string? properties)
    {
        if (string.IsNullOrWhiteSpace(properties))
        {
            return false;
        }

        try
        {
            var propertiesObject = JObject.Parse(properties);
            var deductValue = propertiesObject["deduct"];
            return deductValue?.Type == JTokenType.Boolean && (bool)deductValue;
        }
        catch (Newtonsoft.Json.JsonException)
        {
            return false;
        }
    }

    private static string? SetDeductProperty(string? properties, bool isDeduct)
    {
        JObject propertiesObject;
        if (string.IsNullOrWhiteSpace(properties))
        {
            propertiesObject = new JObject();
        }
        else
        {
            try
            {
                propertiesObject = JObject.Parse(properties);
            }
            catch (Newtonsoft.Json.JsonException)
            {
                return null;
            }
        }

        propertiesObject["deduct"] = isDeduct;
        return propertiesObject.ToString(Newtonsoft.Json.Formatting.None);
    }
}
