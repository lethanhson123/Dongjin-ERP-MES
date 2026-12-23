namespace Service.Interface
{
    public interface IPdcmpnyService
    {
        Task<List<pdcmpny>> GetAllToListAsync();
        Task<pdcmpny?> GetByIDAsync(int cmpnyIdx);
        Task<List<pdcmpny>> GetBySearchStringToListAsync(string searchString);
    }
}
