namespace Repository.Interface
{
    public interface IBOMConvertToMaterialRepository : IBaseRepository<BOMConvertToMaterial>
    {
        void Initialization(BOMConvertToMaterial model);
    }
    }

