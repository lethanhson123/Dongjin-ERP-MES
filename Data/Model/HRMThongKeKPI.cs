namespace Data.Model
{
    public partial class HRMThongKeKPI : BaseModel
    {
        public long? CategoryDepartmentID { get; set; }
        public string? CategoryDepartmentName { get; set; }
        public long? CategoryStatusID { get; set; }
        public string? CategoryStatusName { get; set; }
        public decimal? Target { get; set; }
        public decimal? CurrentResult { get; set; }
        public decimal? Weight { get; set; }
        public decimal? RateAchievement { get; set; }

        public HRMThongKeKPI()
        {
            CreateDate = GlobalHelper.InitializationDateTime;
        }
    }
}
