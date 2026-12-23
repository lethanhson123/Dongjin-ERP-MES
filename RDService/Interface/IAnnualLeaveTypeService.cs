using RDService.Model;

namespace RDService.Interface;

public interface IAnnualLeaveTypeService
{
    Task<BaseResult<AnnualLeaveTypeItem>> GetByLeaveTypeAsync(
        BaseParameter<AnnualLeaveTypeItem>? baseParameter = null,
        CancellationToken cancellationToken = default);

    Task<BaseResult<AnnualLeaveTypeItem>> GetAllAndEmptyToListAsync(
        CancellationToken cancellationToken = default);

    Task<BaseResult<AnnualLeaveTypeItem>> SaveAsync(
        BaseParameter<AnnualLeaveTypeItem> baseParameter,
        string employeeCode,
        CancellationToken cancellationToken = default);
}
