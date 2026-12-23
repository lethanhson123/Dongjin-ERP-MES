namespace RDRepository.Interface
{
    public interface IAnnualLeaveBalanceFileRepository
    {
        Task AddAsync(AnnualLeaveBalanceFile file);
    }
}
