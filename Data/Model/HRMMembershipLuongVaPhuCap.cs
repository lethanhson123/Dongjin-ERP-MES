namespace Data.Model
{
    [Table("HRMMembershipLuongVaPhuCap")]
    public partial class HRMMembershipLuongVaPhuCap : BaseModel
    {
        public string? MembershipCode { get; set; }
        public string? MembershipName { get; set; }
        public DateTime? Date { get; set; }
        public long? CategoryHRMLuongvaPhucapID { get; set; }
        public string? CategoryHRMLuongvaPhucapName { get; set; }
        public decimal? CategoryHRMLuongvaPhucapPrice { get; set; }
        public decimal? CategoryHRMLuongvaPhucapQuantity { get; set; }

        public HRMMembershipLuongVaPhuCap()
        {
        }
    }
}
