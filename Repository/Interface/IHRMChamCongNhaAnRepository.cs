namespace Repository.Interface
{
    public interface IHRMChamCongNhaAnRepository : IBaseRepository<HRMChamCongNhaAn>
    {
        Task<(List<HRMChamCongNhaAn> Items, int TotalCount)> GetByMembershipIDPagedAsync(long membershipID, int pageIndex, int pageSize);
    }
}

