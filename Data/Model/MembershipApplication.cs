namespace Data.Model
{
    public partial class MembershipApplication : BaseModel
    {
        public long? ApplicationID { get; set; }
        public string? ApplicationName { get; set; }

        public MembershipApplication()
        {
        }
    }
}

