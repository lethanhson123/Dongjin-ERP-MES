namespace Data.Model
{
    public partial class CategoryHRMKyNang : BaseModel
    {
        public decimal? Month { get; set; }
        public CategoryHRMKyNang()
        {
            Active = true;
        }
    }
}

