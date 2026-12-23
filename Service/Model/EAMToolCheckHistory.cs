namespace Service.Model
{
    /// <summary>Thông tin lịch sử kiểm tra khuôn lấy từ MES TTOOLCHECK.</summary>
    public class EAMToolCheckHistory
    {
        public long TTOOLCHECK_IDX { get; set; }
        public int TOOL_HIS_IDX { get; set; }
        public int TOOL_IDX { get; set; }
        public string? APPLICATOR { get; set; }
        public string? SEQ { get; set; }
        public string? TERMINAL_NO { get; set; }
        public string? CAR_TYPE { get; set; }
        public string? WIRE_TYPE { get; set; }
        public string? TERM_SUPPLIER { get; set; }
        public string? WIRE_SUPPLIER { get; set; }
        public decimal? STANDARD_COUNT { get; set; }
        public decimal? CURRENT_COUNT { get; set; }
        public string? FINAL_RESULT { get; set; }
        public string? STATUS { get; set; }
        public string? PREPARED_BY { get; set; }
        public DateTime? UPDATE_DTM { get; set; }
        public DateTime? WORK_DTM { get; set; }
    }
}
