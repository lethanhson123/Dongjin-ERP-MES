using RDService.Model;

namespace RDService.Interface;

public interface ILookupItemService
{
    Task<BaseResult<AnnualLeaveTypeItem>> GetActiveLeaveTypesAsync(
        string language,
        CancellationToken cancellationToken = default);

    Task<BaseResult<AnnualLeaveTypeItem>> GetAllAndEmptyToListAsync(
        CancellationToken cancellationToken = default);

    Task<BaseResult<AnnualLeaveTypeItem>> SaveAnnualLeaveTypeAsync(
        BaseParameter<AnnualLeaveTypeItem> baseParameter,
        long updatedByMembershipId,
        CancellationToken cancellationToken = default);
}
