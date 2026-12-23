namespace RDService.Implement
{
    public class CarMarkerService : BaseService<CarMarker, ICarMarkerRepository>
    , ICarMarkerService
    {
    private readonly ICarMarkerRepository _CarMarkerRepository;
    public CarMarkerService(ICarMarkerRepository CarMarkerRepository) : base(CarMarkerRepository)
    {
    _CarMarkerRepository = CarMarkerRepository;
    }
  
    }
    }

