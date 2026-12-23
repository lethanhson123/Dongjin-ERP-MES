namespace Data.Model
{
    /// <summary>
    /// Request payload for SaveBulkAssets endpoint — list of asset rows from the Bulk Add form.
    /// </summary>
    public class BulkAssetRequest
    {
        public List<BulkAssetItem> Items { get; set; } = new();
    }

    public class BulkAssetItem
    {
        /// <summary>Category ID or Name (resolved server-side)</summary>
        public string? Category { get; set; }
        /// <summary>Accounting code / asset code</summary>
        public string? Code { get; set; }
        public string? SerialNumber { get; set; }
        public string? Model { get; set; }
        /// <summary>Employee code (resolved to CurrentUserName)</summary>
        public string? Employee { get; set; }
        /// <summary>Location name (resolved to CurrentLocationID)</summary>
        public string? Location { get; set; }
        public string? SubLocation { get; set; }
        /// <summary>Status: in_stock, in_use, maintenance, in_repair</summary>
        public string? Status { get; set; }
        /// <summary>Purchase date as ISO string (yyyy-MM-dd)</summary>
        public string? PurchaseDate { get; set; }
        public decimal? Price { get; set; }
        /// <summary>Supplier name (resolved server-side)</summary>
        public string? Supplier { get; set; }
        public string? Note { get; set; }
    }
}