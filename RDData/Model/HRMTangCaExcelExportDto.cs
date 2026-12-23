namespace RDData.Model;

/// <summary>
/// Nội dung và thông tin file Excel xuất từ chức năng tăng ca.
/// </summary>
public class HRMTangCaExcelExportDto
{
    public byte[] Content { get; set; } = Array.Empty<byte>();

    public string FileName { get; set; } = string.Empty;

    public string ContentType { get; set; } =
        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
}
