namespace Data.Model
{
    public partial class Membership : BaseModel
    {
        public int? USER_IDX { get; set; }
        public string? UserName { get; set; }
        public int? TimeKeepingCode { get; set; }
        public string? Password { get; set; }
        public string? GUID { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? CCCD { get; set; }
        public DateTime? CCCDNgayCap { get; set; }
        public DateTime? CCCDNgayHetHan { get; set; }
        public string? CCCDNoiCap { get; set; }
        public string? CCCDiaChi { get; set; }
        public string? CCCDNoiSinh { get; set; }
        public DateTime? NgaySinh { get; set; }
        public int? Tuoi { get; set; }
        public DateTime? NgayVaoLam { get; set; }
        public int? Year { get; set; }
        public int? Month { get; set; }
        public int? Day { get; set; }
        public DateTime? NgayNghiViec { get; set; }
        public string? LyDoNghiViec { get; set; }
        public string? NganHang { get; set; }
        public string? NganHangTaiKhoan { get; set; }
        public long? MembershipMenuGroupID { get; set; }
        public string? MembershipMenuGroupName { get; set; }
        public long? CategoryDepartmentID { get; set; }
        public string? CategoryDepartmentName { get; set; }
        public long? CategoryPositionID { get; set; }
        public string? CategoryPositionName { get; set; }
        public long? CategoryHRMKhoiID { get; set; }
        public string? CategoryHRMKhoiName { get; set; }
        public long? CategoryHRMDanTocID { get; set; }
        public string? CategoryHRMDanTocName { get; set; }
        public long? CategoryHRMGioiTinhID { get; set; }
        public string? CategoryHRMGioiTinhName { get; set; }
        public long? CategoryHRMHonNhanID { get; set; }
        public string? CategoryHRMHonNhanName { get; set; }
        public long? CategoryHRMTrinhDoID { get; set; }
        public string? CategoryHRMTrinhDoName { get; set; }
        public long? CategoryHRMChuyenNganhID { get; set; }
        public string? CategoryHRMChuyenNganhName { get; set; }
        public long? CategoryHRMTinhThanhID { get; set; }
        public string? CategoryHRMTinhThanhName { get; set; }
        public long? CategoryHRMQuanHuyenID { get; set; }
        public string? CategoryHRMQuanHuyenName { get; set; }
        public long? CategoryHRMXaPhuongID { get; set; }
        public string? CategoryHRMXaPhuongName { get; set; }
        public string? DiaChi { get; set; }
        public long? NguyenQuanID { get; set; }
        public string? NguyenQuanName { get; set; }
        public string? NguyenQuanCode { get; set; }
        public long? CategoryHRMChucDanhID { get; set; }
        public string? CategoryHRMChucDanhName { get; set; }
        public long? CategoryHRMCapDoToChucID { get; set; }
        public long? DirectManagerMembershipID { get; set; }
        public long? CategoryHRMTinhTrangLamViecID { get; set; }
        public string? CategoryHRMTinhTrangLamViecName { get; set; }
        public long? CategoryHRMPhongBanID { get; set; }
        public string? CategoryHRMPhongBanName { get; set; }
        public long? CategoryHRMQuocGiaID { get; set; }
        public string? CategoryHRMQuocGiaName { get; set; }
        public long? CategoryHRMKyNangID { get; set; }
        public string? CategoryHRMKyNangName { get; set; }
        public long? CategoryProcessID { get; set; }
        public string? CategoryProcessName { get; set; }
        public long? CategoryHRMCaLamViecID { get; set; }
        public string? CategoryHRMCaLamViecName { get; set; }
        public string? NameKorean { get; set; }
        public string? DepartmentKorean { get; set; }
        public string? PositionKorean { get; set; }
        public string? Rank { get; set; }
        public string? RankKorean { get; set; }
        public string? EmploymentType { get; set; }
        public string? Certificate { get; set; }
        public string? OverseasExperience { get; set; }
        public string? ForeignLanguageLevel { get; set; }
        public long? CategoryHRMDieuKienHopDongID { get; set; }
        public string? CategoryHRMDieuKienHopDongName { get; set; }
        public string? ContractCondition { get; set; }
        public string? RewardsDiscipline { get; set; }
        public string? PromotionHistory { get; set; }
        public DateTime? TrainingDate { get; set; }
        public decimal? WorkExperience { get; set; }
        public decimal? TotalAnnualLeaveDays { get; set; }
        public string? Other { get; set; }
        public DateTime? DateBegin { get; set; }
        public bool? IsOnline { get; set; }
        public bool? IsOffice { get; set; }
        public bool? IsForeign { get; set; }
        public string? URL { get; set; }
        public string? Search { get; set; }
        public Membership()
        {
            IsOffice = false;
        }
    }
}

