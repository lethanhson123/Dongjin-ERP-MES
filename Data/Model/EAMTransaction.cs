namespace Data.Model
{
    public partial class EAMTransaction : BaseModel
    {
        public string? Type { get; set; }
        public DateTime? Date { get; set; }
        public long? AssetID { get; set; }
        public string? AssetName { get; set; }
        [NotMapped]
        public string? AssetCode { get; set; }
        public string? GiverUserID { get; set; }
        public string? GiverUserName { get; set; }
        public string? ReceiverUserID { get; set; }
        public string? ReceiverUserName { get; set; }
        public string? Department { get; set; }
        public long? LocationID { get; set; }
        public string? LocationName { get; set; }
        public string? GeneratedDocumentLink { get; set; }
        public long? SparePartID { get; set; }
        public string? SparePartName { get; set; }
        public int? Quantity { get; set; }
        public long? FromLocationID { get; set; }
        public string? FromLocationName { get; set; }
        public long? ToLocationID { get; set; }
        public string? ToLocationName { get; set; }
        public EAMTransaction()
        {
            Active = true;
        }
    }
}
