namespace RDService.Implement
{
    public class DrawingECNService : BaseService<DrawingECN, IDrawingECNRepository>
    , IDrawingECNService
    {
    private readonly IDrawingECNRepository _DrawingECNRepository;
    public DrawingECNService(IDrawingECNRepository DrawingECNRepository) : base(DrawingECNRepository)
    {
    _DrawingECNRepository = DrawingECNRepository;
    }
  
    }
    }

