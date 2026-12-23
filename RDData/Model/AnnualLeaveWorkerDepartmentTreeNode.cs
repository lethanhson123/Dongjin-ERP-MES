namespace RDData.Model;

public class AnnualLeaveWorkerDepartmentTreeNode
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string NameVn { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
    public string NameKr { get; set; } = string.Empty;
    public int UserCount { get; set; }
    public List<AnnualLeaveWorkerDepartmentPerson> People { get; set; } = new();
    public List<AnnualLeaveWorkerDepartmentTreeNode> Children { get; set; } = new();
}

public class AnnualLeaveWorkerDepartmentPerson
{
    public long Id { get; set; }
    public string EmployeeCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string DepartmentName { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public string Picture { get; set; } = string.Empty;
}
