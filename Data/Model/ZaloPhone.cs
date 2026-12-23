namespace Data.Model
{
    public partial class ZaloPhone : BaseModel
    {
        public DateTime? DateBegin { get; set; }
        public DateTime? DateEnd { get; set; }
        public bool? IsSync { get; set; }
        public ZaloPhone()
        {
            Active = true;
            IsSync = false;
            DateBegin = GlobalHelper.InitializationDateTime;
        }
    }
}

