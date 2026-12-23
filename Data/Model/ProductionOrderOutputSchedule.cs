namespace Data.Model
{
    public partial class ProductionOrderOutputSchedule : BaseModel
    {
        public long? ProductionOrderProductionPlanID { get; set; }

        // Trường tạm (không map DB) để truyền Kế hoạch/Thực tế/Còn thiếu
        // của NGÀY ĐANG CHỌN (tab1_Date) từ backend xuống FE, hiển thị trong từng
        // dòng Work Order của dropdown select2. Chỉ dùng làm DTO, EF bỏ qua [NotMapped].
        [NotMapped]
        public int? PlanDay { get; set; }
        [NotMapped]
        public int? ActualDay { get; set; }
        [NotMapped]
        public int? GapDay { get; set; }
        public DateTime? Begin { get; set; }
        public DateTime? End { get; set; }
        public long? MaterialID { get; set; }
        public string? MaterialCode { get; set; }
        public long? BOMID { get; set; }
        public string? BOMECN { get; set; }
        public string? BOMECNVersion { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? QuantityActual { get; set; }
        public decimal? QuantityGAP { get; set; }
        public bool? IsComplete { get; set; }
        public ProductionOrderOutputSchedule()
        {
            Begin = GlobalHelper.InitializationDateTime.AddDays(1);
            End = GlobalHelper.InitializationDateTime.AddDays(2);            
        }
    }
}

