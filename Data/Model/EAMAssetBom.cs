namespace Data.Model
{
    public partial class EAMAssetBom : BaseModel
    {
        public long? AssetID { get; set; }
        public string? AssetName { get; set; }
        public long? SparePartID { get; set; }
        public string? SparePartName { get; set; }
        public int? Quantity { get; set; }
        public bool? IsPrimary { get; set; }
        public EAMAssetBom()
        {
            Active = true;
        }
    }
}
