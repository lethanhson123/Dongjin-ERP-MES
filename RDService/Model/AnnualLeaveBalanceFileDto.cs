namespace RDService.Model
{
    public class AnnualLeaveBalanceFileDto
    {
        public byte[] Content { get; set; } = Array.Empty<byte>();
        public string FileName { get; set; } = string.Empty;
    }
}
