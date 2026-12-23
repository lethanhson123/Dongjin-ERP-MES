
namespace Data.Model
{
    public partial class EAMLicenseDetail : BaseModel
    {
        public long? AssetID { get; set; }
        public long? ApplicationID { get; set; }
        public long? LicenseID { get; set; }
        public string? LicenseKey { get; set; }
        public long? LicenseType { get; set; }
        public long? VenderID { get; set; }
        public string? Version { get; set; }
        public DateTime PurchaseDate { get; set; }
        public DateTime ActiveDate { get; set; }
        public DateTime ExpireDate { get; set; }
        public bool? AutoActive { get; set; }
        public decimal? PurchasePrice { get; set; }
        public long? Status { get; set; }
        // ── Display names (NotMapped, populate từ EAMLookupItem) ──
        [NotMapped] public string? ApplicationName { get; set; }
        [NotMapped] public string? LicenseName { get; set; }
        [NotMapped] public string? LicenseTypeName { get; set; }
        [NotMapped] public string? VenderName { get; set; }
        [NotMapped] public string? StatusName { get; set; }
        public EAMLicenseDetail() {
            Active = true;
        }
    }
}
