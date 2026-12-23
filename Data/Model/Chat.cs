namespace Data.Model
{
    public partial class Chat : BaseModel
    {
        public string? FileExtension { get; set; }
        public string? FTP { get; set; }
        public string? URL { get; set; }
        public bool? IsSpecial { get; set; }
        public Chat()
        {
            IsSpecial = false;
        }
    }
}

