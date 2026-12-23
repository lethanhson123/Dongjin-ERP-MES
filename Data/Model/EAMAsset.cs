namespace Data.Model
{
    public partial class EAMAsset : BaseModel
    {
        public string? AssetCode { get; set; }
        public string? InvoiceNumber { get; set; }
        /// <summary>
        /// Số tờ khai (customs declaration number). Distinct from InvoiceNumber.
        /// </summary>
        public string? DeclarationNumber { get; set; }
        /// <summary>
        /// English asset name (vi Name is the primary display name).
        /// </summary>
        public string? NameEn { get; set; }
        public string? Category { get; set; }
        /// <summary>
        /// FK to EAMLookupCategory.ID where IsGroup = 1.
        /// Independent from Category — asset directly knows its group.
        /// </summary>
        public long? GroupID { get; set; }
        public string? Model { get; set; }
        public string? SerialNumber { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public string? Supplier { get; set; }
        public decimal? PurchasePrice { get; set; }
        /// <summary>
        /// Giá USD gốc của tờ khai (independent of PurchasePrice which is VND).
        /// </summary>
        public decimal? PriceUSD { get; set; }
        public int? DepreciationMonths { get; set; }
        public string? Status { get; set; }
        public string? CurrentUserID { get; set; }
        public string? CurrentUserName { get; set; }
        public long? CurrentLocationID { get; set; }
        public string? CurrentLocationName { get; set; }
        public DateTime? NextMaintenanceDate { get; set; }
        public string? Condition { get; set; }
        public DateTime? WarrantyUntil { get; set; }
        public string? FactoryDivision { get; set; }
        public string? AssetType { get; set; }
        public string? DjgCode { get; set; }
        public string? CustomerAssetCode { get; set; }
        public string? CustomerName { get; set; }
        public int? UpHDay { get; set; }
        public int? UpHMonth { get; set; }
        public int? TotalCycles { get; set; }
        public int? MaxCycles { get; set; }
        public decimal? PmPercentage { get; set; }
        public EAMAsset()
        {
            Active = true;
        }
    }
}
