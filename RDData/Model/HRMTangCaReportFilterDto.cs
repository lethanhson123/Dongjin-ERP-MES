namespace RDData.Model;

/// <summary>
/// Điều kiện lọc báo cáo tăng ca.
/// </summary>
public class HRMTangCaReportFilterDto
{
    public long? CompanyId { get; set; }

    public DateTime? FromDate { get; set; }

    public DateTime? ToDate { get; set; }

    public string? Language { get; set; } = "en";
}
