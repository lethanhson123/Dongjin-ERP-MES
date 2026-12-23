namespace RDService.Model
{
    /// <summary>
    /// Chứa nội dung Excel và thông tin cần thiết để tải file nghỉ phép.
    /// </summary>
    public class AnnualLeaveRequestExcelExportDto
    {
        public byte[] Content { get; set; } = Array.Empty<byte>();

        public string FileName { get; set; } = string.Empty;

        public string ContentType { get; set; } =
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
    }
}
