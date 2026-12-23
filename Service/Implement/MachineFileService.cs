namespace Service.Implement
{
    public class MachineFileService : BaseService<MachineFile, IMachineFileRepository>
    , IMachineFileService
    {
    private readonly IMachineFileRepository _MachineFileRepository;
    public MachineFileService(IMachineFileRepository MachineFileRepository) : base(MachineFileRepository)
    {
    _MachineFileRepository = MachineFileRepository;
    }
  
    }
    }

