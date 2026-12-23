namespace Service.Interface
{
    public interface IHRMChamCongBarcodeService : IBaseService<HRMChamCongBarcode>
    {
        Task<BaseResult<HRMChamCongBarcode>> GetBySearchString_RandomToListAsync(BaseParameter<HRMChamCongBarcode> BaseParameter);
        Task<BaseResult<HRMChamCongBarcode>> GetByCategoryDepartmentID_SearchString_RandomToListAsync(BaseParameter<HRMChamCongBarcode> BaseParameter);
        Task<BaseResult<HRMChamCongBarcode>> GetCodeAsync(BaseParameter<HRMChamCongBarcode> BaseParameter);
    }
}

