namespace Service.Model
{
    public sealed class WarehouseStockByTime
    {
        public int No { get; set; }
        public string? PeriodKey { get; set; }
        public string? PeriodName { get; set; }
        public string? DateRange { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal BeginningStockValue { get; set; }
        public decimal InputValue { get; set; }
        public decimal OutputValue { get; set; }
        public decimal GapValue { get; set; }
        public decimal EndingStockValue { get; set; }
        public int TotalInputBarcodes { get; set; }
        public int TotalOutputBarcodes { get; set; }
        public decimal TotalInputQuantity { get; set; }
        public decimal TotalOutputQuantity { get; set; }

        // Số lượng tồn kho (cộng dồn mọi đơn vị tính, không quy đổi) — dùng cho màn hình WarehouseStockByQuantity
        public decimal BeginningStockQuantity { get; set; }
        public decimal GapQuantity { get; set; }
        public decimal EndingStockQuantity { get; set; }
    }
}
