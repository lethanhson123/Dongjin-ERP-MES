namespace Data.Model
{
    public partial class TraceabilityDetail : BaseModel
    {
        public string? ListProperty { get; set; }
        public string? ListBOM { get; set; }
        public string? ListProduction { get; set; }       
        public TraceabilityDetail()
        {
        }
    }
}

