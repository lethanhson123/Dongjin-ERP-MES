namespace RDService.Implement
{
    public class PartNoListService : BaseService<PartNoList, IPartNoListRepository>
    , IPartNoListService
    {
    private readonly IPartNoListRepository _PartNoListRepository;
    public PartNoListService(IPartNoListRepository PartNoListRepository) : base(PartNoListRepository)
    {
    _PartNoListRepository = PartNoListRepository;
    }
  
    }
    }

