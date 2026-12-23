namespace Repository.Implement
{
    public class HRMMayChamCongTienTrinhRepository : BaseRepository<HRMMayChamCongTienTrinh>, IHRMMayChamCongTienTrinhRepository
    {
        public HRMMayChamCongTienTrinhRepository(Context.Context.Context context) : base(context)
        {
        }
    }
}