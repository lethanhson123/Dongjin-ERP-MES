namespace Repository.Interface
{
    public interface IBOMCuttingListConvertJointTerminalRepository : IBaseRepository<BOMCuttingListConvertJointTerminal>
    {
        Task<int> SaveImportRowsAsync(List<BOMCuttingListConvertJointTerminal> records, long? membershipID);
    }
}
