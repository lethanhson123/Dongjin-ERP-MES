namespace Service.Interface
{
    public interface IIQC_NGService : IBaseService<BOM>
    {
        Task<BaseResult<IQC_NG>> GetByCompanyID_Begin_End_SearchStringToListAsync(BaseParameter<IQC_NG> BaseParameter);
        Task<BaseResult<IQC_NG>> CreateAutoAsync(BaseParameter<IQC_NG> BaseParameter);
    }
}

