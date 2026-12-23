namespace RDData.Model;

public class HRMTangCaRequestDepartmentChartDto
{
    public long? RequestDepartmentId { get; set; }

    public string RequestDepartmentName { get; set; } = string.Empty;

    public decimal TotalHours { get; set; }
}
