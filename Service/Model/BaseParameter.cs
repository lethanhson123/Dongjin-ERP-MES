namespace Service.Model
{
    public partial class BaseParameter<T> : Data.Model.BaseModel
    {       

        public T? BaseModel { get; set; }
        public List<T>? List { get; set; }
        public List<long>? ListID { get; set; }
        public List<long>? ListID01 { get; set; }
        public List<long>? ListID02 { get; set; }
        public List<long>? ListID03 { get; set; }
        public List<Dictionary<string, object?>>? NewCreatedWires { get; set; }
        public string? SearchString { get; set; }        
        public string? SearchStringFilter { get; set; }
        public string? SearchStringFilter01 { get; set; }
        public string? SearchStringFilter02 { get; set; }
        public string? SortField { get; set; }
        public string? SortDirection { get; set; }
        public List<string>? ListSearchString { get; set; }
        public string? Language { get; set; }
        public int? Page { get; set; }
        public int? PageIndex { get; set; }
        public int? PageSize { get; set; }
        public int? Year { get; set; }
        public int? Month { get; set; }
        public int? Day { get; set; }
        public int? Quarter { get; set; }
        public string? UserName { get; set; }
        public string? Password { get; set; }
        public string? Token { get; set; }
        public bool? IsUpload { get; set; }
        public bool? IsShow { get; set; }
        public bool? IsOffice { get; set; }
        public DateTime? Date { get; set; }
        public string? DateOnly { get; set; }
        public DateTime? DateBegin { get; set; }
        public DateTime? DateEnd { get; set; }
        
        public int? Action { get; set; }
        public long? CategoryDepartmentID { get; set; }
        public long? CategoryHRMPhongBanID { get; set; }
        public long? CategoryHRMDieuKienHopDongID { get; set; }
        public long? CategoryStatusID { get; set; }
        public long? CategoryPositionID { get; set; }
        public long? CategoryProcessID { get; set; }
        public bool? IsComplete { get; set; }
        public bool? IsSplitOEM { get; set; }
        public bool? IsSplitLocation { get; set; }
        public bool? IsShowZeroStock { get; set; }
        public long? MembershipID { get; set; }
        public long? ApplicationID { get; set; }
        public int? Quantity { get; set; }
        public decimal? QuantityDecimal { get; set; }
        public long? GeneralID { get; set; }
        public long? MaterialID { get; set; }
        public string? Barcode { get; set; }
        public string? Longitude { get; set; }
        public string? Latitude { get; set; }
        public string? CCCD { get; set; }
        public string? Phone { get; set; }

        public bool? Active003 { get; set; }
        public bool? Active001 { get; set; }
        public bool? Active002 { get; set; }
        public bool? Active004 { get; set; }
        public bool? IsQC { get; set; }
        public BaseParameter()
        {            
            BaseModel = (T)Activator.CreateInstance(typeof(T));
            List = new List<T>();
        }

    }
}
