namespace Service.Model
{
    public sealed class OrganizationChartDepartmentOptionDto
    {
        public long Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string LocalizedName { get; set; } = string.Empty;
    }

    public sealed class OrganizationChartMemberDto
    {
        public long ID { get; set; }
        public long? CompanyID { get; set; }
        public string? UserName { get; set; }
        public string? Name { get; set; }
        public long? CategoryHRMPhongBanID { get; set; }
        public string? CategoryHRMPhongBanName { get; set; }
        public string LocalizedDepartmentName { get; set; } = string.Empty;
        public long? CategoryHRMCapDoToChucID { get; set; }
        public long? DirectManagerMembershipID { get; set; }
    }

    public sealed class OrganizationChartNodeDto
    {
        public long ID { get; set; }
        public long? CompanyID { get; set; }
        public string? UserName { get; set; }
        public string? Name { get; set; }
        public string? NameKorean { get; set; }
        public long? CategoryHRMPhongBanID { get; set; }
        public string? CategoryHRMPhongBanName { get; set; }
        public string? LocalizedDepartmentName { get; set; } = string.Empty;
        public string? CategoryHRMPhongBanNameEnglish { get; set; }
        public string? CategoryHRMPhongBanNameKorean { get; set; }
        public string? DepartmentKorean { get; set; }
        public string? CategoryHRMChucDanhName { get; set; }
        public string? CategoryPositionName { get; set; }
        public string? PositionKorean { get; set; }
        public string? Rank { get; set; }
        public string? RankKorean { get; set; }
        public long? CategoryHRMCapDoToChucID { get; set; }
        public string? LevelCode { get; set; }
        public string? LevelName { get; set; }
        public string? LevelDisplay { get; set; }
        public string? LevelDescription { get; set; }
        public string? LocalizedLevelName { get; set; }
        public int? LevelSortOrder { get; set; }
        public bool? LevelActive { get; set; }
        public long? DirectManagerMembershipID { get; set; }
    }
}
