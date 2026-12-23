namespace RDData.Model;

/// <summary>
/// Các chỉ số và dữ liệu biểu đồ của báo cáo tăng ca.
/// </summary>
public class HRMTangCaReportDto
{
    public decimal TotalHours { get; set; }

    public int EmployeeCount { get; set; }

    public decimal AverageHoursPerEmployee { get; set; }

    public string TopDepartment { get; set; } = string.Empty;

    public decimal TopDepartmentHours { get; set; }

    public List<HRMTangCaDepartmentChartDto> DepartmentHours { get; set; } = new();

    public List<HRMTangCaRequestDepartmentChartDto> RequestDepartmentHours { get; set; } = new();

    public List<HRMTangCaDivisionChartDto> DivisionHours { get; set; } = new();

    public List<HRMTangCaTrendChartDto> DailyTrends { get; set; } = new();
}
