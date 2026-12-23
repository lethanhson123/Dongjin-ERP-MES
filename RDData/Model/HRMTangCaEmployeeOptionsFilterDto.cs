namespace RDData.Model;

public class HRMTangCaEmployeeOptionsFilterDto : HRMTangCaEmployeeFilterDto
{
    public string? EmployeeSearchString { get; set; }

    public HRMTangCaEmployeeOptionsFilterDto()
    {
        PageSize = 20;
    }
}
