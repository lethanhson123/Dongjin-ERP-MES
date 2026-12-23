namespace RDService.Implement
{
    public class AnnualLeaveBalanceHistoryService : IAnnualLeaveBalanceHistoryService
    {
        private const int QueryChunkSize = 500;
        private readonly IAnnualLeaveBalanceHistoryRepository _historyRepository;
        private readonly IMembershipRepository _membershipRepository;
        private readonly IHrmDepartmentDisplayService _hrmDepartmentDisplayService;

        public AnnualLeaveBalanceHistoryService(
            IAnnualLeaveBalanceHistoryRepository historyRepository,
            IMembershipRepository membershipRepository,
            IHrmDepartmentDisplayService hrmDepartmentDisplayService)
        {
            _historyRepository = historyRepository;
            _membershipRepository = membershipRepository;
            _hrmDepartmentDisplayService = hrmDepartmentDisplayService;
        }

        public async Task<List<AnnualLeaveDepartmentOptionDto>> GetDepartmentOptionsAsync(AnnualLeaveBalanceHistoryFilter filter)
        {
            if (filter.CompanyID <= 0)
            {
                return new List<AnnualLeaveDepartmentOptionDto>();
            }
            if (filter.FromDate.HasValue && filter.ToDate.HasValue
                && filter.FromDate.Value.Date > filter.ToDate.Value.Date)
            {
                return new List<AnnualLeaveDepartmentOptionDto>();
            }

            var employeeDepartments = await BuildEmployeeScopeQuery(filter, includeColumnFilters: false)
                .Where(membership => membership.CategoryHRMPhongBanID > 0)
                .Select(membership => new
                {
                    membership.UserName,
                    DepartmentId = membership.CategoryHRMPhongBanID!.Value,
                    DepartmentName = membership.CategoryHRMPhongBanName ?? string.Empty
                })
                .ToListAsync();
            var employeeCodes = employeeDepartments
                .Where(item => !string.IsNullOrWhiteSpace(item.UserName))
                .Select(item => item.UserName!)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
            var employeeCodesWithHistory = await _historyRepository
                .GetEmployeeCodesWithHistoryAsync(employeeCodes, filter.CompanyID, filter.FromDate, filter.ToDate);

            var options = employeeDepartments
                .Where(item => !string.IsNullOrWhiteSpace(item.UserName)
                    && employeeCodesWithHistory.Contains(item.UserName!, StringComparer.OrdinalIgnoreCase))
                .GroupBy(item => item.DepartmentId)
                .Select(group => new AnnualLeaveDepartmentOptionDto
                {
                    Id = group.Key,
                    Name = group.First().DepartmentName
                })
                .OrderBy(option => option.Name)
                .ToList();
            await ApplyLocalizedDepartmentOptionsAsync(options, filter.Language);
            return options;
        }

        public async Task<BaseResult<AnnualLeaveBalanceHistoryEmployeeOptionDto>> GetEmployeeOptionsAsync(
            AnnualLeaveBalanceHistoryEmployeeOptionsFilter filter)
        {
            var result = new BaseResult<AnnualLeaveBalanceHistoryEmployeeOptionDto>();
            if (filter.CompanyID <= 0)
            {
                return result;
            }
            if (filter.FromDate.HasValue && filter.ToDate.HasValue
                && filter.FromDate.Value.Date > filter.ToDate.Value.Date)
            {
                throw new ArgumentException("Ngày bắt đầu không được lớn hơn ngày kết thúc.");
            }

            var employeeQuery = BuildEmployeeScopeQuery(filter, includeColumnFilters: false)
                .Where(employee => employee.UserName != null && employee.UserName != string.Empty);
            var departmentIds = filter.GetEffectiveDepartmentIds();
            if (departmentIds.Count > 0)
            {
                employeeQuery = employeeQuery.Where(employee =>
                    employee.CategoryHRMPhongBanID.HasValue
                    && departmentIds.Contains(employee.CategoryHRMPhongBanID.Value));
            }
            var canonicalMemberships = employeeQuery
                .GroupBy(employee => employee.UserName!)
                .Select(group => new { EmployeeCode = group.Key, MembershipId = group.Min(employee => employee.ID) });
            var optionsQuery =
                from employee in employeeQuery
                join canonicalMembership in canonicalMemberships
                    on new { EmployeeCode = employee.UserName!, employee.ID }
                    equals new { canonicalMembership.EmployeeCode, ID = canonicalMembership.MembershipId }
                select new AnnualLeaveBalanceHistoryEmployeeOptionDto
                {
                    EmployeeCode = employee.UserName!,
                    EmployeeName = employee.Name
                };
            var searchText = filter.EmployeeSearchString?.Trim();
            if (!string.IsNullOrEmpty(searchText))
            {
                optionsQuery = optionsQuery.Where(option =>
                    option.EmployeeCode.Contains(searchText)
                    || (option.EmployeeName != null && option.EmployeeName.Contains(searchText)));
            }
            var candidates = await optionsQuery.ToListAsync();
            var employeeCodesWithHistory = await _historyRepository.GetEmployeeCodesWithHistoryAsync(
                candidates.Select(option => option.EmployeeCode).ToList(),
                filter.CompanyID,
                filter.FromDate,
                filter.ToDate);
            var matchingCodes = employeeCodesWithHistory.ToHashSet(StringComparer.OrdinalIgnoreCase);
            var options = candidates.Where(option => matchingCodes.Contains(option.EmployeeCode))
                .OrderBy(option => option.EmployeeCode).ToList();
            var pageSize = filter.PageSize <= 0 ? 20 : Math.Min(filter.PageSize, 100);
            var pageOffset = (int)Math.Min((long)Math.Max(0, filter.PageIndex) * pageSize, int.MaxValue);
            result.Count = options.Count;
            result.List = options.Skip(pageOffset).Take(pageSize).ToList();
            return result;
        }

        private async Task ApplyLocalizedDepartmentOptionsAsync(
            List<AnnualLeaveDepartmentOptionDto> options,
            string? language)
        {
            if (options.Count == 0)
            {
                return;
            }

            var namesById = await _hrmDepartmentDisplayService
                .GetHrmNamesByIdsAsync(options.Select(option => option.Id));
            foreach (var option in options)
            {
                namesById.TryGetValue(option.Id ?? 0, out var names);
                option.LocalizedName = _hrmDepartmentDisplayService.ResolveDisplayName(
                    names, language, option.Name);
            }
        }

        private async Task ApplyLocalizedDepartmentNamesAsync(
            List<AnnualLeaveBalanceHistoryDto> rows,
            string? language)
        {
            if (rows.Count == 0)
            {
                return;
            }

            var namesById = await _hrmDepartmentDisplayService
                .GetHrmNamesByIdsAsync(rows.Select(row => row.DepartmentId));
            foreach (var row in rows)
            {
                namesById.TryGetValue(row.DepartmentId ?? 0, out var names);
                row.LocalizedDepartmentName = _hrmDepartmentDisplayService.ResolveDisplayName(
                    names, language, row.DepartmentName);
            }
        }

        public async Task<BaseResult<AnnualLeaveBalanceHistoryDto>> GetPagedListAsync(
            AnnualLeaveBalanceHistoryFilter filter)
        {
            var result = new BaseResult<AnnualLeaveBalanceHistoryDto>();
            List<AnnualLeaveBalanceHistoryDto>? historyRows;
            try
            {
                historyRows = await GetFilteredHistoryRowsAsync(filter, useRequestedSort: true);
            }
            catch (DuplicateMembershipCodeException exception)
            {
                result.StatusCode = 409;
                result.Message = exception.Message;
                return result;
            }

            if (historyRows == null)
            {
                result.StatusCode = 400;
                result.Message = "Ngày bắt đầu không được lớn hơn ngày kết thúc.";
                return result;
            }

            result.Count = historyRows.Count;
            var pageIndex = Math.Max(0, filter.PageIndex);
            var pageSize = Math.Clamp(filter.PageSize, 1, 100);
            result.List = historyRows.Skip(pageIndex * pageSize).Take(pageSize).ToList();
            return result;
        }

        public async Task<AnnualLeaveBalanceFileDto> ExportExcelAsync(
            AnnualLeaveBalanceHistoryFilter filter)
        {
            var historyRows = await GetFilteredHistoryRowsAsync(filter, useRequestedSort: false);
            if (historyRows == null)
            {
                throw new ArgumentException("Ngày bắt đầu không được lớn hơn ngày kết thúc.");
            }

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Annual Leave History");
            worksheet.Cells[1, 1].Value = "Employee Code";
            worksheet.Cells[1, 2].Value = "Employee Name";
            worksheet.Cells[1, 3].Value = "Department";
            worksheet.Cells[1, 4].Value = "Change Type";
            worksheet.Cells[1, 5].Value = "Old Balance";
            worksheet.Cells[1, 6].Value = "Change Amount";
            worksheet.Cells[1, 7].Value = "New Balance";
            worksheet.Cells[1, 8].Value = "Reason";
            worksheet.Cells[1, 9].Value = "Date/Time";
            worksheet.Cells[1, 10].Value = "Changed By";

            for (var index = 0; index < historyRows.Count; index++)
            {
                var history = historyRows[index];
                worksheet.Cells[index + 2, 1].Value = history.EmployeeCode;
                worksheet.Cells[index + 2, 2].Value = history.EmployeeName;
                worksheet.Cells[index + 2, 3].Value = history.LocalizedDepartmentName;
                worksheet.Cells[index + 2, 4].Value = history.ChangeType;
                worksheet.Cells[index + 2, 5].Value = history.OldBalance;
                worksheet.Cells[index + 2, 6].Value = history.ChangeAmount;
                worksheet.Cells[index + 2, 7].Value = history.NewBalance;
                worksheet.Cells[index + 2, 8].Value = history.Reason;
                worksheet.Cells[index + 2, 9].Value = history.CreatedDate;
                worksheet.Cells[index + 2, 10].Value = history.CreatedBy;
            }

            if (worksheet.Dimension != null)
            {
                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
            }
            if (historyRows.Count > 0)
            {
                worksheet.Cells[2, 5, historyRows.Count + 1, 7].Style.Numberformat.Format = "0.00";
                worksheet.Cells[2, 9, historyRows.Count + 1, 9].Style.Numberformat.Format = "dd/MM/yyyy HH:mm";
            }

            return new AnnualLeaveBalanceFileDto
            {
                Content = package.GetAsByteArray(),
                FileName = $"AnnualLeaveBalanceHistory_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
            };
        }

        private async Task<List<AnnualLeaveBalanceHistoryDto>?> GetFilteredHistoryRowsAsync(
            AnnualLeaveBalanceHistoryFilter filter,
            bool useRequestedSort)
        {
            if (filter.FromDate.HasValue && filter.ToDate.HasValue
                && filter.FromDate.Value.Date > filter.ToDate.Value.Date)
            {
                return null;
            }

            var employees = await BuildEmployeeScopeQuery(filter)
                .Where(employee => employee.UserName != null)
                .ToListAsync();
            var duplicateCodeGroups = employees
                .GroupBy(employee => employee.UserName!, StringComparer.OrdinalIgnoreCase)
                .Where(group => group.Count() > 1)
                .ToList();
            if (duplicateCodeGroups.Count > 0)
            {
                var duplicateCodeDetails = string.Join(Environment.NewLine, duplicateCodeGroups.Select(group =>
                    $"{group.Key} (Membership ID: {string.Join(", ", group.Select(employee => employee.ID).OrderBy(id => id))})"));
                throw new DuplicateMembershipCodeException(
                    $"Không thể tải lịch sử vì mã nhân viên bị trùng trong Membership: {duplicateCodeDetails}.");
            }

            var employeeCodes = employees
                .Select(employee => employee.UserName!)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
            var changeTypes = (filter.ChangeTypes ?? new List<string>())
                .Where(changeType => !string.IsNullOrWhiteSpace(changeType))
                .Select(changeType => changeType.Trim())
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
            var histories = new List<AnnualLeaveBalanceHistory>();
            foreach (var employeeCodeChunk in employeeCodes.Chunk(QueryChunkSize))
            {
                var historyChunk = await _historyRepository.GetByEmployeeCodesAndDateRangeAsync(
                    employeeCodeChunk.ToList(),
                    filter.CompanyID,
                    filter.FromDate,
                    filter.ToDate);
                histories.AddRange(changeTypes.Count == 0
                    ? historyChunk
                    : historyChunk.Where(history => history.ChangeType != null && changeTypes.Contains(history.ChangeType)));
            }

            var employeeByCode = employees.ToDictionary(
                employee => employee.UserName!,
                StringComparer.OrdinalIgnoreCase);
            var historyRows = histories.Select(history =>
            {
                employeeByCode.TryGetValue(history.EmployeeCode ?? string.Empty, out var employee);
                return new HistorySortRow(history.Id, new AnnualLeaveBalanceHistoryDto
                {
                    EmployeeCode = history.EmployeeCode ?? string.Empty,
                    EmployeeName = employee?.Name,
                    DepartmentName = employee?.CategoryHRMPhongBanName,
                    DepartmentId = employee?.CategoryHRMPhongBanID,
                    ChangeType = history.ChangeType,
                    OldBalance = history.OldBalance,
                    ChangeAmount = history.ChangeAmount,
                    NewBalance = history.NewBalance,
                    Reason = history.Reason,
                    CreatedDate = history.CreatedDate,
                    CreatedBy = history.CreatedBy
                });
            }).ToList();

            var sortedHistoryRows = SortHistoryRows(
                historyRows,
                useRequestedSort ? filter.SortBy : null,
                useRequestedSort ? filter.SortDirection : null);
            await ApplyLocalizedDepartmentNamesAsync(sortedHistoryRows, filter.Language);
            return sortedHistoryRows;
        }

        private IQueryable<Membership> BuildEmployeeScopeQuery(
            AnnualLeaveBalanceHistoryFilter filter, bool includeColumnFilters = true)
        {
            var employeeQuery = _membershipRepository.GetByCondition(employee =>
                employee.CompanyID == filter.CompanyID);
            if (includeColumnFilters)
            {
                var departmentIds = filter.GetEffectiveDepartmentIds();
                if (departmentIds.Count > 0)
                {
                    employeeQuery = employeeQuery.Where(employee =>
                        employee.CategoryHRMPhongBanID.HasValue
                        && departmentIds.Contains(employee.CategoryHRMPhongBanID.Value));
                }
                var employeeCodes = filter.GetNormalizedEmployeeCodes();
                if (employeeCodes.Count > 0)
                {
                    employeeQuery = employeeQuery.Where(employee =>
                        employee.UserName != null && employeeCodes.Contains(employee.UserName));
                }
            }
            if (filter.IsOffice.HasValue)
            {
                employeeQuery = employeeQuery.Where(employee => filter.IsOffice.Value
                    ? employee.IsOffice == true
                    : employee.IsOffice == false || employee.IsOffice == null);
            }
            var searchText = filter.SearchString?.Trim();
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                employeeQuery = employeeQuery.Where(employee =>
                    (employee.UserName != null && employee.UserName.Contains(searchText))
                    || (employee.Name != null && employee.Name.Contains(searchText)));
            }
            return employeeQuery;
        }

        private static List<AnnualLeaveBalanceHistoryDto> SortHistoryRows(
            List<HistorySortRow> historyRows,
            string? sortBy,
            string? sortDirection)
        {
            var sortKey = sortBy?.ToLowerInvariant();
            var descending = string.IsNullOrEmpty(sortKey)
                || string.Equals(sortDirection, "desc", StringComparison.OrdinalIgnoreCase);

            IOrderedEnumerable<HistorySortRow> orderedRows = sortKey switch
            {
                "employeecode" => descending
                    ? historyRows.OrderByDescending(row => row.History.EmployeeCode)
                    : historyRows.OrderBy(row => row.History.EmployeeCode),
                "employeename" => descending
                    ? historyRows.OrderByDescending(row => row.History.EmployeeName)
                    : historyRows.OrderBy(row => row.History.EmployeeName),
                "departmentname" => descending
                    ? historyRows.OrderByDescending(row => row.History.DepartmentName)
                    : historyRows.OrderBy(row => row.History.DepartmentName),
                "changetype" => descending
                    ? historyRows.OrderByDescending(row => row.History.ChangeType)
                    : historyRows.OrderBy(row => row.History.ChangeType),
                "oldbalance" => descending
                    ? historyRows.OrderByDescending(row => row.History.OldBalance)
                    : historyRows.OrderBy(row => row.History.OldBalance),
                "changeamount" => descending
                    ? historyRows.OrderByDescending(row => row.History.ChangeAmount)
                    : historyRows.OrderBy(row => row.History.ChangeAmount),
                "newbalance" => descending
                    ? historyRows.OrderByDescending(row => row.History.NewBalance)
                    : historyRows.OrderBy(row => row.History.NewBalance),
                "reason" => descending
                    ? historyRows.OrderByDescending(row => row.History.Reason)
                    : historyRows.OrderBy(row => row.History.Reason),
                "createdby" => descending
                    ? historyRows.OrderByDescending(row => row.History.CreatedBy)
                    : historyRows.OrderBy(row => row.History.CreatedBy),
                "createddate" or null or "" => descending
                    ? historyRows.OrderByDescending(row => row.History.CreatedDate)
                    : historyRows.OrderBy(row => row.History.CreatedDate),
                _ => historyRows.OrderByDescending(row => row.History.CreatedDate)
            };

            orderedRows = orderedRows
                .ThenBy(row => row.History.EmployeeCode)
                .ThenBy(row => row.Id);

            return orderedRows.Select(row => row.History).ToList();
        }

        private sealed record HistorySortRow(int Id, AnnualLeaveBalanceHistoryDto History);

        private sealed class DuplicateMembershipCodeException : Exception
        {
            public DuplicateMembershipCodeException(string message) : base(message)
            {
            }
        }
    }
}
