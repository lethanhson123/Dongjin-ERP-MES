namespace Service.Implement
{
    public class CategoryHRMDieuKienHopDongService : BaseService<CategoryHRMDieuKienHopDong, ICategoryHRMDieuKienHopDongRepository>, ICategoryHRMDieuKienHopDongService
    {
        public CategoryHRMDieuKienHopDongService(ICategoryHRMDieuKienHopDongRepository repository) : base(repository)
        {
        }
    }
}
