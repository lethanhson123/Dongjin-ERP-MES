namespace RDData.Model;

public class ApprovalViewer
{
    public int Id { get; set; }

    public int ApprovalRequestId { get; set; }

    public int ViewerId { get; set; }

    public int? ViewerDepartmentID { get; set; }

    public string Permission { get; set; } = "View";

    public bool IsNotified { get; set; }

    public DateTime AddedDate { get; set; }
}
