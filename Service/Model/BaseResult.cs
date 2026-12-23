namespace Service.Model
{
    public partial class BaseResult<T>
    {
        public int? StatusCode { get; set; }
        public string? Message { get; set; }
        public string? Note { get; set; }
        public T? BaseModel { get; set; }
        public TraceabilityDetailModelTranfer? TraceabilityDetailModelTranfer { get; set; }
        public List<T>? List { get; set; }
        public List<T>? ListFilter { get; set; }
        public List<T>? ListParent { get; set; }
        public List<T>? ListChild { get; set; }
        public List<T>? List01 { get; set; }
        public List<T>? List02 { get; set; }
        public List<T>? List03 { get; set; }
        public List<T>? List04 { get; set; }
        public List<T>? List05 { get; set; }
        public List<T>? List06 { get; set; }
        public List<T>? List07 { get; set; }
        public List<T>? List08 { get; set; }
        public List<T>? List09 { get; set; }
        public List<T>? List10 { get; set; }
        public List<T>? List11 { get; set; }
        public List<HRMChamCongLichSuSummary>? ListSummary { get; set; }
        public List<long>? ListID { get; set; }
        public int? Count { get; set; }
        public int? TotalCount { get; set; }
        public int? PageIndex { get; set; }
        public int? PageSize { get; set; }
        public int? Sum { get; set; }
        public decimal? Count01 { get; set; }
        public decimal? Count02 { get; set; }
        public decimal? Count03 { get; set; }
        public decimal? Count04 { get; set; }
        public decimal? Count05 { get; set; }
        public decimal? Count06 { get; set; }
        public decimal? Count07 { get; set; }
        public decimal? Count08 { get; set; }
        public decimal? Count09 { get; set; }
        public bool? IsCheck { get; set; }
        public List<int>? VisibleDateColumns { get; set; }
        public BaseResult()
        {
            StatusCode = 200;
            BaseModel = (T)Activator.CreateInstance(typeof(T));
            List = new List<T>();
            ListFilter = new List<T>();
        }
    }
}

