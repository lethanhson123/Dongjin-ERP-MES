using Data.Model;
using Repository.Interface;
using Service.Interface;
using Service.Model;

namespace Service.Implement
{
    public class HRMNgayNghiLeService : BaseService<HRMNgayNghiLe, IHRMNgayNghiLeRepository>, IHRMNgayNghiLeService
    {
        private readonly Context.Context.Context _context;

        public HRMNgayNghiLeService(
            IHRMNgayNghiLeRepository repository,
            Context.Context.Context context) : base(repository)
        {
            _context = context;
        }

        public async Task<BaseResult<HRMNgayNghiLe>> GetByCompanyIDAndYearAsync(long? companyID, int year)
        {
            var result = new BaseResult<HRMNgayNghiLe>();
            var yearBegin = new DateTime(year, 1, 1);
            var yearEnd = yearBegin.AddYears(1);
            result.List = await _context.HRMNgayNghiLe
                .Where(item => item.Active == true
                    && item.CompanyID == companyID
                    && item.DateBegin < yearEnd
                    && item.DateEnd >= yearBegin)
                .OrderBy(item => item.DateBegin)
                .ToListAsync();
            result.StatusCode = 200;
            result.Count = result.List.Count;
            return result;
        }

        public async Task<BaseResult<HRMNgayNghiLe>> GetByCompanyIDAndYearAndEmptyAsync(long? companyID, int year)
        {
            var result = await GetByCompanyIDAndYearAsync(companyID, year);
            result.List.Insert(0, new HRMNgayNghiLe
            {
                ID = 0,
                CompanyID = companyID,
                Active = true,
                Year = year,
            });
            result.Count = result.List.Count;
            return result;
        }
    }
}
