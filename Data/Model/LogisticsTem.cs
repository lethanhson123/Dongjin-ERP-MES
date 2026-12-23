namespace Data.Model
{
    public partial class LogisticsTem : BaseModel
    {
        public DateTime? Date { get; set; }
        public long? MaterialID { get; set; }
        public string? MaterialCode { get; set; }
        public string? MaterialName { get; set; }
        public decimal? Quantity { get; set; }
        public int? Quantity01 { get; set; }
        public string? CategoryLocationName { get; set; }
        public string? CategoryUnitName { get; set; }

        public LogisticsTem()
        {
            Date = GlobalHelper.InitializationDateTime;
            Quantity = 1;
            Quantity01 = 1;
        }
    }
}

