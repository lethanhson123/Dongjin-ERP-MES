using Data.Model;
using Repository.Interface;

namespace Repository.Implement
{
    public class HRMNgayNghiLeRepository : BaseRepository<HRMNgayNghiLe>, IHRMNgayNghiLeRepository
    {
        public HRMNgayNghiLeRepository(Context.Context.Context context) : base(context)
        {
        }
    }
}
