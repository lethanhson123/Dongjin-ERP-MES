namespace Service.Interface
{
    public interface IBOMCuttingListConvertJointTerminalService : IBaseService<BOMCuttingListConvertJointTerminal>
    {
        Task<BaseResult<BOMCuttingListConvertJointTerminal>> ImportFromExcelAsync(Stream fileStream, long? membershipID);
        Task<BaseResult<BOMCuttingListConvertJointTerminal>> ExportToExcelAsync(BaseParameter<BOMCuttingListConvertJointTerminal> BaseParameter);
    }
}
