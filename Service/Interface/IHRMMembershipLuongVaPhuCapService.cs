namespace Service.Interface
{
    public interface IHRMMembershipLuongVaPhuCapService : IBaseService<HRMMembershipLuongVaPhuCap>
    {
        Task<BaseResult<HRMMembershipLuongVaPhuCap>> GetByMemberShipCodeAndDate(BaseParameter<HRMMembershipLuongVaPhuCap> BaseParameter);
        Task<SalaryImportPreviewResult> PreviewImportAsync(BaseParameter<HRMMembershipLuongVaPhuCap> parameter);
        Task<BaseResult<HRMMembershipLuongVaPhuCap>> SaveAndUploadExcelFileAsync(BaseParameter<HRMMembershipLuongVaPhuCap> parameter);
        Task<Membership?> GetCurrentMembershipAsync(long membershipID);
        Task<string?> GetMembershipByCodeAndCompanyAsync(BaseParameter<HRMMembershipLuongVaPhuCap> parameter, string webRootPath);
        Task<BaseResult<Membership>> GetSalarySlipEmployeesAsync(BaseParameter<HRMMembershipLuongVaPhuCap> parameter, long currentUserID);
        Task<string?> GetSalarySlipForEmployeeAsync(BaseParameter<HRMMembershipLuongVaPhuCap> parameter, long currentUserID, string webRootPath);
    }
}
