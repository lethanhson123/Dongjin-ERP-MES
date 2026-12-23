namespace Data.Model
{
    public partial class EAMAssetImage : BaseModel
    {
        public long? AssetID { get; set; }
        public string? AssetName { get; set; }
        public long? TransactionID { get; set; }
        public EAMAssetImage()
        {
            Active = true;
        }
    }
}