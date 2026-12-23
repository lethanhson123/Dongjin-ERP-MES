namespace Data.Model
{
    public partial class CategoryDepartment : BaseModel
    {
        public int? MESID { get; set; }
        public bool? IsSync { get; set; }
        public bool? IsFinishGoods { get; set; }
        public bool? IsFA { get; set; }
        public bool? IsNew { get; set; }
        public bool? IsOffice { get; set; }
        public bool? IsAll { get; set; }
        public CategoryDepartment()
        {
        }
    }
}

