namespace Service.Model
{
    public sealed class MESMaintenanceHistoryDto
    {
        public long ID { get; set; }
        public long ToolShopID { get; set; }
        public string? ToolShopSubCode { get; set; }
        public string? MaintenanceType { get; set; }
        public string? CurrentStatus { get; set; }
        public string? Reason { get; set; }
        public string? Solution { get; set; }
        public string? SparePartsUsed { get; set; }
        public string? MaintenedBy { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal? DurationMinutes { get; set; }
        public decimal? Cost { get; set; }
        public string? Notes { get; set; }
        public DateTime? CreateDate { get; set; }
        public string? CreateUser { get; set; }
        public DateTime? UpdateDate { get; set; }
        public string? UpdateUser { get; set; }
        public bool IsActive { get; set; }
    }

    public sealed class MESMaintenanceHistoryResult
    {
        public int StatusCode { get; set; } = 200;
        public string? Message { get; set; }
        public long AssetID { get; set; }
        public string? AssetCode { get; set; }
        public bool Matched { get; set; }
        public long? ToolShopID { get; set; }
        public string? ToolShopCode { get; set; }
        public string? ToolShopSubCode { get; set; }
        public int Count { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public List<MESMaintenanceHistoryDto> List { get; set; } = new();
    }

    /// <summary>
    /// Kết quả đếm nhanh lịch sử bảo trì MES theo tài sản (dùng cho chỉ báo ở danh sách).
    /// </summary>
    public sealed class MESMaintenanceHistoryCountResult
    {
        public int StatusCode { get; set; } = 200;
        public string? Message { get; set; }
        /// <summary>AssetID → số bản ghi lịch sử bảo trì MES (0 nếu không khớp máy trong MES).</summary>
        public Dictionary<long, int> Counts { get; set; } = new();
    }
}
