namespace Service.Implement
{
    public class MembershipFileService : BaseService<MembershipFile, IMembershipFileRepository>
    , IMembershipFileService
    {
    private readonly IMembershipFileRepository _MembershipFileRepository;
    public MembershipFileService(IMembershipFileRepository MembershipFileRepository) : base(MembershipFileRepository)
    {
    _MembershipFileRepository = MembershipFileRepository;
    }
  
    }
    }

