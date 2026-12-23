namespace Data.Model
{
    public partial class EAMLookupItem : BaseModel
    {
        public string? Category { get; set; }
        public string? NameKr { get; set; }
        public string? NameEn { get; set; }
        public EAMLookupItem()
        {
            Active = true;
        }
    }
}
