namespace Data.Model
{
    public partial class ChatMembership
    {
        [Key]
        [Required]
        public long ID { get; set; }
        public bool? IsOffice { get; set; }
        public bool? Active { get; set; }
        public string? UserName { get; set; }
        public string? Search { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public string? FileName { get; set; }
        public long? CompanyID { get; set; }
        public string? CompanyName { get; set; }       
        public long? CategoryHRMPhongBanID { get; set; }
        public string? CategoryHRMPhongBanName { get; set; }
        public ChatMembership()
        {

        }
    }
}

