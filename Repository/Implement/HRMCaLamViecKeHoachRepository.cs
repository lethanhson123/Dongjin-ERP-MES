namespace Repository.Implement
{
    public class HRMCaLamViecKeHoachRepository : BaseRepository<HRMCaLamViecKeHoach>
    , IHRMCaLamViecKeHoachRepository
    {
        private readonly Context.Context.Context _context;
        public HRMCaLamViecKeHoachRepository(Context.Context.Context context) : base(context)
        {
            _context = context;
        }

        public Task<List<HRMCaLamViecKeHoach>> GetByEmployeeCodesAndDateRangeAsync(
            long companyID,
            List<string> employeeCodes,
            DateTime dateBegin,
            DateTime dateEndExclusive)
        {
            if (employeeCodes.Count == 0)
            {
                return Task.FromResult(new List<HRMCaLamViecKeHoach>());
            }

            return _context.HRMCaLamViecKeHoach
                .AsNoTracking()
                .Where(schedule => schedule.CompanyID == companyID
                    && schedule.MembershipCode != null
                    && employeeCodes.Contains(schedule.MembershipCode)
                    && schedule.Date.HasValue
                    && schedule.Date.Value >= dateBegin
                    && schedule.Date.Value < dateEndExclusive)
                .Select(schedule => new HRMCaLamViecKeHoach
                {
                    ID = schedule.ID,
                    CreateDate = schedule.CreateDate,
                    UpdateDate = schedule.UpdateDate,
                    Date = schedule.Date,
                    MembershipCode = schedule.MembershipCode,
                    CategoryHRMCaLamViecID = schedule.CategoryHRMCaLamViecID,
                    Quantity01 = schedule.Quantity01,
                    Quantity02 = schedule.Quantity02,
                    Quantity03 = schedule.Quantity03,
                    Quantity04 = schedule.Quantity04
                })
                .ToListAsync();
        }

        public async Task<List<HRMCaLamViecKeHoach>> GetByCompanyIDAndCategoryPhongBanIDAndDateToListAsync(long CompanyID, long CategoryHRMPhongBanID, DateTime DateBegin, DateTime DateEnd)
        {
            var query = _context.HRMCaLamViecKeHoach.AsNoTracking().AsQueryable();
            if (CompanyID > 0)
            {
                query = query.Where(item => item.CompanyID == CompanyID);
            }
            if (CategoryHRMPhongBanID > 0)
            {
                query = query.Where(item => item.CategoryHRMPhongBanId == CategoryHRMPhongBanID);
            }
            if (DateBegin != DateTime.MinValue)
            {
                var endDate = DateEnd == DateTime.MinValue ? DateBegin : DateEnd;
                if (endDate < DateBegin)
                {
                    endDate = DateBegin;
                }

                var start = DateBegin.Date;
                var endExclusive = endDate.Date.AddDays(1);
                query = query.Where(item => item.Date.HasValue
                    && item.Date.Value >= start
                    && item.Date.Value < endExclusive);
            }
            var result = await query.ToListAsync();
            return result ?? new List<HRMCaLamViecKeHoach>();
        }

        public async Task<List<Membership>> GetMembershipByCodesAsync(List<string> codes)
        {
            return await _context.Membership
                .AsNoTracking()
                .Where(o => o.Active == true && o.UserName != null && codes.Contains(o.UserName))
                .ToListAsync();
        }

        public async Task<List<CategoryHRMCaLamViec>> GetCategoryHRMCaLamViecByNamesAsync(List<string> names)
        {
            return await _context.CategoryHRMCaLamViec
                .AsNoTracking()
                .Where(o => o.Active == true && o.Name != null && names.Contains(o.Name))
                .ToListAsync();
        }

        public async Task<int?> GetCategoryHRMPhongBanIDByNameAsync(string name, long? companyID)
        {
            if (string.IsNullOrEmpty(name)) return null;
            var normalized = name.Trim();
            var query = _context.CategoryHRMPhongBan.AsNoTracking().Where(item => item.Name == normalized || item.Code == normalized);
            if (companyID > 0)
            {
                query = query.Where(item => item.CompanyID == companyID);
            }
            var categoryHRMPhongBan = await query.FirstOrDefaultAsync();
            return categoryHRMPhongBan != null ? (int?)categoryHRMPhongBan.ID : null;
        }

        public async Task<List<HRMCaLamViecKeHoach>> SaveRangeAsync(List<HRMCaLamViecKeHoach> models)
        {
            if (models == null || models.Count == 0) return new List<HRMCaLamViecKeHoach>();

            var now = DateTime.Now;
            foreach (var model in models)
            {
                model.Date = model.Date?.Date;
                model.CreateDate ??= now;
                model.UpdateDate ??= now;
            }

            // Replace all schedules for each incoming company/employee/date key.
            // An import can change a day from multiple shift rows to a different set,
            // so remove every existing row for that key before inserting the import rows.
            var incomingKeys = models
                .Where(x => x.CompanyID.HasValue
                    && !string.IsNullOrWhiteSpace(x.MembershipCode)
                    && x.Date.HasValue)
                .Select(x => (
                    CompanyID: x.CompanyID!.Value,
                    Code: x.MembershipCode!.Trim().ToUpperInvariant(),
                    Date: x.Date!.Value.Date))
                .Distinct()
                .ToList();

            if (incomingKeys.Count > 0)
            {
                var companyIDs = incomingKeys.Select(x => x.CompanyID).Distinct().ToList();
                var membershipCodes = incomingKeys.Select(x => x.Code).Distinct().ToList();
                var dates = incomingKeys.Select(x => x.Date).Distinct().ToList();
                var existing = await _context.HRMCaLamViecKeHoach
                    .Where(x => x.CompanyID.HasValue && companyIDs.Contains(x.CompanyID.Value)
                        && x.MembershipCode != null && membershipCodes.Contains(x.MembershipCode.Trim().ToUpper())
                        && x.Date.HasValue && dates.Contains(x.Date.Value.Date))
                    .ToListAsync();

                var incomingKeySet = incomingKeys.ToHashSet();
                var existingToReplace = existing.Where(x => x.CompanyID.HasValue
                    && !string.IsNullOrWhiteSpace(x.MembershipCode)
                    && x.Date.HasValue
                    && incomingKeySet.Contains((
                        CompanyID: x.CompanyID.Value,
                        Code: x.MembershipCode!.Trim().ToUpperInvariant(),
                        Date: x.Date.Value.Date)))
                    .ToList();
                _context.HRMCaLamViecKeHoach.RemoveRange(existingToReplace);
            }

            foreach (var model in models)
            {
                model.ID = 0;
                await _context.HRMCaLamViecKeHoach.AddAsync(model);
            }

            await _context.SaveChangesAsync();
            return models;
        }

        public async Task<HRMCaLamViecKeHoach> Save20260930Async(HRMCaLamViecKeHoach model)
        {
            if (model.Date.HasValue)
            {
                model.Date = model.Date.Value.Date;
            }
            if (model.CompanyID > 0)
            {
                var company = await _context.Company.AsNoTracking().FirstOrDefaultAsync(item => item.ID == model.CompanyID);
                if (company != null)
                {
                    model.CompanyName = company.Name;
                }
            }
            if (model.CategoryHRMPhongBanId > 0)
            {
                var categoryHRMPhongBan = await _context.CategoryHRMPhongBan.AsNoTracking().FirstOrDefaultAsync(item => item.ID == model.CategoryHRMPhongBanId);
                if (categoryHRMPhongBan != null)
                {
                    model.CategoryHRMPhongBanName = !string.IsNullOrEmpty(categoryHRMPhongBan.Name) ? categoryHRMPhongBan.Name : categoryHRMPhongBan.Code;
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(model.CategoryHRMPhongBanName))
                {
                    model.CategoryHRMPhongBanName = model.CategoryHRMPhongBanName.Trim();
                    var categoryHRMPhongBan = await _context.CategoryHRMPhongBan.AsNoTracking()
                        .FirstOrDefaultAsync(item => (item.Name == model.CategoryHRMPhongBanName || item.Code == model.CategoryHRMPhongBanName)
                            && (model.CompanyID == null || model.CompanyID == 0 || item.CompanyID == model.CompanyID));
                    if (categoryHRMPhongBan != null)
                    {
                        model.CategoryHRMPhongBanId = (int)categoryHRMPhongBan.ID;
                    }
                }
            }
            if (model.MembershipID > 0)
            {
                var membership = await _context.Membership.FindAsync((long)model.MembershipID);
                if (membership != null)
                {
                    model.MembershipCode = membership.UserName;
                    model.MembershipName = membership.Name;               
                    if (model.CategoryHRMPhongBanId > 0)
                    {
                        membership.CategoryHRMPhongBanID = model.CategoryHRMPhongBanId;
                    }
                    if (!string.IsNullOrEmpty(model.CategoryHRMPhongBanName))
                    {
                        membership.CategoryHRMPhongBanName = model.CategoryHRMPhongBanName;
                    }
                    membership.UpdateDate = model.UpdateDate;
                    membership.UpdateUserID = model.UpdateUserID;
                    membership.UpdateUserCode = model.UpdateUserCode;
                    membership.UpdateUserName = model.UpdateUserName;
                }
            }
            if (model.CategoryHRMCaLamViecID > 0)
            {
                var categoryHRMCaLamViec = await _context.CategoryHRMCaLamViec.AsNoTracking().FirstOrDefaultAsync(item => item.ID == model.CategoryHRMCaLamViecID);
                if (categoryHRMCaLamViec != null)
                {
                    model.CategoryHRMCaLamViecName = categoryHRMCaLamViec.Name;
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(model.CategoryHRMCaLamViecName))
                {
                    model.CategoryHRMCaLamViecName = model.CategoryHRMCaLamViecName.Trim();
                    var categoryHRMCaLamViec = await _context.CategoryHRMCaLamViec.AsNoTracking().FirstOrDefaultAsync(item => item.Name == model.CategoryHRMCaLamViecName);
                    if (categoryHRMCaLamViec != null)
                    {
                        model.CategoryHRMCaLamViecID = (int)categoryHRMCaLamViec.ID;
                    }
                }
            }
            if (model.ID > 0)
            {
                var modelOld = await _context.HRMCaLamViecKeHoach.FindAsync(model.ID);
                if (modelOld != null)
                {
                    modelOld.Date = model.Date;
                    modelOld.Quantity01 = model.Quantity01;
                    modelOld.Quantity02 = model.Quantity02;
                    modelOld.Quantity03 = model.Quantity03;
                    modelOld.Quantity04 = model.Quantity04;
                    modelOld.MembershipID = model.MembershipID;
                    modelOld.MembershipName = model.MembershipName;
                    modelOld.MembershipCode = model.MembershipCode;
                    modelOld.CategoryHRMCaLamViecID = model.CategoryHRMCaLamViecID;
                    modelOld.CategoryHRMCaLamViecName = model.CategoryHRMCaLamViecName;
                    modelOld.CategoryDepartmentID = model.CategoryDepartmentID;
                    modelOld.CategoryDepartmentName = model.CategoryDepartmentName;
                    modelOld.CompanyID = model.CompanyID;
                    modelOld.CompanyName = model.CompanyName;
                    modelOld.Note = model.Note;
                    modelOld.Active = model.Active;
                    modelOld.UpdateDate = model.UpdateDate;
                    modelOld.UpdateUserID = model.UpdateUserID;
                    modelOld.UpdateUserCode = model.UpdateUserCode;
                    modelOld.UpdateUserName = model.UpdateUserName;
                    await _context.SaveChangesAsync();
                    return modelOld;
                }
                return model;
            }
            else
            {
                model.ID = 0;
                model.CreateDate = model.CreateDate ?? DateTime.Now;
                model.UpdateDate = model.UpdateDate ?? DateTime.Now;
                await _context.HRMCaLamViecKeHoach.AddAsync(model);
                await _context.SaveChangesAsync();
                return model;
            }
        }
    }
}
