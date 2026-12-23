namespace Data.Model
{
    public partial class Process : BaseModel
    {

        public DateTime? DateBegin { get; set; }
        public DateTime? DateEnd { get; set; }
        public long? CategoryDepartmentID { get; set; }
        public string? CategoryDepartmentName { get; set; }
        public long? CategoryProcedureID { get; set; }
        public string? CategoryProcedureName { get; set; }
        public long? CategoryProcessID { get; set; }
        public string? CategoryProcessName { get; set; }
        public decimal? Quantity01 { get; set; }
        public decimal? Quantity02 { get; set; }
        public decimal? Quantity03 { get; set; }
        public decimal? Quantity04 { get; set; }
        public decimal? Quantity05 { get; set; }

        public Process()
        {
        }
    }
}

