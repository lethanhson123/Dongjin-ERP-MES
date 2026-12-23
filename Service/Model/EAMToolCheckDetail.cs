namespace Service.Model
{
    /// <summary>Chi tiết phiếu kiểm tra TTOOLCHECK; các cột đo giữ nguyên tên MES để mapping rõ ràng.</summary>
    public class EAMToolCheckDetail : EAMToolCheckHistory
    {
        public string? CCH_STANDARD { get; set; }
        public string? CCH_MEASURED { get; set; }
        public string? CCH_RESULT { get; set; }
        public string? CCH_REMARK { get; set; }
        public string? CCW_STANDARD { get; set; }
        public string? CCW_MEASURED { get; set; }
        public string? CCW_RESULT { get; set; }
        public string? CCW_REMARK { get; set; }
        public string? ICH_STANDARD { get; set; }
        public string? ICH_MEASURED { get; set; }
        public string? ICH_RESULT { get; set; }
        public string? ICH_REMARK { get; set; }
        public string? ICW_STANDARD { get; set; }
        public string? ICW_MEASURED { get; set; }
        public string? ICW_RESULT { get; set; }
        public string? ICW_REMARK { get; set; }
        public string? PULL_STANDARD { get; set; }
        public string? PULL_MEASURED { get; set; }
        public string? PULL_RESULT { get; set; }
        public string? PULL_REMARK { get; set; }
        public string? COMPRESSION_STANDARD { get; set; }
        public string? COMPRESSION_MEASURED { get; set; }
        public string? COMPRESSION_RESULT { get; set; }
        public string? COMPRESSION_REMARK { get; set; }
        public string? RESISTANCE_STANDARD { get; set; }
        public string? RESISTANCE_MEASURED { get; set; }
        public string? RESISTANCE_RESULT { get; set; }
        public string? RESISTANCE_REMARK { get; set; }
        public string? CORE_BEFORE_RESULT { get; set; }
        public string? CORE_AFTER_RESULT { get; set; }
        public string? CORE_REMARK { get; set; }
        public string? THREE_SHELL_BEFORE_RESULT { get; set; }
        public string? THREE_SHELL_AFTER_RESULT { get; set; }
        public string? THREE_SHELL_REMARK { get; set; }
        public string? TERM_CORE_BEFORE_RESULT { get; set; }
        public string? TERM_CORE_AFTER_RESULT { get; set; }
        public string? TERM_CORE_REMARK { get; set; }
        public string? TERM_OPEN_BEFORE_RESULT { get; set; }
        public string? TERM_OPEN_AFTER_RESULT { get; set; }
        public string? TERM_OPEN_REMARK { get; set; }
        public string? TWO_POINT_BEFORE_RESULT { get; set; }
        public string? TWO_POINT_AFTER_RESULT { get; set; }
        public string? TWO_POINT_REMARK { get; set; }
        public string? WC { get; set; }
        public string? WA { get; set; }
        public string? IN_C { get; set; }
        public string? IN_A { get; set; }
        public string? OTHER_PART { get; set; }
        public string? FINAL_REMARK { get; set; }
        public string? PREPARED_DATE_TEXT { get; set; }
    }
}
