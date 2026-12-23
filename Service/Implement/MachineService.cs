namespace Service.Implement
{
    public class MachineService : BaseService<Machine, IMachineRepository>
    , IMachineService
    {
    private readonly IMachineRepository _MachineRepository;
    public MachineService(IMachineRepository MachineRepository) : base(MachineRepository)
    {
    _MachineRepository = MachineRepository;
    }
  
    }
    }

