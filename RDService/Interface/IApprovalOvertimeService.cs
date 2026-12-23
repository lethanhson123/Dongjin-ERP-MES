using RDData.Model;

namespace RDService.Interface;

public interface IApprovalOvertimeService
{
    Task<HRMTangCaOrderPagedDto> GetApprovedOrdersPagedAsync(HRMTangCaFilterDto filter);

    Task<HRMTangCaExcelExportDto?> ExportApprovedOrdersAsync(
        HRMTangCaFilterDto filter,
        string? companyCode);
}
