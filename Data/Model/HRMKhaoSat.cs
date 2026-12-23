namespace Data.Model
{
    public partial class HRMKhaoSat : BaseModel
    {
        public DateTime? Date { get; set; }
        public HRMKhaoSat()
        {
            Date = GlobalHelper.InitializationDateTime;
        }
    }
}

