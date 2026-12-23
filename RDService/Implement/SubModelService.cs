namespace RDService.Implement
{
    public class SubModelService : BaseService<SubModel, ISubModelRepository>
    , ISubModelService
    {
    private readonly ISubModelRepository _SubModelRepository;
    public SubModelService(ISubModelRepository SubModelRepository) : base(SubModelRepository)
    {
    _SubModelRepository = SubModelRepository;
    }
  
    }
    }

