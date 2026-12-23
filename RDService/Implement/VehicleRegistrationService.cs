namespace RDService.Implement
{
    public class VehicleRegistrationService : BaseService<VehicleRegistration, IVehicleRegistrationRepository>
    , IVehicleRegistrationService
    {
    private readonly IVehicleRegistrationRepository _VehicleRegistrationRepository;
    public VehicleRegistrationService(IVehicleRegistrationRepository VehicleRegistrationRepository) : base(VehicleRegistrationRepository)
    {
    _VehicleRegistrationRepository = VehicleRegistrationRepository;
    }
  
    }
    }

