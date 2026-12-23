namespace RDRepository.Implement
{
    public class CarMarkerRepository : BaseRepository<CarMarker>
    , ICarMarkerRepository
    {
    private readonly RDContext.Context.Context _context;
    public CarMarkerRepository(RDContext.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

