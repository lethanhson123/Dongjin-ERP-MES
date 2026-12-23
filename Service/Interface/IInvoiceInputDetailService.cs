namespace Service.Interface
{
    public interface IInvoiceInputDetailService : IBaseService<InvoiceInputDetail>
    {
        Task<BaseResult<InvoiceInputDetail>> GetStockByCompanyID_MaterialIDToListAsync(BaseParameter<InvoiceInputDetail> BaseParameter);
    }
}

