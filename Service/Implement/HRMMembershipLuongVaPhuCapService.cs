namespace Service.Implement
{
    public class HRMMembershipLuongVaPhuCapService : BaseService<HRMMembershipLuongVaPhuCap, IHRMMembershipLuongVaPhuCapRepository>, IHRMMembershipLuongVaPhuCapService
    {
        private const decimal StandardMonthlyWorkdays = 24m;
        private readonly IHRMMembershipLuongVaPhuCapRepository _repository;
        private readonly IHRMChamCongTongHopService _attendanceService;

        public HRMMembershipLuongVaPhuCapService(
            IHRMMembershipLuongVaPhuCapRepository repository,
            IHRMChamCongTongHopService attendanceService) : base(repository)
        {
            _repository = repository;
            _attendanceService = attendanceService;
        }

        public async Task<BaseResult<HRMMembershipLuongVaPhuCap>> GetByMemberShipCodeAndDate(BaseParameter<HRMMembershipLuongVaPhuCap> BaseParameter)
        {
            var result = new BaseResult<HRMMembershipLuongVaPhuCap> { List = new List<HRMMembershipLuongVaPhuCap>() };
            if (BaseParameter == null || !BaseParameter.CompanyID.HasValue || BaseParameter.CompanyID.Value <= 0 ||
                string.IsNullOrWhiteSpace(BaseParameter.SearchString) || !BaseParameter.Date.HasValue)
                return result;
            BaseParameter.SearchString = BaseParameter.SearchString.Trim();
            var records = await _repository.GetByMemberShipCodeAndDate(
                BaseParameter.CompanyID, BaseParameter.SearchString, BaseParameter.Date.Value);
            var defaultRecords = await _repository.GetDefaultByMemberShipCodeAsync(
                BaseParameter.CompanyID, BaseParameter.SearchString);
            var recordByCategory = defaultRecords.Concat(records)
                .Where(item => item.CategoryHRMLuongvaPhucapID.HasValue)
                .GroupBy(item => item.CategoryHRMLuongvaPhucapID!.Value)
                .ToDictionary(group => group.Key, group => group.OrderByDescending(item => item.Date.HasValue).ThenByDescending(item => item.ID).First());
            var categories = await _repository.GetCategoriesByCompanyAsync(BaseParameter.CompanyID);
            result.List = recordByCategory.Values.ToList();
            return result;
        }

        public Task<SalaryImportPreviewResult> PreviewImportAsync(BaseParameter<HRMMembershipLuongVaPhuCap> parameter)
        {
            try
            {
                var rows = ParseImportRows(parameter);
                if (rows == null)
                {
                    return Task.FromResult(new SalaryImportPreviewResult
                    {
                        StatusCode = 400,
                        Message = "Không có dữ liệu import."
                    });
                }

                return Task.FromResult(new SalaryImportPreviewResult
                {
                    StatusCode = 200,
                    Message = "Đọc dữ liệu Excel thành công.",
                    List = rows
                });
            }
            catch (System.Text.Json.JsonException)
            {
                return Task.FromResult(new SalaryImportPreviewResult
                {
                    StatusCode = 400,
                    Message = "Dữ liệu Excel gửi lên không đúng định dạng."
                });
            }
        }

        private async Task<BaseResult<HRMMembershipLuongVaPhuCap>> ValidateImportAsync(BaseParameter<HRMMembershipLuongVaPhuCap> parameter)
        {
            var userID = parameter.MembershipID ?? 0;
            var rows = ParseImportRows(parameter);
            var result = new BaseResult<HRMMembershipLuongVaPhuCap>();
            var errors = new List<string>();
            if (userID <= 0 || rows == null || rows.Count == 0)
            {
                result.StatusCode = 400;
                result.Message = "Không có dữ liệu hoặc người dùng không hợp lệ.";
                return result;
            }
            var companyNames = rows.Select(r => Normalize(r.CompanyName)).Where(n => n.Length > 0).Distinct().ToList();
            var companies = await _repository.GetCompaniesByNamesAsync(companyNames);
            var companyLookup = companies.GroupBy(c => Normalize(c.Name)).Where(g => g.Count() == 1)
                .ToDictionary(g => g.Key, g => g.First());
            var codes = rows.Select(r => Normalize(r.MembershipCode)).Where(c => c.Length > 0).Distinct().ToList();
            var employeeCache = new Dictionary<long, Dictionary<string, Membership>>();
            var categoryCache = new Dictionary<long, List<CategoryHRMLuongvaPhucap>>();
            var duplicateRows = rows.GroupBy(r => $"{Normalize(r.CompanyName)}|{(r.Month.HasValue && r.Year.HasValue ? $"{r.Year:D4}-{r.Month:D2}" : "DEFAULT")}|{Normalize(r.MembershipCode)}")
                .Where(g => g.Count() > 1).SelectMany(g => g).Select(r => r.ExcelRow).ToHashSet();
            if (duplicateRows.Count > 0) errors.AddRange(duplicateRows.Select(row => $"Dòng {row}: nhân viên bị lặp trong cùng công ty/kỳ lương."));

            var existingByMonth = new Dictionary<(long CompanyID, int Year, int Month), List<HRMMembershipLuongVaPhuCap>>();
            var existingDefaultsByCompany = new Dictionary<long, List<HRMMembershipLuongVaPhuCap>>();
            var previewResult = new List<HRMMembershipLuongVaPhuCap>();
            foreach (var row in rows)
            {
                var companyKey = Normalize(row.CompanyName);
                if (!companyLookup.TryGetValue(companyKey, out var company))
                {
                    errors.Add($"Dòng {row.ExcelRow}: không tìm thấy công ty '{row.CompanyName}'.");
                    continue;
                }
                if (!await _repository.UserCanAccessCompanyAsync(userID, company.ID))
                {
                    errors.Add($"Dòng {row.ExcelRow}: bạn không có quyền thao tác công ty '{company.Name}'.");
                    continue;
                }
                if (!employeeCache.ContainsKey(company.ID))
                {
                    employeeCache[company.ID] = (await _repository.GetMembershipsByCompanyAndCodesAsync(company.ID, codes))
                        .Where(m => !string.IsNullOrWhiteSpace(m.UserName)).GroupBy(m => Normalize(m.UserName))
                        .ToDictionary(g => g.Key, g => g.First());
                }
                var employeeKey = Normalize(row.MembershipCode);
                if (!employeeCache[company.ID].TryGetValue(employeeKey, out var employee))
                {
                    errors.Add($"Dòng {row.ExcelRow}: mã nhân viên '{row.MembershipCode}' không thuộc công ty '{company.Name}' hoặc đã ngừng hoạt động.");
                    continue;
                }
                if (row.Month.HasValue != row.Year.HasValue ||
                    (row.Month.HasValue && (row.Month.Value < 1 || row.Month.Value > 12 || row.Year!.Value < 2000 || row.Year.Value > 2100)))
                {
                    errors.Add($"Dòng {row.ExcelRow}: tháng/năm không hợp lệ; cần điền đủ cả hai hoặc để trống cả hai để lưu mặc định.");
                    continue;
                }
                if (!categoryCache.ContainsKey(company.ID))
                {
                    categoryCache[company.ID] = await _repository.GetCategoriesByCompanyAsync(company.ID);
                }

                DateTime? date = row.Month.HasValue ? new DateTime(row.Year!.Value, row.Month.Value, 1) : null;
                List<HRMMembershipLuongVaPhuCap> existingForScope;
                if (date.HasValue)
                {
                    var monthKey = (company.ID, date.Value.Year, date.Value.Month);
                    if (!existingByMonth.ContainsKey(monthKey))
                        existingByMonth[monthKey] = await _repository.GetByCompanyAndMonthAsync(company.ID, date.Value);
                    existingForScope = existingByMonth[monthKey];
                }
                else
                {
                    if (!existingDefaultsByCompany.ContainsKey(company.ID))
                        existingDefaultsByCompany[company.ID] = await _repository.GetByCompanyDefaultAsync(company.ID);
                    existingForScope = existingDefaultsByCompany[company.ID];
                }
                foreach (var value in row.Values ?? new Dictionary<string, decimal?>())
                {
                    if (!value.Value.HasValue) continue;
                    if (value.Value.Value < 0) { errors.Add($"Dòng {row.ExcelRow}, {value.Key}: số tiền không được âm."); continue; }
                    var categoryKey = Normalize(value.Key);
                    CategoryHRMLuongvaPhucap? category = null;
                    var isContractAttendance = categoryKey == Normalize("Chuyên cần (HĐLĐ)");
                    var isActualAttendance = categoryKey == Normalize("Chuyên cần (A)");
                    if (isContractAttendance || isActualAttendance)
                    {
                        var requiredCode = isContractAttendance ? "CONTRACT" : "ACTUAL";
                        category = categoryCache[company.ID]
                            .FirstOrDefault(c => Normalize(c.Name) == Normalize("Chuyên cần") && Normalize(c.Code) == Normalize(requiredCode));
                    }
                    else
                    {
                        var categoriesForCompany = categoryCache[company.ID];
                        var categoryCandidates = ResolveImportCategoryCandidates(categoryKey, categoriesForCompany);
                        if (categoryCandidates.Count == 1) category = categoryCandidates[0];
                    }

                    if (category == null)
                    {
                        var availableCategories = categoryCache[company.ID]
                            .Where(item => !string.IsNullOrWhiteSpace(item.Name))
                            .Select(item => $"{item.Name} [{item.Code}]")
                            .OrderBy(name => name, StringComparer.OrdinalIgnoreCase);
                        errors.Add($"Dòng {row.ExcelRow}: không tìm thấy danh mục '{value.Key}' cho công ty '{company.Name}'. Danh mục đang cấu hình: {string.Join(", ", availableCategories)}.");
                        continue;
                    }
                    var existing = existingForScope.FirstOrDefault(item => Normalize(item.MembershipCode) == employeeKey && item.CategoryHRMLuongvaPhucapID == category.ID);
                    previewResult.Add(new HRMMembershipLuongVaPhuCap
                    {
                        ID = existing?.ID ?? 0,
                        CompanyID = company.ID,
                        CompanyName = company.Name,
                        MembershipCode = employee.UserName,
                        MembershipName = employee.Name,
                        Date = date,
                        CategoryHRMLuongvaPhucapID = category.ID,
                        CategoryHRMLuongvaPhucapName = category.Name,
                        CategoryHRMLuongvaPhucapPrice = value.Value,
                        Active = true
                    });
                }
            }
            result.List = previewResult;
            result.Count = previewResult.Count;
            result.Note = System.Text.Json.JsonSerializer.Serialize(new { ValidRowCount = rows.Count - duplicateRows.Count, CreateCount = previewResult.Count(item => item.ID == 0), UpdateCount = previewResult.Count(item => item.ID > 0), Errors = errors });
            result.Message = errors.Count == 0 ? "Preview hợp lệ." : "Dữ liệu có lỗi, vui lòng kiểm tra.";
            result.StatusCode = errors.Count == 0 ? 200 : 400;
            return result;
        }

        public async Task<BaseResult<HRMMembershipLuongVaPhuCap>> SaveAndUploadExcelFileAsync(BaseParameter<HRMMembershipLuongVaPhuCap> parameter)
        {
            var userID = parameter.MembershipID ?? 0;
            var result = await ValidateImportAsync(parameter);
            if (result.StatusCode != 200) return result;
            var transaction = await _repository.BeginTransactionAsync();
            try
            {
                var records = result.List ?? new List<HRMMembershipLuongVaPhuCap>();
                var creator = await _repository.GetMembershipByIDAsync(userID);
                if (creator == null)
                {
                    await transaction.RollbackAsync();
                    result.StatusCode = 400;
                    result.Message = "Không tìm thấy thông tin người thực hiện import.";
                    return result;
                }
                foreach (var model in records)
                {
                    model.UpdateUserID = userID;
                    model.UpdateUserCode = creator.UserName;
                    model.UpdateUserName = creator.Name;
                    if (model.ID <= 0)
                    {
                        model.CreateUserID = userID;
                        model.CreateUserCode = creator.UserName;
                        model.CreateUserName = creator.Name;
                    }
                }

                var recordsToUpdate = records.Where(model => model.ID > 0).ToList();
                var recordsToInsert = records.Where(model => model.ID <= 0).ToList();
                var updatedCount = recordsToUpdate.Count == 0
                    ? 0
                    : await _repository.UpdateRangeAsync(recordsToUpdate);
                var insertedCount = recordsToInsert.Count == 0
                    ? 0
                    : await _repository.AddRangeAsync(recordsToInsert);
                var savedCount = updatedCount + insertedCount;

                if (savedCount != records.Count)
                {
                    throw new InvalidOperationException(
                        $"Chỉ lưu được {savedCount} trên tổng số {records.Count} khoản lương và phụ cấp.");
                }

                await transaction.CommitAsync();
                result.Count = savedCount;
                result.Message = $"Import thành công {savedCount} khoản lương và phụ cấp vào bảng HRMMembershipLuongVaPhuCap.";
                return result;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
            finally { await transaction.DisposeAsync(); }
        }

        public Task<Membership?> GetCurrentMembershipAsync(long membershipID) => _repository.GetMembershipByIDAsync(membershipID);

        public async Task<BaseResult<Membership>> GetSalarySlipEmployeesAsync(
            BaseParameter<HRMMembershipLuongVaPhuCap> parameter, long currentUserID)
        {
            var result = new BaseResult<Membership> { List = new List<Membership>() };
            if (parameter?.CompanyID is null or <= 0 || currentUserID <= 0 ||
                parameter.Date is null || parameter.Date.Value.Year is < 2000 or > 2100 ||
                parameter.Date.Value.Month is < 1 or > 12 ||
                !await _repository.UserCanAccessCompanyAsync(currentUserID, parameter.CompanyID))
            {
                result.StatusCode = 403;
                result.Message = "Bạn không có quyền truy cập công ty này.";
                return result;
            }

            var pageIndex = Math.Max(0, parameter.PageIndex ?? parameter.Page ?? 0);
            var pageSize = Math.Clamp(parameter.PageSize ?? 20, 1, 100);
            var pagedMemberships = await _repository.GetActiveMembershipsByCompanyAsync(
                parameter.CompanyID, parameter.IsOffice, parameter.SearchString, pageIndex, pageSize);
            result.List = pagedMemberships.Items;
            result.PageIndex = pageIndex;
            result.PageSize = pageSize;
            result.TotalCount = result.Count = pagedMemberships.TotalCount;
            return result;
        }

        public async Task<string?> GetSalarySlipForEmployeeAsync(
            BaseParameter<HRMMembershipLuongVaPhuCap> parameter, long currentUserID, string webRootPath)
        {
            if (parameter?.CompanyID is null or <= 0 || string.IsNullOrWhiteSpace(parameter.SearchString) ||
                currentUserID <= 0 || parameter.Date is null ||
                !await _repository.UserCanAccessCompanyAsync(currentUserID, parameter.CompanyID)) return null;

            parameter.MembershipID = currentUserID;
            return await GetMembershipByCodeAndCompanyAsync(parameter, webRootPath);
        }

        public async Task<string?> GetMembershipByCodeAndCompanyAsync(BaseParameter<HRMMembershipLuongVaPhuCap> parameter, string webRootPath)
        {
            var membershipCode = parameter?.SearchString;
            var companyID = parameter?.CompanyID;
            var year = parameter?.Date?.Year ?? 0;
            var month = parameter?.Date?.Month ?? 0;
            var currentUserID = parameter?.MembershipID;
            if (string.IsNullOrWhiteSpace(membershipCode) || companyID is null or <= 0 || year is < 2000 or > 2100 || month is < 1 or > 12)
                return null;
            if (!await _repository.UserCanAccessCompanyAsync(currentUserID, companyID)) return null;

            var membership = await _repository.GetMembershipByCodeAndCompanyAsync(membershipCode.Trim(), companyID);
            if (membership == null) return null;

            var date = new DateTime(year, month, 1);
            var monthEnd = date.AddMonths(1).AddDays(-1);
            if (membership.NgayVaoLam.HasValue && membership.NgayVaoLam.Value.Date > monthEnd)
                return null;
            var categories = await _repository.GetCategoriesByCompanyAsync(companyID);
            var records = await _repository.GetByMemberShipCodeAndDate(companyID, membership.UserName ?? membershipCode.Trim(), date);
            var defaultRecords = await _repository.GetDefaultByMemberShipCodeAsync(companyID, membership.UserName ?? membershipCode.Trim());
            var recordByCategory = defaultRecords.Concat(records)
                .GroupBy(item => item.CategoryHRMLuongvaPhucapID)
                .ToDictionary(group => group.Key ?? 0, group => group.OrderByDescending(item => item.Date.HasValue).ThenByDescending(item => item.ID).First());

            var contractCategories = categories.Where(category => Normalize(category.Code) == "CONTRACT").OrderBy(category => category.SortOrder).ToList();
            var actualCategories = categories.Where(category => Normalize(category.Code) == "ACTUAL").OrderBy(category => category.SortOrder).ToList();
            var deductionCategories = categories.Where(category => Normalize(category.Code) == "DEDUCTION").OrderBy(category => category.SortOrder).ToList();
            var actualTotal = Sum(actualCategories, recordByCategory);
            var attendanceResult = await _attendanceService.GetByCompanyID_CategoryHRMPhongBanID_MonthAsyncToList(
                new BaseParameter<HRMChamCongTongHop>
                {
                    CompanyID = companyID,
                    SearchString = membership.UserName,
                    Month = month,
                    Year = year
                });
            var monthlyAttendance = attendanceResult.List?
                .Where(row => row.Date.HasValue
                    && row.Date.Value.Year == year
                    && row.Date.Value.Month == month
                    && row.Date.Value.Date <= DateTime.Today
                    && string.Equals(row.MembershipCode?.Trim(), membership.UserName?.Trim(), StringComparison.OrdinalIgnoreCase))
                .ToList() ?? new List<HRMChamCongTongHop>();
            var monthlyWorkdays = monthlyAttendance
                .Where(row => row.LeaveStatus == "Nghỉ phép đã duyệt"
                    || row.Status == "Nghỉ phép đã duyệt"
                    || row.Status == "Nghỉ phép đã duyệt + Có chấm công"
                    || (!string.IsNullOrWhiteSpace(row.Status)
                        && row.Status.Trim() != "Nghỉ làm"
                        && row.Status.Trim() != "Chưa cập nhật"))
                .Select(row => row.Date!.Value.Date)
                .Distinct()
                .Count();
            var monthlyOvertime = new Dictionary<int, decimal>
            {
                [150] = monthlyAttendance.Sum(row => row.OvertimeHour150),
                [185] = monthlyAttendance.Sum(row => row.OvertimeHour185),
                [200] = monthlyAttendance.Sum(row => row.OvertimeHour200),
                [210] = monthlyAttendance.Sum(row => row.OvertimeHour210),
                [270] = monthlyAttendance.Sum(row => row.OvertimeHour270),
                [300] = monthlyAttendance.Sum(row => row.OvertimeHour300)
            };
            var basicSalaryCategory = contractCategories.FirstOrDefault(category => Normalize(category.Name) == Normalize("Lương cơ bản"));
            var basicSalary = basicSalaryCategory != null && recordByCategory.TryGetValue(basicSalaryCategory.ID, out var basicSalaryRecord)
                ? basicSalaryRecord.CategoryHRMLuongvaPhucapPrice ?? 0
                : 0;
            var contractTotalCategory = contractCategories.FirstOrDefault(category =>
                Normalize(category.Name) == Normalize("Lương tính TC và BHXH"));
            var contractTotal = contractTotalCategory != null &&
                recordByCategory.TryGetValue(contractTotalCategory.ID, out var contractTotalRecord)
                    ? contractTotalRecord.CategoryHRMLuongvaPhucapPrice ?? 0
                    : 0;
            var monthlyOvertimeAmounts = monthlyOvertime.ToDictionary(
                item => item.Key,
                item => basicSalary / (StandardMonthlyWorkdays * StandardMonthlyWorkdays) * item.Value);
            foreach (var overtimeCategory in actualCategories)
            {
                var overtimeRate = GetOvertimeRate(overtimeCategory.Name);
                if (!overtimeRate.HasValue) continue;
                recordByCategory.TryGetValue(overtimeCategory.ID, out var overtimeRecord);
                actualTotal += monthlyOvertimeAmounts[overtimeRate.Value]
                    - (overtimeRecord?.CategoryHRMLuongvaPhucapPrice ?? 0);
            }
            foreach (var insurance in new[]
            {
                (Name: "BHXH 8%", Rate: 0.08m),
                (Name: "BHYT 1.5%", Rate: 0.015m),
                (Name: "BHTN 1%", Rate: 0.01m)
            })
            {
                var category = deductionCategories.FirstOrDefault(item => Normalize(item.Name) == Normalize(insurance.Name));
                if (category == null) continue;
                var amount = Math.Round(basicSalary * insurance.Rate, 0, MidpointRounding.AwayFromZero);
                if (recordByCategory.TryGetValue(category.ID, out var savedDeduction))
                    savedDeduction.CategoryHRMLuongvaPhucapPrice = amount;
                else
                    recordByCategory[category.ID] = new HRMMembershipLuongVaPhuCap
                    {
                        CategoryHRMLuongvaPhucapID = category.ID,
                        CategoryHRMLuongvaPhucapName = category.Name,
                        CategoryHRMLuongvaPhucapPrice = amount
                    };
            }
            var deductionTotal = Sum(deductionCategories, recordByCategory);
            var workdayCategory = actualCategories.FirstOrDefault(category => Normalize(category.Name) == Normalize("Lương theo ngày công"));
            if (workdayCategory != null)
            {
                recordByCategory.TryGetValue(workdayCategory.ID, out var workdayRecord);
                var workdayQuantity = workdayRecord?.CategoryHRMLuongvaPhucapQuantity ?? monthlyWorkdays;
                var storedWorkdayAmount = workdayRecord?.CategoryHRMLuongvaPhucapPrice ?? 0;
                var proratedSalary = Math.Round(basicSalary / StandardMonthlyWorkdays * workdayQuantity, 0, MidpointRounding.AwayFromZero);
                actualTotal = actualTotal - storedWorkdayAmount + proratedSalary;
            }

            var logoPath = Path.Combine(webRootPath, "Image", "logo.png");
            var logo = File.Exists(logoPath) ? Convert.ToBase64String(await File.ReadAllBytesAsync(logoPath)) : string.Empty;
            var logoDataUri = logo.Length > 0 ? $"data:image/png;base64,{logo}" : string.Empty;
            var slipTitle = $"BẢNG LƯƠNG THÁNG {month:00}.{year}";
            var monthLabel = $"{month:00}/{year}";
            var currentDate = DateTime.Today;
            var isFutureMonth = year > currentDate.Year || (year == currentDate.Year && month > currentDate.Month);
            var netTotal = isFutureMonth ? 0 : actualTotal - deductionTotal;
            var companyName = records.FirstOrDefault()?.CompanyName ?? string.Empty;
            if (string.Equals(companyName.Trim(), "DJG", StringComparison.OrdinalIgnoreCase))
                companyName = "Dongjin Global Co., Ltd";
            var templatePath = Path.Combine(webRootPath, "HTML", "SalarySlip.html");
            if (!File.Exists(templatePath)) throw new FileNotFoundException("Không tìm thấy template phiếu lương.", templatePath);
            var html = await File.ReadAllTextAsync(templatePath);

            html = html.Replace("{{LOGO_DATA_URI}}", logoDataUri)
                .Replace("{{SLIP_TITLE}}", EncodeHtml(slipTitle))
                .Replace("{{COMPANY_NAME}}", EncodeHtml(companyName))
                .Replace("{{EMPLOYEE_NAME}}", EncodeHtml(membership.Name ?? ""))
                .Replace("{{EMPLOYEE_EMAIL}}", EncodeHtml(membership.Email ?? ""))
                .Replace("{{EMPLOYEE_CODE}}", EncodeHtml(membership.UserName ?? membershipCode))
                .Replace("{{START_DATE}}", EncodeHtml(membership.NgayVaoLam?.ToString("dd/MM/yyyy", CultureInfo.GetCultureInfo("vi-VN")) ?? ""))
                .Replace("{{MONTH_LABEL}}", EncodeHtml(monthLabel))
                .Replace("{{DEPARTMENT_NAME}}", EncodeHtml(membership.CategoryHRMPhongBanName ?? ""))
                .Replace("{{POSITION_NAME}}", EncodeHtml(membership.CategoryHRMChucDanhName ?? ""))
                .Replace("{{CONTRACT_ROWS}}", BuildSectionRows("Thu nhập theo HĐLĐ", contractCategories, recordByCategory))
                .Replace("{{ACTUAL_ROWS}}", BuildActualRows(actualCategories, recordByCategory, monthlyWorkdays, basicSalary, monthlyOvertime, monthlyOvertimeAmounts))
                .Replace("{{DEDUCTION_ROWS}}", BuildSectionRows("Khấu trừ (B)", deductionCategories, recordByCategory))
                .Replace("{{BASIC_SALARY_SOCIAL_INSURANCE}}", FormatAmount(contractTotal))
                .Replace("{{CONTRACT_TOTAL}}", FormatAmount(contractTotal))
                .Replace("{{ACTUAL_TOTAL}}", FormatAmount(actualTotal))
                .Replace("{{DEDUCTION_TOTAL}}", FormatAmount(deductionTotal))
                .Replace("{{NET_TOTAL}}", FormatAmount(netTotal));
            return html;
        }

        private static decimal Sum(List<CategoryHRMLuongvaPhucap> categories, Dictionary<long, HRMMembershipLuongVaPhuCap> records)
        {
            return categories.Sum(category => records.TryGetValue(category.ID, out var record) ? record.CategoryHRMLuongvaPhucapPrice ?? 0 : 0);
        }

        private static string BuildActualRows(
            List<CategoryHRMLuongvaPhucap> categories,
            Dictionary<long, HRMMembershipLuongVaPhuCap> records,
            decimal monthlyWorkdays,
            decimal basicSalary,
            IReadOnlyDictionary<int, decimal> monthlyOvertime,
            IReadOnlyDictionary<int, decimal> monthlyOvertimeAmounts)
        {
            var html = new StringBuilder();
            foreach (var category in categories)
            {
                var hasRecord = records.TryGetValue(category.ID, out var record);
                decimal? amount = hasRecord ? record!.CategoryHRMLuongvaPhucapPrice : null;
                var isWorkdaySalary = Normalize(category.Name) == Normalize("Lương theo ngày công");
                var overtimeRate = GetOvertimeRate(category.Name);
                var quantity = isWorkdaySalary
                    ? record?.CategoryHRMLuongvaPhucapQuantity ?? monthlyWorkdays
                    : overtimeRate.HasValue
                        ? monthlyOvertime.GetValueOrDefault(overtimeRate.Value)
                        : GetActualQuantity(category.Name);
                if (isWorkdaySalary)
                {
                    amount = Math.Round(basicSalary / StandardMonthlyWorkdays * quantity!.Value, 0, MidpointRounding.AwayFromZero);
                }
                else if (overtimeRate.HasValue)
                {
                    amount = monthlyOvertimeAmounts.GetValueOrDefault(overtimeRate.Value);
                }
                var isOtherDeduction = Normalize(category.Name).StartsWith(Normalize("Chi khác"), StringComparison.Ordinal);
                html.Append(isOtherDeduction ? "<tr class=\"other-deduction-row\"><td colspan=\"2\">" : "<tr><td>");
                html.Append(EncodeHtml(category.Name ?? string.Empty));
                html.Append("</td>");
                if (!isOtherDeduction)
                {
                    html.Append("<td class=\"quantity\">");
                    if (quantity.HasValue) html.Append(FormatQuantity(quantity.Value));
                    html.Append("</td>");
                }
                html.Append("<td class=\"amount\">");
                if (amount.HasValue) html.Append(FormatAmount(amount.Value));
                html.Append("</td></tr>");
            }
            return html.ToString();
        }

        private static int? GetOvertimeRate(string? categoryName)
        {
            var normalizedName = Normalize(categoryName);
            if (normalizedName.Contains("TC THƯỜNG")) return 150;
            if (normalizedName.Contains("TC SAU 4H")) return 185;
            if (normalizedName.Contains("TC ĐÊM CN")) return 270;
            if (normalizedName.Contains("TC ĐÊM")) return 210;
            if (normalizedName.Contains("TC CN")) return 200;
            if (normalizedName.Contains("TĂNG CA LỄ")) return 300;
            return null;
        }

        private static decimal? GetActualQuantity(string? categoryName)
        {
            return GetOvertimeRate(categoryName).HasValue ? 0m : null;
        }

        private static string BuildSectionRows(string title, List<CategoryHRMLuongvaPhucap> categories, Dictionary<long, HRMMembershipLuongVaPhuCap> records)
        {
            var html = new StringBuilder();
            html.Append("<tr class=\"section\"><td colspan=\"2\">");
            html.Append(EncodeHtml(title));
            html.Append("</td></tr>");
            foreach (var category in categories)
            {
                var amount = records.TryGetValue(category.ID, out var record) ? record.CategoryHRMLuongvaPhucapPrice ?? 0 : 0;
                html.Append("<tr><td>");
                html.Append(EncodeHtml(category.Name ?? string.Empty));
                html.Append("</td><td class=\"amount\">");
                html.Append(FormatAmount(amount));
                html.Append("</td></tr>");
            }
            return html.ToString();
        }

        private static List<CategoryHRMLuongvaPhucap> ResolveImportCategoryCandidates(
            string headerKey,
            List<CategoryHRMLuongvaPhucap> categories)
        {
            var exact = categories.Where(category => Normalize(category.Name) == headerKey).ToList();
            if (exact.Count > 0) return exact;

            var categoryPrefix = headerKey switch
            {
                "BHXH" or "BHXH 8%" => "BHXH",
                "BHYT" or "BHYT 1.5%" or "BHYT 1...5%" => "BHYT",
                "BHTN" or "BHTN 1%" => "BHTN",
                _ when headerKey.StartsWith(Normalize("Chi khác"), StringComparison.Ordinal) => "Chi khác",
                _ => null
            };

            return categoryPrefix == null
                ? new List<CategoryHRMLuongvaPhucap>()
                : categories.Where(category => Normalize(category.Name).StartsWith(
                    Normalize(categoryPrefix), StringComparison.Ordinal)).ToList();
        }

        private static string EncodeHtml(string value) => HtmlEncoder.Default.Encode(value);

        private static string FormatAmount(decimal amount) => amount.ToString("N0", CultureInfo.GetCultureInfo("vi-VN"));

        private static string FormatQuantity(decimal quantity) => quantity.ToString("0.##", CultureInfo.GetCultureInfo("vi-VN"));

        private static List<SalaryImportRow>? ParseImportRows(BaseParameter<HRMMembershipLuongVaPhuCap>? parameter)
        {
            if (string.IsNullOrWhiteSpace(parameter?.BaseModel?.Description)) return null;
            return System.Text.Json.JsonSerializer.Deserialize<List<SalaryImportRow>>(
                parameter.BaseModel.Description,
                new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }

        private static string Normalize(string? value) => (value ?? string.Empty).Trim().ToUpperInvariant();
    }
}
