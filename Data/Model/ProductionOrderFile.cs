namespace Data.Model
{
    public partial class ProductionOrderFile : BaseModel
    {
        public bool IsSyncC01 { get; set; }
        public bool IsSyncC06 { get; set; }

        public ProductionOrderFile()
        {
        }
    }
}

