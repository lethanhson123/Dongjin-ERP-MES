namespace Data.Model
{
    public partial class HRMDanhGiaHieuSuatKetQua : BaseModel
    {
        public long? HRMDanhGiaDotID { get; set; }
        public string? HRMDanhGiaDotName { get; set; }
        public long? HRMDanhGiaCapBacID { get; set; }
        public string? HRMDanhGiaCapBacName { get; set; }
        public long? MembershipID { get; set; }
        public string? MembershipCode { get; set; }
        public string? MembershipName { get; set; }
        public long? CategoryDepartmentID { get; set; }
        public string? CategoryDepartmentName { get; set; }
        public long? CategoryPositionID { get; set; }
        public string? CategoryPositionName { get; set; }
        public long? EvaluatorMembershipID { get; set; }
        public string? EvaluatorMembershipCode { get; set; }
        public string? EvaluatorMembershipName { get; set; }
        public string? RoleCode { get; set; }
        public decimal? Weight { get; set; }
        public string? DetailScores { get; set; }
        public decimal? ScoreTotal { get; set; }
        public decimal? ScoreWeighted { get; set; }
        public string? Comment { get; set; }
        public bool? IsSubmitted { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public string? SelfReviewContent { get; set; }
        public bool? SelfReviewSubmitted { get; set; }
        public DateTime? SelfReviewSubmittedDate { get; set; }
        public decimal? FinalScore { get; set; }
        public string? Rank { get; set; }
        public string? FinalComment { get; set; }
        public decimal? AttendanceScore { get; set; }
        public decimal? QualityScore { get; set; }
        public decimal? ProductivityScore { get; set; }
        public decimal? SafetyScore { get; set; }
        public decimal? AttitudeScore { get; set; }
        public decimal? TotalScore { get; set; }
        public long? CategoryStatusID { get; set; }
        public string? CategoryStatusName { get; set; }
        public HRMDanhGiaHieuSuatKetQua()
        {
            CreateDate = GlobalHelper.InitializationDateTime;
        }
    }
}
