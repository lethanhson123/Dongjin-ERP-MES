using RDData.Model;

namespace RDRepository.Interface;

public interface IApprovalOvertimeRepository
{
    Task<(List<HRMTangCaOrderDto> Items, int TotalCount)> GetApprovedOrdersPagedAsync(
        HRMTangCaFilterDto filter);

    Task<List<HRMTangCaOrderDto>> GetApprovedOrdersForExportAsync(HRMTangCaFilterDto filter);
}
