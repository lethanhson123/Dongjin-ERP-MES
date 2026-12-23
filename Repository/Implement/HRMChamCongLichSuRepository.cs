namespace Repository.Implement
{
    public class HRMChamCongLichSuRepository : BaseRepository<HRMChamCongLichSu>
    , IHRMChamCongLichSuRepository
    {
        private readonly Context.Context.Context _context;
        public HRMChamCongLichSuRepository(Context.Context.Context context) : base(context)
        {
            _context = context;
        }

        public Task<List<HRMChamCongLichSu>> GetByEmployeeCodesAndDateRangeAsync(
            long companyID,
            List<string> employeeCodes,
            DateTime dateBegin,
            DateTime dateEndExclusive)
        {
            if (employeeCodes.Count == 0)
            {
                return Task.FromResult(new List<HRMChamCongLichSu>());
            }

            return _context.HRMChamCongLichSu
                .AsNoTracking()
                .Where(attendance => attendance.CompanyID == companyID
                    && attendance.MembershipCode != null
                    && employeeCodes.Contains(attendance.MembershipCode)
                    && attendance.Date.HasValue
                    && attendance.Date.Value >= dateBegin
                    && attendance.Date.Value < dateEndExclusive)
                .Select(attendance => new HRMChamCongLichSu
                {
                    Date = attendance.Date,
                    MembershipCode = attendance.MembershipCode
                })
                .ToListAsync();
        }
    }
}

