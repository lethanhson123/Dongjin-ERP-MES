namespace RDRepository.Implement
{
    public class VehicleRegistrationRepository : BaseRepository<VehicleRegistration>
    , IVehicleRegistrationRepository
    {
    private readonly RDContext.Context.Context _context;
    public VehicleRegistrationRepository(RDContext.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

