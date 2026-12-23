namespace RDService.Implement
{
    public sealed class AnnualLeaveOverviewService : IAnnualLeaveOverviewService
    {
        private const int QueryChunkSize = 500;
        private readonly IAnnualLeaveRequestRepository _requestRepository;
        private readonly IAnnualLeaveBalanceRepository _balanceRepository;
        private readonly IAnnualLeaveBalanceHistoryRepository _historyRepository;
        private readonly IMembershipRepository _membershipRepository;
        private readonly IAnnualLeaveDetailsRepository _detailsRepository;
        private readonly IAnnualLeaveWorkerDetailRepository _workerDetailRepository;
        private readonly IAnnualLeaveTypeService _annualLeaveTypeService;
        private readonly IHrmDepartmentDisplayService _hrmDepartmentDisplayService;

        public AnnualLeaveOverviewService(
            IAnnualLeaveRequestRepository requestRepository,
            IAnnualLeaveBalanceRepository balanceRepository,
            IAnnualLeaveBalanceHistoryRepository historyRepository,
            IMembershipRepository membershipRepository,
            IAnnualLeaveDetailsRepository detailsRepository,
            IAnnualLeaveWorkerDetailRepository workerDetailRepository,
            IAnnualLeaveTypeService annualLeaveTypeService,
            IHrmDepartmentDisplayService hrmDepartmentDisplayService)
        {
            _requestRepository = requestRepository;
            _balanceRepository = balanceRepository;
            _historyRepository = historyRepository;
            _membershipRepository = membershipRepository;
            _detailsRepository = detailsRepository;
            _workerDetailRepository = workerDetailRepository;
            _annualLeaveTypeService = annualLeaveTypeService;
            _hrmDepartmentDisplayService = hrmDepartmentDisplayService;
        }

        public async Task<List<AnnualLeaveDepartmentOptionDto>> GetDepartmentOptionsAsync(AnnualLeaveOverviewFilter filter)
        {
            if (filter.CompanyID <= 0 || filter.Year <= 0)
            {
                return new List<AnnualLeaveDepartmentOptionDto>();
            }

            var employeeQuery = BuildEmployeeScopeQuery(
                filter,
                includeSelectedDepartment: false,
                requireDepartment: true);

            var employeeDepartments = await employeeQuery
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
            var employeeCodesWithBalance = await _balanceRepository
                .GetEmployeeCodesWithBalanceAsync(employeeCodes, filter.CompanyID, filter.Year);

            var options = employeeDepartments
                .Where(item => !string.IsNullOrWhiteSpace(item.UserName)
                    && employeeCodesWithBalance.Contains(item.UserName!, StringComparer.OrdinalIgnoreCase))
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

        public async Task<BaseResult<AnnualLeaveOverviewEmployeeOptionDto>> GetEmployeeOptionsAsync(
            AnnualLeaveOverviewEmployeeOptionsFilter filter)
        {
            var result = new BaseResult<AnnualLeaveOverviewEmployeeOptionDto>();
            if (filter.CompanyID <= 0)
            {
                return result;
            }

            var employeeQuery = BuildEmployeeScopeQuery(
                filter.CompanyID,
                filter.DepartmentIds == null ? filter.DepartmentID : null,
                filter.IsOffice,
                filter.SearchString,
                includeSelectedDepartment: true,
                requireDepartment: false)
                .Where(membership => membership.UserName != null
                    && membership.UserName != string.Empty);
            var departmentIds = filter.DepartmentIds
                ?? (filter.DepartmentID.HasValue && filter.DepartmentID.Value > 0
                    ? new List<long> { filter.DepartmentID.Value }
                    : new List<long>());
            if (departmentIds.Count > 0)
            {
                employeeQuery = employeeQuery.Where(membership =>
                    membership.CategoryHRMPhongBanID.HasValue
                    && departmentIds.Contains(membership.CategoryHRMPhongBanID.Value));
            }

            var canonicalMemberships = employeeQuery
                .GroupBy(membership => membership.UserName!)
                .Select(group => new
                {
                    EmployeeCode = group.Key,
                    MembershipId = group.Min(membership => membership.ID)
                });

            var optionsQuery =
                from membership in employeeQuery
                join canonicalMembership in canonicalMemberships
                    on new { EmployeeCode = membership.UserName!, membership.ID }
                    equals new
                    {
                        canonicalMembership.EmployeeCode,
                        ID = canonicalMembership.MembershipId
                    }
                select new AnnualLeaveOverviewEmployeeOptionDto
                {
                    EmployeeCode = membership.UserName!,
                    EmployeeName = membership.Name
                };

            var employeeSearchString = filter.EmployeeSearchString?.Trim();
            if (!string.IsNullOrEmpty(employeeSearchString))
            {
                optionsQuery = optionsQuery.Where(option =>
                    option.EmployeeCode.Contains(employeeSearchString)
                    || (option.EmployeeName != null
                        && option.EmployeeName.Contains(employeeSearchString)));
            }

            result.Count = await optionsQuery.CountAsync();
            var pageIndex = Math.Max(0, filter.PageIndex);
            var pageSize = filter.PageSize <= 0 ? 20 : Math.Min(filter.PageSize, 100);
            var pageOffset = (int)Math.Min((long)pageIndex * pageSize, int.MaxValue);
            result.List = await optionsQuery
                .OrderBy(option => option.EmployeeCode)
                .Skip(pageOffset)
                .Take(pageSize)
                .ToListAsync();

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
            List<AnnualLeaveOverviewDto> rows,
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

        public async Task<BaseResult<AnnualLeaveOverviewDto>> GetPagedListAsync(AnnualLeaveOverviewFilter filter)
        {
            var result = new BaseResult<AnnualLeaveOverviewDto>();
            if (filter.CompanyID <= 0)
            {
                return result;
            }

            if (!filter.TryNormalizeEmployeeCodes(out var employeeCodes))
            {
                result.StatusCode = 400;
                result.Message = $"Danh sách mã nhân viên không được vượt quá {AnnualLeaveOverviewFilter.MaximumEmployeeCodeCount} mã.";
                return result;
            }

            var membershipQuery = ApplyEmployeeCodeFilter(
                BuildEmployeeScopeQuery(
                    filter,
                    includeSelectedDepartment: true,
                    requireDepartment: false),
                employeeCodes);
            membershipQuery = ApplyDepartmentFilter(membershipQuery, filter.GetEffectiveDepartmentIds());

            result.Count = await membershipQuery.CountAsync();
            var pageIndex = Math.Max(0, filter.PageIndex);
            var pageSize = Math.Clamp(filter.PageSize, 1, 100);
            var sortBy = filter.SortBy?.ToLowerInvariant();
            var today = DateTime.Today;

            if (sortBy is "useddays" or "usedleavedays" or "manualadjustmentdays" or "currentbalance"
                or "openingdate" or "openingbalance" or "monthlyaccrueddays" or "seniorityleavedays")
            {
                var matchingMemberships = await membershipQuery.ToListAsync();
                var matchingEmployees = matchingMemberships.Select(membership => new AnnualLeaveOverviewDto
                {
                    MembershipId = membership.ID,
                    EmployeeCode = membership.UserName,
                    EmployeeName = membership.Name,
                    DepartmentName = membership.CategoryHRMPhongBanName,
                    DepartmentId = membership.CategoryHRMPhongBanID,
                    SeniorityLeaveDays = AnnualLeaveSeniorityAccrualCalculator.Calculate(
                        membership.NgayVaoLam, filter.Year, today).Days
                }).ToList();

                if (filter.Year > 0)
                {
                    await SetOpeningBalancesAsync(matchingEmployees, filter.CompanyID, filter.Year);
                }
                if (filter.Year > 0 && sortBy is "useddays" or "usedleavedays")
                {
                    await SetUsedLeaveDaysAsync(matchingEmployees, filter.CompanyID, filter.Year);
                }
                if (filter.Year > 0 && sortBy is "currentbalance" or "openingdate" or "openingbalance")
                {
                    await SetOpeningBalancesAsync(matchingEmployees, filter.CompanyID, filter.Year);
                }
                if (filter.Year > 0 && sortBy == "manualadjustmentdays")
                {
                    await SetManualAdjustmentDaysAsync(matchingEmployees, filter.CompanyID, filter.Year);
                }
                if (filter.Year > 0 && sortBy == "monthlyaccrueddays")
                {
                    SetMonthlyAccruedDays(matchingEmployees, filter.Year);
                }

                var isDescending = string.Equals(filter.SortDirection, "desc", StringComparison.OrdinalIgnoreCase);
                IOrderedEnumerable<AnnualLeaveOverviewDto> sortedEmployees = sortBy switch
                {
                    "manualadjustmentdays" => isDescending
                        ? matchingEmployees.OrderByDescending(employee => employee.ManualAdjustmentDays).ThenBy(employee => employee.EmployeeCode)
                        : matchingEmployees.OrderBy(employee => employee.ManualAdjustmentDays).ThenBy(employee => employee.EmployeeCode),
                    "currentbalance" => isDescending
                        ? matchingEmployees.OrderByDescending(employee => employee.CurrentBalance).ThenBy(employee => employee.EmployeeCode)
                        : matchingEmployees.OrderBy(employee => employee.CurrentBalance).ThenBy(employee => employee.EmployeeCode),
                    "openingdate" => isDescending
                        ? matchingEmployees.OrderByDescending(employee => employee.OpeningDate).ThenBy(employee => employee.EmployeeCode)
                        : matchingEmployees.OrderBy(employee => employee.OpeningDate).ThenBy(employee => employee.EmployeeCode),
                    "openingbalance" => isDescending
                        ? matchingEmployees.OrderByDescending(employee => employee.OpeningBalance).ThenBy(employee => employee.EmployeeCode)
                        : matchingEmployees.OrderBy(employee => employee.OpeningBalance).ThenBy(employee => employee.EmployeeCode),
                    "monthlyaccrueddays" => isDescending
                        ? matchingEmployees.OrderByDescending(employee => employee.MonthlyAccruedDays).ThenBy(employee => employee.EmployeeCode)
                        : matchingEmployees.OrderBy(employee => employee.MonthlyAccruedDays).ThenBy(employee => employee.EmployeeCode),
                    "seniorityleavedays" => isDescending
                        ? matchingEmployees.OrderByDescending(employee => employee.SeniorityLeaveDays).ThenBy(employee => employee.EmployeeCode)
                        : matchingEmployees.OrderBy(employee => employee.SeniorityLeaveDays).ThenBy(employee => employee.EmployeeCode),
                    _ => isDescending
                        ? matchingEmployees.OrderByDescending(employee => employee.UsedLeaveDays).ThenBy(employee => employee.EmployeeCode)
                        : matchingEmployees.OrderBy(employee => employee.UsedLeaveDays).ThenBy(employee => employee.EmployeeCode)
                };

                result.List = sortedEmployees.Skip(pageIndex * pageSize).Take(pageSize).ToList();
                await SetOpeningBalancesAsync(result.List, filter.CompanyID, filter.Year);
                SetMonthlyAccruedDays(result.List, filter.Year);
                await SetManualAdjustmentDaysAsync(result.List, filter.CompanyID, filter.Year);
                if (filter.Year > 0)
                {
                    await SetUsedLeaveDaysAsync(result.List, filter.CompanyID, filter.Year);
                }
                await ApplyLocalizedDepartmentNamesAsync(result.List, filter.Language);
                return result;
            }

            var sortDirection = string.Equals(filter.SortDirection, "desc", StringComparison.OrdinalIgnoreCase)
                ? "desc"
                : "asc";
            var orderedMembershipQuery = filter.SortBy?.ToLowerInvariant() switch
            {
                "employeename" => sortDirection == "desc"
                    ? membershipQuery.OrderByDescending(membership => membership.Name).ThenBy(membership => membership.UserName)
                    : membershipQuery.OrderBy(membership => membership.Name).ThenBy(membership => membership.UserName),
                "departmentname" => sortDirection == "desc"
                    ? membershipQuery.OrderByDescending(membership => membership.CategoryHRMPhongBanName).ThenBy(membership => membership.UserName)
                    : membershipQuery.OrderBy(membership => membership.CategoryHRMPhongBanName).ThenBy(membership => membership.UserName),
                _ => sortDirection == "desc"
                    ? membershipQuery.OrderByDescending(membership => membership.UserName)
                    : membershipQuery.OrderBy(membership => membership.UserName)
            };

            var membershipList = await orderedMembershipQuery
                .Skip(pageIndex * pageSize)
                .Take(pageSize)
                .ToListAsync();
            result.List = membershipList.Select(membership => new AnnualLeaveOverviewDto
            {
                MembershipId = membership.ID,
                EmployeeCode = membership.UserName,
                EmployeeName = membership.Name,
                DepartmentName = membership.CategoryHRMPhongBanName,
                DepartmentId = membership.CategoryHRMPhongBanID,
                SeniorityLeaveDays = AnnualLeaveSeniorityAccrualCalculator.Calculate(
                    membership.NgayVaoLam, filter.Year, today).Days
            }).ToList();

            await ApplyLocalizedDepartmentNamesAsync(result.List, filter.Language);
            if (filter.Year <= 0 || result.List.Count == 0)
            {
                return result;
            }

            await SetOpeningBalancesAsync(result.List, filter.CompanyID, filter.Year);
            SetMonthlyAccruedDays(result.List, filter.Year);
            await SetManualAdjustmentDaysAsync(result.List, filter.CompanyID, filter.Year);
            await SetUsedLeaveDaysAsync(result.List, filter.CompanyID, filter.Year);
            return result;
        }

        public async Task<AnnualLeaveBalanceFileDto> ExportExcelAsync(AnnualLeaveOverviewFilter filter)
        {
            if (filter.CompanyID <= 0)
            {
                throw new ArgumentException("Vui lòng chọn công ty trước khi xuất Excel.");
            }

            if (!filter.TryNormalizeEmployeeCodes(out var employeeCodes))
            {
                throw new ArgumentException(
                    $"Danh sách mã nhân viên không được vượt quá {AnnualLeaveOverviewFilter.MaximumEmployeeCodeCount} mã.");
            }

            var membershipQuery = ApplyEmployeeCodeFilter(
                BuildEmployeeScopeQuery(
                    filter,
                    includeSelectedDepartment: true,
                    requireDepartment: false),
                employeeCodes);
            membershipQuery = ApplyDepartmentFilter(membershipQuery, filter.GetEffectiveDepartmentIds());

            var memberships = await membershipQuery.ToListAsync();
            var today = DateTime.Today;
            var employees = memberships.Select(membership => new AnnualLeaveOverviewDto
            {
                MembershipId = membership.ID,
                EmployeeCode = membership.UserName,
                EmployeeName = membership.Name,
                DepartmentName = membership.CategoryHRMPhongBanName,
                DepartmentId = membership.CategoryHRMPhongBanID,
                SeniorityLeaveDays = AnnualLeaveSeniorityAccrualCalculator.Calculate(
                    membership.NgayVaoLam, filter.Year, today).Days
            }).ToList();

            if (filter.Year > 0)
            {
                await SetOpeningBalancesAsync(employees, filter.CompanyID, filter.Year);
                SetMonthlyAccruedDays(employees, filter.Year);
                await SetManualAdjustmentDaysAsync(employees, filter.CompanyID, filter.Year);
                await SetUsedLeaveDaysAsync(employees, filter.CompanyID, filter.Year);
            }

            await ApplyLocalizedDepartmentNamesAsync(employees, filter.Language);
            var sortedEmployees = SortEmployees(employees, filter.SortBy, filter.SortDirection);
            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Tổng quan phép năm");
            var headers = new[]
            {
                "STT", "Mã nhân viên", "Tên nhân viên", "Phòng ban", "Ngày chốt tồn",
                "Tồn đầu kỳ", "Cấp theo tháng", "Thâm niên", "Đã dùng", "Điều chỉnh", "Hiện tại"
            };
            for (var column = 0; column < headers.Length; column++)
            {
                worksheet.Cells[1, column + 1].Value = headers[column];
            }

            var headerRange = worksheet.Cells[1, 1, 1, headers.Length];
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Font.Color.SetColor(System.Drawing.Color.White);
            headerRange.Style.Fill.PatternType = ExcelFillStyle.Solid;
            headerRange.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(41, 128, 185));
            headerRange.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            headerRange.Style.VerticalAlignment = ExcelVerticalAlignment.Center;

            for (var index = 0; index < sortedEmployees.Count; index++)
            {
                var employee = sortedEmployees[index];
                var row = index + 2;
                worksheet.Cells[row, 1].Value = index + 1;
                worksheet.Cells[row, 2].Value = employee.EmployeeCode;
                worksheet.Cells[row, 3].Value = employee.EmployeeName;
                worksheet.Cells[row, 4].Value = employee.LocalizedDepartmentName;
                worksheet.Cells[row, 5].Value = employee.OpeningDate;
                var leaveDayValues = new[]
                {
                    employee.OpeningBalance,
                    employee.MonthlyAccruedDays,
                    employee.SeniorityLeaveDays,
                    employee.UsedLeaveDays,
                    employee.ManualAdjustmentDays,
                    employee.CurrentBalance
                };
                for (var valueIndex = 0; valueIndex < leaveDayValues.Length; valueIndex++)
                {
                    var numberCell = worksheet.Cells[row, valueIndex + 6];
                    var leaveDayValue = leaveDayValues[valueIndex];
                    numberCell.Value = leaveDayValue;
                    numberCell.Style.Numberformat.Format = decimal.Truncate(leaveDayValue) == leaveDayValue
                        ? "#,##0"
                        : "#,##0.##";
                }
            }

            if (sortedEmployees.Count > 0)
            {
                worksheet.Cells[2, 5, sortedEmployees.Count + 1, 5].Style.Numberformat.Format = "dd/MM/yyyy HH:mm:ss";
            }
            worksheet.View.FreezePanes(2, 1);
            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            return new AnnualLeaveBalanceFileDto
            {
                Content = package.GetAsByteArray(),
                FileName = $"AnnualLeaveOverview_{DateTime.Now:yyyyMMddHHmmss}.xlsx"
            };
        }

        private IQueryable<Data.Model.Membership> BuildEmployeeScopeQuery(
            AnnualLeaveOverviewFilter filter,
            bool includeSelectedDepartment,
            bool requireDepartment)
        {
            return BuildEmployeeScopeQuery(
                filter.CompanyID,
                filter.DepartmentIds == null ? filter.DepartmentID : null,
                filter.IsOffice,
                filter.SearchString,
                includeSelectedDepartment,
                requireDepartment);
        }

        private IQueryable<Data.Model.Membership> BuildEmployeeScopeQuery(
            long companyId,
            long? departmentId,
            bool? isOffice,
            string? searchString,
            bool includeSelectedDepartment,
            bool requireDepartment)
        {
            var employeeQuery = _membershipRepository.GetByCondition(membership =>
                membership.CompanyID == companyId && membership.Active == true);

            if (requireDepartment)
            {
                employeeQuery = employeeQuery.Where(membership =>
                    membership.CategoryHRMPhongBanID > 0);
            }

            if (isOffice.HasValue)
            {
                employeeQuery = employeeQuery.Where(membership => isOffice.Value
                    ? membership.IsOffice == true
                    : membership.IsOffice == false || membership.IsOffice == null);
            }

            if (includeSelectedDepartment
                && departmentId.HasValue
                && departmentId.Value > 0)
            {
                employeeQuery = employeeQuery.Where(membership =>
                    membership.CategoryHRMPhongBanID == departmentId.Value);
            }

            searchString = searchString?.Trim();
            if (!string.IsNullOrEmpty(searchString))
            {
                employeeQuery = employeeQuery.Where(membership =>
                    (!string.IsNullOrEmpty(membership.UserName) && membership.UserName.Contains(searchString))
                    || (!string.IsNullOrEmpty(membership.Name) && membership.Name.Contains(searchString)));
            }

            return employeeQuery;
        }

        private static IQueryable<Data.Model.Membership> ApplyEmployeeCodeFilter(
            IQueryable<Data.Model.Membership> employeeQuery,
            List<string> employeeCodes)
        {
            if (employeeCodes.Count == 0)
            {
                return employeeQuery;
            }

            return employeeQuery.Where(membership =>
                membership.UserName != null && employeeCodes.Contains(membership.UserName));
        }

        private static IQueryable<Data.Model.Membership> ApplyDepartmentFilter(
            IQueryable<Data.Model.Membership> employeeQuery,
            List<long> departmentIds)
        {
            if (departmentIds.Count == 0)
            {
                return employeeQuery;
            }

            return employeeQuery.Where(membership =>
                membership.CategoryHRMPhongBanID.HasValue
                && departmentIds.Contains(membership.CategoryHRMPhongBanID.Value));
        }

        private static List<AnnualLeaveOverviewDto> SortEmployees(
            List<AnnualLeaveOverviewDto> employees,
            string? sortBy,
            string? sortDirection)
        {
            var isDescending = string.Equals(sortDirection, "desc", StringComparison.OrdinalIgnoreCase);
            var sortKey = sortBy?.ToLowerInvariant();
            IOrderedEnumerable<AnnualLeaveOverviewDto> orderedEmployees = sortKey switch
            {
                "employeename" => isDescending
                    ? employees.OrderByDescending(employee => employee.EmployeeName).ThenBy(employee => employee.EmployeeCode)
                    : employees.OrderBy(employee => employee.EmployeeName).ThenBy(employee => employee.EmployeeCode),
                "departmentname" => isDescending
                    ? employees.OrderByDescending(employee => employee.DepartmentName).ThenBy(employee => employee.EmployeeCode)
                    : employees.OrderBy(employee => employee.DepartmentName).ThenBy(employee => employee.EmployeeCode),
                "openingdate" => isDescending
                    ? employees.OrderByDescending(employee => employee.OpeningDate).ThenBy(employee => employee.EmployeeCode)
                    : employees.OrderBy(employee => employee.OpeningDate).ThenBy(employee => employee.EmployeeCode),
                "openingbalance" => isDescending
                    ? employees.OrderByDescending(employee => employee.OpeningBalance).ThenBy(employee => employee.EmployeeCode)
                    : employees.OrderBy(employee => employee.OpeningBalance).ThenBy(employee => employee.EmployeeCode),
                "monthlyaccrueddays" => isDescending
                    ? employees.OrderByDescending(employee => employee.MonthlyAccruedDays).ThenBy(employee => employee.EmployeeCode)
                    : employees.OrderBy(employee => employee.MonthlyAccruedDays).ThenBy(employee => employee.EmployeeCode),
                "seniorityleavedays" => isDescending
                    ? employees.OrderByDescending(employee => employee.SeniorityLeaveDays).ThenBy(employee => employee.EmployeeCode)
                    : employees.OrderBy(employee => employee.SeniorityLeaveDays).ThenBy(employee => employee.EmployeeCode),
                "currentbalance" => isDescending
                    ? employees.OrderByDescending(employee => employee.CurrentBalance).ThenBy(employee => employee.EmployeeCode)
                    : employees.OrderBy(employee => employee.CurrentBalance).ThenBy(employee => employee.EmployeeCode),
                "manualadjustmentdays" => isDescending
                    ? employees.OrderByDescending(employee => employee.ManualAdjustmentDays).ThenBy(employee => employee.EmployeeCode)
                    : employees.OrderBy(employee => employee.ManualAdjustmentDays).ThenBy(employee => employee.EmployeeCode),
                "useddays" or "usedleavedays" => isDescending
                    ? employees.OrderByDescending(employee => employee.UsedLeaveDays).ThenBy(employee => employee.EmployeeCode)
                    : employees.OrderBy(employee => employee.UsedLeaveDays).ThenBy(employee => employee.EmployeeCode),
                _ => isDescending
                    ? employees.OrderByDescending(employee => employee.EmployeeCode)
                    : employees.OrderBy(employee => employee.EmployeeCode)
            };

            return orderedEmployees.ToList();
        }

        private async Task SetOpeningBalancesAsync(List<AnnualLeaveOverviewDto> employees, long companyId, int year)
        {
            var employeeCodes = GetEmployeeCodes(employees);
            if (employeeCodes.Count == 0 || year <= 0)
            {
                return;
            }

            var balances = new List<AnnualLeaveBalance>();
            foreach (var employeeCodeChunk in employeeCodes.Chunk(QueryChunkSize))
            {
                balances.AddRange(await _balanceRepository.GetByEmployeeCodesAsync(employeeCodeChunk.ToList(), companyId, year));
            }

            var balanceByEmployeeCode = balances.ToDictionary(
                balance => balance.EmployeeCode ?? string.Empty,
                StringComparer.OrdinalIgnoreCase);
            foreach (var employee in employees)
            {
                if (employee.EmployeeCode != null
                    && balanceByEmployeeCode.TryGetValue(employee.EmployeeCode, out var balance))
                {
                    employee.OpeningBalance = balance.OpeningBalance;
                    employee.OpeningDate = balance.OpeningDate;
                    employee.CurrentBalance = balance.CurrentBalance;
                }
            }
        }

        private async Task SetManualAdjustmentDaysAsync(List<AnnualLeaveOverviewDto> employees, long companyId, int year)
        {
            if (employees.Count == 0 || year <= 0)
            {
                return;
            }

            var employeeCodes = GetEmployeeCodes(employees);
            if (employeeCodes.Count == 0)
            {
                return;
            }

            var adjustmentTotals = await _historyRepository.GetManualAdjustmentTotalsAsync(employeeCodes, companyId, year);
            foreach (var employee in employees)
            {
                if (employee.EmployeeCode != null
                    && adjustmentTotals.TryGetValue(employee.EmployeeCode, out var adjustmentDays))
                {
                    employee.ManualAdjustmentDays = adjustmentDays;
                }
            }
        }

        private static void SetMonthlyAccruedDays(List<AnnualLeaveOverviewDto> employees, int year)
        {
            if (employees.Count == 0 || year <= 0 || year >= DateTime.MaxValue.Year)
            {
                return;
            }

            var eligibleMonthEnds = AnnualLeaveMonthlyAccrualCalculator.GetEligibleMonthEnds(year, DateTime.Today).ToArray();
            foreach (var employee in employees)
            {
                if (!string.IsNullOrWhiteSpace(employee.EmployeeCode))
                {
                    var openingDate = employee.OpeningDate?.Date;
                    employee.MonthlyAccruedDays = eligibleMonthEnds.Count(monthEnd =>
                        !openingDate.HasValue || monthEnd > openingDate.Value);
                }
            }
        }

        private async Task SetUsedLeaveDaysAsync(
            List<AnnualLeaveOverviewDto> employees,
            long companyId,
            int year)
        {
            var employeeCodes = GetEmployeeCodes(employees);
            if (employeeCodes.Count == 0)
            {
                return;
            }

            var usedDaysByEmployeeCode = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
            var openingDateByEmployeeCode = employees
                .Where(employee => !string.IsNullOrWhiteSpace(employee.EmployeeCode))
                .ToDictionary(
                    employee => employee.EmployeeCode!.Trim(),
                    employee => employee.OpeningDate?.Date,
                    StringComparer.OrdinalIgnoreCase);
            var yearStart = new DateTime(year, 1, 1);
            var yearEnd = new DateTime(year, 12, 31);
            var leaveTypeResult = await _annualLeaveTypeService.GetByLeaveTypeAsync();
            var deductibleLeaveTypeCodes = (leaveTypeResult.List ?? new List<AnnualLeaveTypeItem>())
                .Where(leaveType => leaveType.IsDeduct)
                .Select(leaveType => leaveType.Code)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
            if (deductibleLeaveTypeCodes.Count == 0)
            {
                return;
            }

            foreach (var employeeCodeChunk in employeeCodes.Chunk(QueryChunkSize))
            {
                var approvedRequests = await _requestRepository.GetByCondition(request =>
                        employeeCodeChunk.Contains(request.EmployeeCode!)
                        && request.Year == year
                        && request.Status == "Approved"
                        && request.IsDeleted == 0)
                    .Select(request => new { request.Id, request.EmployeeCode })
                    .ToListAsync();
                if (approvedRequests.Count == 0)
                {
                    continue;
                }

                var requestEmployeeCodeById = approvedRequests.ToDictionary(
                    request => request.Id,
                    request => request.EmployeeCode ?? string.Empty);
                foreach (var requestIdChunk in requestEmployeeCodeById.Keys.Chunk(QueryChunkSize))
                {
                    var approvedDetails = await _detailsRepository.GetByCondition(detail =>
                            requestIdChunk.Contains(detail.AnnualLeaveRequestId ?? 0)
                            && deductibleLeaveTypeCodes.Contains(detail.LeaveType ?? string.Empty)
                            && detail.FromDate != null
                            && detail.ToDate != null)
                        .Select(detail => new
                        {
                            AnnualLeaveRequestId = detail.AnnualLeaveRequestId ?? 0,
                            FromDate = detail.FromDate!.Value,
                            ToDate = detail.ToDate!.Value,
                            LeaveDays = detail.LeaveDays ?? 0
                        })
                        .ToListAsync();

                    foreach (var detail in approvedDetails)
                    {
                        if (!requestEmployeeCodeById.TryGetValue(detail.AnnualLeaveRequestId, out var employeeCode))
                        {
                            continue;
                        }

                        var leaveStart = detail.FromDate.Date;
                        var leaveEnd = detail.ToDate.Date;
                        if (leaveEnd < leaveStart)
                        {
                            continue;
                        }

                        openingDateByEmployeeCode.TryGetValue(employeeCode, out var openingDate);
                        var countFrom = leaveStart;
                        if (openingDate.HasValue && countFrom <= openingDate.Value)
                        {
                            countFrom = openingDate.Value.AddDays(1);
                        }
                        if (countFrom < yearStart)
                        {
                            countFrom = yearStart;
                        }
                        var countTo = leaveEnd > yearEnd ? yearEnd : leaveEnd;
                        if (countFrom > countTo)
                        {
                            continue;
                        }

                        usedDaysByEmployeeCode[employeeCode] =
                            usedDaysByEmployeeCode.GetValueOrDefault(employeeCode)
                            + CalculateCountedLeaveDays(
                                detail.LeaveDays,
                                leaveStart,
                                leaveEnd,
                                countFrom,
                                countTo);
                    }
                }
            }

            await AddWorkerUsedLeaveDaysAsync(
                employees,
                companyId,
                year,
                deductibleLeaveTypeCodes,
                openingDateByEmployeeCode,
                usedDaysByEmployeeCode);

            foreach (var employee in employees)
            {
                if (employee.EmployeeCode != null
                    && usedDaysByEmployeeCode.TryGetValue(employee.EmployeeCode, out var usedDays))
                {
                    employee.UsedLeaveDays = usedDays;
                }
            }
        }

        private async Task AddWorkerUsedLeaveDaysAsync(
            List<AnnualLeaveOverviewDto> employees,
            long companyId,
            int year,
            HashSet<string> deductibleLeaveTypeCodes,
            Dictionary<string, DateTime?> openingDateByEmployeeCode,
            Dictionary<string, decimal> usedDaysByEmployeeCode)
        {
            var employeeCodes = GetEmployeeCodes(employees)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
            if (employeeCodes.Count == 0 || deductibleLeaveTypeCodes.Count == 0)
            {
                return;
            }

            var yearStart = new DateTime(year, 1, 1);
            var yearEndExclusive = yearStart.AddYears(1);
            var yearEnd = yearEndExclusive.AddDays(-1);
            var workerDetails = await _workerDetailRepository.GetApprovedByCompanyAndDateRangeAsync(
                companyId,
                yearStart,
                yearEndExclusive,
                deductibleLeaveTypeCodes.ToList());

            foreach (var detail in workerDetails)
            {
                if (!detail.LeaveDays.HasValue
                    || string.IsNullOrWhiteSpace(detail.EmployeeCode))
                {
                    continue;
                }

                var employeeCode = detail.EmployeeCode.Trim();
                if (!employeeCodes.Contains(employeeCode))
                {
                    continue;
                }

                var leaveStart = detail.FromDate!.Value.Date;
                var leaveEnd = detail.ToDate!.Value.Date;
                if (leaveEnd < leaveStart)
                {
                    continue;
                }

                openingDateByEmployeeCode.TryGetValue(employeeCode, out var openingDate);
                var countFrom = leaveStart;
                if (openingDate.HasValue && countFrom <= openingDate.Value)
                {
                    countFrom = openingDate.Value.AddDays(1);
                }
                if (countFrom < yearStart)
                {
                    countFrom = yearStart;
                }

                var countTo = leaveEnd > yearEnd ? yearEnd : leaveEnd;
                if (countFrom > countTo)
                {
                    continue;
                }

                usedDaysByEmployeeCode[employeeCode] =
                    usedDaysByEmployeeCode.GetValueOrDefault(employeeCode)
                    + CalculateCountedLeaveDays(
                        detail.LeaveDays.Value,
                        leaveStart,
                        leaveEnd,
                        countFrom,
                        countTo);
            }
        }

        private static decimal CalculateCountedLeaveDays(
            decimal leaveDays,
            DateTime leaveStart,
            DateTime leaveEnd,
            DateTime countFrom,
            DateTime countTo)
        {
            var totalCalendarDays = (leaveEnd - leaveStart).Days + 1;
            var countedCalendarDays = (countTo - countFrom).Days + 1;
            return leaveDays * countedCalendarDays / totalCalendarDays;
        }

        private static List<string> GetEmployeeCodes(List<AnnualLeaveOverviewDto> employees)
        {
            return employees
                .Where(employee => !string.IsNullOrWhiteSpace(employee.EmployeeCode))
                .Select(employee => employee.EmployeeCode!)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
        }
    }
}
