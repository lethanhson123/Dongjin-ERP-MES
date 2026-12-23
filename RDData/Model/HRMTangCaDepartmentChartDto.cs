namespace RDData.Model;

public class HRMTangCaDepartmentChartDto
{
    public int? DepartmentId { get; set; }

    public string DepartmentName { get; set; } = string.Empty;

    public decimal TotalHours { get; set; }
}
