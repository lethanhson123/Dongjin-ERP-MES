namespace Data.Model
{
    public partial class HRMDanhGiaHieuSuat : BaseModel
    {
        public int? Year { get; set; }
        public DateTime? DateBegin { get; set; }
        public DateTime? DateEnd { get; set; }
        public decimal? MaxScore { get; set; }
        public decimal? Weight { get; set; }
        public bool? IsOffice { get; set; }
        public HRMDanhGiaHieuSuat()
        {
            CreateDate = GlobalHelper.InitializationDateTime;
        }
    }
}
