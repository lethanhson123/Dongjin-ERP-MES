namespace RDService.Implement
{
    public class ApprovalPartNoL1Service : BaseService<ApprovalPartNoL1, IApprovalPartNoL1Repository>
    , IApprovalPartNoL1Service
    {
    private readonly IApprovalPartNoL1Repository _ApprovalPartNoL1Repository;
    public ApprovalPartNoL1Service(IApprovalPartNoL1Repository ApprovalPartNoL1Repository) : base(ApprovalPartNoL1Repository)
    {
    _ApprovalPartNoL1Repository = ApprovalPartNoL1Repository;
    }
  
    }
    }

