using RDService.Model;

namespace RDService.Interface;

public interface IAnnualLeaveActualWorkdaysService
{
    Task<BaseResult<AnnualLeaveActualWorkdaysEmployeeDto>> GetEmployeesAsync(
        AnnualLeaveActualWorkdaysEmployeeFilter filter,
        CancellationToken cancellationToken = default);

    Task<BaseResult<AnnualLeaveActualWorkdayDto>> GetCalendarAsync(
        AnnualLeaveActualWorkdaysCalendarFilter filter,
        CancellationToken cancellationToken = default);
}
