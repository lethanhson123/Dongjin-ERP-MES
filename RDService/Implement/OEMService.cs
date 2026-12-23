namespace RDService.Implement
{
    public class OEMService : BaseService<OEM, IOEMRepository>
    , IOEMService
    {
    private readonly IOEMRepository _OEMRepository;
    public OEMService(IOEMRepository OEMRepository) : base(OEMRepository)
    {
    _OEMRepository = OEMRepository;
    }
  
    }
    }

