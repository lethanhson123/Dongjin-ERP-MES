using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RDService.Implement
{
    public class AnnualLeaveRequestService : BaseService<AnnualLeaveRequest, IAnnualLeaveRequestRepository>
    , IAnnualLeaveRequestService
    {
        private readonly IAnnualLeaveRequestRepository _AnnualLeaveRequestRepository;
        private readonly IMembershipRepository _MembershipRepository;
        private readonly IAnnualLeaveDetailsRepository _AnnualLeaveDetailsRepository;
        private readonly IAnnualLeaveWorkerDetailRepository _workerDetailRepository;
        private readonly IHrmDepartmentDisplayService _hrmDepartmentDisplayService;
        private readonly RDContext.Context.Context _context;
        public AnnualLeaveRequestService(IAnnualLeaveRequestRepository AnnualLeaveRequestRepository
            , RDContext.Context.Context context
            , IMembershipRepository membershipRepository
            , IAnnualLeaveDetailsRepository annualLeaveDetailsRepository
            , IAnnualLeaveWorkerDetailRepository workerDetailRepository
            , IHrmDepartmentDisplayService hrmDepartmentDisplayService) : base(AnnualLeaveRequestRepository)
        {
            _AnnualLeaveRequestRepository = AnnualLeaveRequestRepository;
            _MembershipRepository = membershipRepository;
            _AnnualLeaveDetailsRepository = annualLeaveDetailsRepository;
            _workerDetailRepository = workerDetailRepository;
            _hrmDepartmentDisplayService = hrmDepartmentDisplayService;
            _context = context;
        }

        public virtual async Task<BaseResult<AnnualLeaveRequest>> SaveFullAsync(BaseParameter<AnnualLeaveSaveModel> BaseParameter)
        {
            var result = new BaseResult<AnnualLeaveRequest>();
            if (BaseParameter == null || string.IsNullOrWhiteSpace(BaseParameter.BaseModel.EmployeeCode) || BaseParameter.BaseModel.Details == null || BaseParameter.BaseModel.Details.Count == 0)
            {
                result.StatusCode = 400;
                result.Message = "EmployeeCode and at least one leave detail are required.";
                return result;
            }

            var strategy = _context.Database.CreateExecutionStrategy();
            await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    var now = DateTime.Now;
                    var request = new AnnualLeaveRequest
                    {
                        RequestCode = $"AL-{now:yyyyMMddHHmmssfff}",
                        EmployeeCode = BaseParameter.BaseModel.EmployeeCode.Trim(),
                        EmployeeName = BaseParameter.BaseModel.EmployeeName,
                        DepartmentId = BaseParameter.BaseModel.DepartmentId,
                        SupervisorName = BaseParameter.BaseModel.SupervisorName,
                        CreatedBy = BaseParameter.BaseModel.CreatedBy,
                        Status = "Pending",
                        Year = BaseParameter.BaseModel.Year > 0 ? BaseParameter.BaseModel.Year : now.Year,
                        LeaveType = BaseParameter.BaseModel.LeaveType,
                        LeaveReason = BaseParameter.BaseModel.LeaveReason,
                        Notes = BaseParameter.BaseModel.Notes,
                        TotalLeaveDays = BaseParameter.BaseModel.TotalLeaveDays ?? BaseParameter.BaseModel.Details.Sum(o => o.LeaveDays),
                        LeaveDays = BaseParameter.BaseModel.Details.Sum(o => o.LeaveDays),
                        CreatedDate = now,
                        UpdatedDate = now,
                        SubmitDate = now,
                        IsDeleted = 0
                    };
                    _context.AnnualLeaveRequest.Add(request);
                    await _context.SaveChangesAsync();

                    var details = BaseParameter.BaseModel.Details.Select((item, index) => new AnnualLeaveDetails
                    {
                        AnnualLeaveRequestId = checked((int)request.Id),
                        FromDate = item.FromDate,
                        FromTime = ParseTime(item.FromTime),
                        ToDate = item.ToDate,
                        ToTime = ParseTime(item.ToTime),
                        LeaveType = item.LeaveType ?? BaseParameter.BaseModel.LeaveType,
                        LeaveDays = item.LeaveDays,
                        LeaveReason = item.LeaveReason ?? BaseParameter.BaseModel.LeaveReason,
                        Sequence = index + 1,
                        CreatedDate = now
                    }).ToList();
                    _context.AnnualLeaveDetails.AddRange(details);

                    var approverUserNames = BaseParameter.BaseModel.Approvers?
                        .Where(o => !string.IsNullOrWhiteSpace(o.UserName))
                        .Select(o => o.UserName!.Trim())
                        .Distinct(StringComparer.OrdinalIgnoreCase)
                        .ToList() ?? new List<string>();
                    var viewerUserNames = BaseParameter.BaseModel.Viewers?
                        .Where(o => !string.IsNullOrWhiteSpace(o.UserName))
                        .Select(o => o.UserName!.Trim())
                        .Distinct(StringComparer.OrdinalIgnoreCase)
                        .ToList() ?? new List<string>();
                    var membershipUserNames = approverUserNames
                        .Concat(viewerUserNames)
                        .Distinct(StringComparer.OrdinalIgnoreCase)
                        .ToList();
                    var memberships = membershipUserNames.Count == 0
                        ? new List<Membership>()
                        : await _MembershipRepository
                            .GetByCondition(o => o.UserName != null && membershipUserNames.Contains(o.UserName))
                            .ToListAsync();
                    var membershipByUserName = memberships
                        .Where(o => !string.IsNullOrWhiteSpace(o.UserName))
                        .GroupBy(o => o.UserName!, StringComparer.OrdinalIgnoreCase)
                        .ToDictionary(o => o.Key, o => o.First().ID, StringComparer.OrdinalIgnoreCase);

                    var approvers = BaseParameter.BaseModel.Approvers?
                        .Where(o => !string.IsNullOrWhiteSpace(o.UserName) && membershipByUserName.ContainsKey(o.UserName.Trim()))
                        .Select((item, index) => new AnnualLeaveApprover
                        {
                            AnnualLeaveRequestId = checked((int)request.Id),
                            ApproverId = checked((int)membershipByUserName[item.UserName!.Trim()]),
                            ApproverRole = string.IsNullOrWhiteSpace(item.Role) ? "Manager" : item.Role,
                            Sequence = item.Order ?? index + 1,
                            Status = "Waiting",
                            AssignedDate = now
                        }).ToList() ?? new List<AnnualLeaveApprover>();
                    _context.AnnualLeaveApprover.AddRange(approvers);

                    var viewers = BaseParameter.BaseModel.Viewers?
                        .Where(o => !string.IsNullOrWhiteSpace(o.UserName) && membershipByUserName.ContainsKey(o.UserName.Trim()))
                        .Select(item => new AnnualLeaveViewer
                        {
                            AnnualLeaveRequestId = checked((int)request.Id),
                            ViewerId = checked((int)membershipByUserName[item.UserName!.Trim()]),
                            CreatedDate = now
                        }).ToList() ?? new List<AnnualLeaveViewer>();
                    _context.AnnualLeaveViewer.AddRange(viewers);

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                    result.BaseModel = request;
                    result.Message = "Annual leave request saved successfully.";
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            });
            return result;
        }

        private static TimeSpan? ParseTime(string? value)
        {
            return TimeSpan.TryParse(value, out var time) ? time : null;
        }

        private void SetEmployeeNameByMembership(List<AnnualLeaveRequest> List, List<Membership> ListMembership)
        {
            if (List == null || List.Count == 0 || ListMembership == null || ListMembership.Count == 0)
            {
                return;
            }
            var ListMembershipByUserName = ListMembership
                .Where(o => !string.IsNullOrEmpty(o.UserName))
                .GroupBy(o => o.UserName)
                .ToDictionary(o => o.Key, o => o.First());
            foreach (var item in List)
            {
                if (!string.IsNullOrEmpty(item.EmployeeCode) && ListMembershipByUserName.TryGetValue(item.EmployeeCode, out var membership))
                {
                    item.EmployeeName = membership.Name;
                    item.DepartmentName = membership.CategoryHRMPhongBanName;
                }
            }
        }
        public virtual async Task<BaseResult<AnnualLeaveRequest>> GetByCompanyID_DateBegin_DateEnd_SearchStringToListAsync(
            BaseParameter<AnnualLeaveRequest> BaseParameter, AnnualLeaveRequestFilter? filter = null)
        {
            var result = new BaseResult<AnnualLeaveRequest>();
            var filteredData = await GetFilteredAnnualLeaveRequestsAsync(BaseParameter, filter);
            result.List = filteredData.Requests
                .OrderByDescending(request => request.SubmitDate ?? request.CreatedDate)
                .ThenByDescending(request => request.Id)
                .ThenBy(request => request.FromDate)
                .ToList();
            result.ListFilter = filteredData.ListFilter;
            return result;
        }

        private async Task<(
            List<AnnualLeaveRequest> Requests,
            List<AnnualLeaveRequest> ListFilter)> GetFilteredAnnualLeaveRequestsAsync(
                BaseParameter<AnnualLeaveRequest> BaseParameter, AnnualLeaveRequestFilter? filter = null)
        {
            var requests = new List<AnnualLeaveRequest>();
            var listFilter = new List<AnnualLeaveRequest>();
            if (BaseParameter.CompanyID == null || BaseParameter.CompanyID.Value <= 0)
            {
                return (requests, listFilter);
            }

            var (dateBegin, dateEndExclusive) = NormalizeLeaveDateRange(BaseParameter);

            var ListMembership = await BuildMembershipScopeQuery(BaseParameter, filter).ToListAsync();
            if (ListMembership.Count == 0)
            {
                return (requests, listFilter);
            }

            var employeeCodes = GetEmployeeCodes(ListMembership);
            var officeLeaveData = await GetApprovedOfficeLeaveDataAsync(
                employeeCodes,
                dateBegin,
                dateEndExclusive);
            SetEmployeeNameByMembership(officeLeaveData.Requests, ListMembership);
            SetEmployeeNameByMembership(officeLeaveData.LegacyRequests, ListMembership);

            var workerDetails = await _workerDetailRepository
                .GetApprovedByCompanyEmployeeCodesAndDateRangeAsync(
                    BaseParameter.CompanyID.Value,
                    employeeCodes,
                    dateBegin,
                    dateEndExclusive);
            var workerRows = workerDetails.Select(MapWorkerDetailToAnnualLeaveRequest).ToList();

            requests = officeLeaveData.Requests
                .Concat(officeLeaveData.LegacyRequests)
                .Concat(workerRows)
                .ToList();
            listFilter = BuildListFilter(
                officeLeaveData.MatchingDetails,
                officeLeaveData.RequestsById,
                officeLeaveData.LegacyRequests,
                workerDetails);

            return (requests, listFilter);
        }

        public async Task<BaseResult<AnnualLeaveRequest>> GetPagedListAsync(
            AnnualLeaveRequestFilter filter)
        {
            var result = new BaseResult<AnnualLeaveRequest>();
            var filteredData = await GetFilteredAnnualLeaveRequestsAsync(BuildBaseParameter(filter), filter);
            var requests = filteredData.Requests;
            result.Count = requests.Count;
            result.ListFilter = filteredData.ListFilter;

            var isDescending = string.Equals(
                filter.SortDirection,
                "desc",
                StringComparison.OrdinalIgnoreCase);
            var sortBy = filter.SortBy?.Trim().ToLowerInvariant();

            IOrderedEnumerable<AnnualLeaveRequest> sortedRequests = sortBy switch
            {
                "id" => isDescending
                    ? requests.OrderByDescending(request => request.Id)
                    : requests.OrderBy(request => request.Id),
                "requestcode" => isDescending
                    ? requests.OrderByDescending(request => request.RequestCode)
                    : requests.OrderBy(request => request.RequestCode),
                "employeecode" => isDescending
                    ? requests.OrderByDescending(request => request.EmployeeCode)
                    : requests.OrderBy(request => request.EmployeeCode),
                "employeename" => isDescending
                    ? requests.OrderByDescending(request => request.EmployeeName)
                    : requests.OrderBy(request => request.EmployeeName),
                "departmentname" => isDescending
                    ? requests.OrderByDescending(request => request.DepartmentName)
                    : requests.OrderBy(request => request.DepartmentName),
                "source" => isDescending
                    ? requests.OrderByDescending(request => request.IsWorker)
                    : requests.OrderBy(request => request.IsWorker),
                "leavetype" => isDescending
                    ? requests.OrderByDescending(request => request.LeaveType)
                    : requests.OrderBy(request => request.LeaveType),
                "leavedays" => isDescending
                    ? requests.OrderByDescending(request => request.LeaveDays)
                    : requests.OrderBy(request => request.LeaveDays),
                "fromdate" => isDescending
                    ? requests.OrderByDescending(request => request.FromDate)
                    : requests.OrderBy(request => request.FromDate),
                "todate" => isDescending
                    ? requests.OrderByDescending(request => request.ToDate)
                    : requests.OrderBy(request => request.ToDate),
                "leavereason" => isDescending
                    ? requests.OrderByDescending(request => request.LeaveReason)
                    : requests.OrderBy(request => request.LeaveReason),
                "status" => isDescending
                    ? requests.OrderByDescending(request => request.Status)
                    : requests.OrderBy(request => request.Status),
                "createddate" => isDescending
                    ? requests.OrderByDescending(request => request.CreatedDate)
                    : requests.OrderBy(request => request.CreatedDate),
                _ => requests
                    .OrderByDescending(request => request.SubmitDate ?? request.CreatedDate)
                    .ThenByDescending(request => request.Id)
                    .ThenBy(request => request.FromDate)
            };

            if (sortBy != null
                && sortBy != "no"
                && sortBy != "submitdate"
                && sortBy != "completeddate")
            {
                sortedRequests = sortedRequests.ThenByDescending(request => request.Id);
            }

            var pageIndex = Math.Max(0, filter.PageIndex);
            var pageSize = Math.Clamp(filter.PageSize, 1, 100);
            result.List = sortedRequests
                .Skip(pageIndex * pageSize)
                .Take(pageSize)
                .ToList();

            return result;
        }

        public virtual async Task<AnnualLeaveRequestExcelExportDto?> GetByCompanyID_DateBegin_DateEnd_SearchStringToExcelAsync(
            BaseParameter<AnnualLeaveRequest> BaseParameter, AnnualLeaveRequestFilter? filter = null)
        {
            var result = await GetByCompanyID_DateBegin_DateEnd_SearchStringToListAsync(BaseParameter, filter);
            var annualLeaveRequestList = result.List ?? new List<AnnualLeaveRequest>();
            if (annualLeaveRequestList.Count == 0)
            {
                return null;
            }

            using var streamExport = new MemoryStream();
            var (dateBegin, dateEndExclusive) = NormalizeLeaveDateRange(BaseParameter);
            var annualLeaveRequestIds = annualLeaveRequestList
                .Where(request => !request.IsWorker)
                .Select(request => checked((int)request.Id))
                .ToList();
            var annualLeaveDetailsList = annualLeaveRequestIds.Count == 0
                ? new List<AnnualLeaveDetails>()
                : await _AnnualLeaveDetailsRepository
                    .GetByCondition(detail => annualLeaveRequestIds.Contains(detail.AnnualLeaveRequestId ?? 0)
                        && detail.FromDate.HasValue
                        && detail.ToDate.HasValue
                        && detail.ToDate.Value >= detail.FromDate.Value
                        && detail.FromDate.Value < dateEndExclusive
                        && detail.ToDate.Value >= dateBegin)
                    .ToListAsync();

            var employeeCodes = annualLeaveRequestList
                .Where(request => !string.IsNullOrWhiteSpace(request.EmployeeCode))
                .Select(request => request.EmployeeCode!.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            var membershipDepartmentList = await _MembershipRepository
                .GetByCondition(membership =>
                    !string.IsNullOrWhiteSpace(membership.UserName) &&
                    employeeCodes.Contains(membership.UserName))
                .Select(membership => new
                {
                    EmployeeCode = membership.UserName,
                    membership.CategoryHRMPhongBanName
                })
                .ToListAsync();

            var departmentNameByEmployeeCode = membershipDepartmentList
                .Where(membership => !string.IsNullOrWhiteSpace(membership.EmployeeCode))
                .GroupBy(membership => membership.EmployeeCode!.Trim(), StringComparer.OrdinalIgnoreCase)
                .ToDictionary(
                    group => group.Key,
                    group => group
                        .Select(membership => membership.CategoryHRMPhongBanName)
                        .FirstOrDefault(departmentName => !string.IsNullOrWhiteSpace(departmentName)) ?? string.Empty,
                    StringComparer.OrdinalIgnoreCase);

            InitializationExcel(
                annualLeaveRequestList,
                streamExport,
                annualLeaveDetailsList,
                departmentNameByEmployeeCode);

            return new AnnualLeaveRequestExcelExportDto
            {
                Content = streamExport.ToArray(),
                FileName = $"AnnualLeaveRequest_{DateTime.Now:yyyyMMddHHmmss}.xlsx"
            };
        }
        public virtual async Task<BaseResult<AnnualLeaveRequest>> GetByDateBegin_DateEnd_SearchStringToListAsync(BaseParameter<AnnualLeaveRequest> BaseParameter)
        {
            var result = new BaseResult<AnnualLeaveRequest>();
            if (!string.IsNullOrEmpty(BaseParameter.SearchString))
            {
                BaseParameter.SearchString = BaseParameter.SearchString.Trim();
                BaseParameter.DateBegin = BaseParameter.DateBegin ?? GlobalHelper.InitializationDateTime;
                BaseParameter.DateEnd = BaseParameter.DateEnd ?? BaseParameter.DateBegin.Value.AddDays(1);
                result.List = await GetByCondition(o => o.EmployeeCode == BaseParameter.SearchString && o.Status == "Approved" && o.IsDeleted == 0 && o.SubmitDate != null && o.SubmitDate.Value.Date >= BaseParameter.DateBegin.Value.Date && o.SubmitDate.Value.Date <= BaseParameter.DateEnd.Value.Date).OrderByDescending(o => o.SubmitDate).ToListAsync();

                if (result.List.Count > 0)
                {
                    var ListEmployeeCode = result.List.Select(o => o.EmployeeCode).Distinct().ToList();
                    var ListMembership = await _MembershipRepository.GetByCondition(o => ListEmployeeCode.Contains(o.UserName)).ToListAsync();
                    SetEmployeeNameByMembership(result.List, ListMembership);
                }
            }
            return result;
        }

        public async Task<List<AnnualLeaveDepartmentOptionDto>> GetDepartmentOptionsAsync(
            BaseParameter<AnnualLeaveRequest> BaseParameter)
        {
            var memberships = await GetMembershipsWithRequestsAsync(
                BaseParameter, includeSelectedDepartment: false);
            var options = memberships
                .Where(membership => membership.CategoryHRMPhongBanID > 0)
                .GroupBy(membership => membership.CategoryHRMPhongBanID!.Value)
                .Select(group => new AnnualLeaveDepartmentOptionDto
                {
                    Id = group.Key,
                    Name = group.First().CategoryHRMPhongBanName ?? string.Empty
                })
                .OrderBy(option => option.Name)
                .ToList();

            if (options.Count > 0)
            {
                var namesById = await _hrmDepartmentDisplayService
                    .GetHrmNamesByIdsAsync(options.Select(option => option.Id));
                foreach (var option in options)
                {
                    namesById.TryGetValue(option.Id ?? 0, out var names);
                    option.LocalizedName = _hrmDepartmentDisplayService.ResolveDisplayName(
                        names, BaseParameter.Language, option.Name);
                }
            }

            return options;
        }

        public async Task<BaseResult<AnnualLeaveRequestEmployeeOptionDto>> GetEmployeeOptionsAsync(
            AnnualLeaveRequestFilter filter)
        {
            var memberships = await GetMembershipsWithRequestsAsync(BuildBaseParameter(filter), filter);
            var options = memberships
                .GroupBy(membership => membership.UserName!.Trim(), StringComparer.OrdinalIgnoreCase)
                .Select(group => new AnnualLeaveRequestEmployeeOptionDto
                {
                    EmployeeCode = group.Key,
                    EmployeeName = group.OrderBy(membership => membership.ID).First().Name
                });
            var searchText = filter.EmployeeSearchString?.Trim();
            if (!string.IsNullOrEmpty(searchText))
            {
                options = options.Where(option =>
                    option.EmployeeCode.Contains(searchText, StringComparison.OrdinalIgnoreCase)
                    || (option.EmployeeName?.Contains(searchText, StringComparison.OrdinalIgnoreCase) ?? false));
            }

            var matchingOptions = options.OrderBy(option => option.EmployeeCode).ToList();
            var pageSize = filter.PageSize <= 0 ? 20 : Math.Min(filter.PageSize, 100);
            var pageOffset = (int)Math.Min((long)Math.Max(0, filter.PageIndex) * pageSize, int.MaxValue);
            return new BaseResult<AnnualLeaveRequestEmployeeOptionDto>
            {
                Count = matchingOptions.Count,
                List = matchingOptions.Skip(pageOffset).Take(pageSize).ToList()
            };
        }

        private async Task<List<Membership>> GetMembershipsWithRequestsAsync(
            BaseParameter<AnnualLeaveRequest> BaseParameter,
            AnnualLeaveRequestFilter? filter = null,
            bool includeSelectedDepartment = true)
        {
            if (BaseParameter.CompanyID == null || BaseParameter.CompanyID.Value <= 0)
            {
                return new List<Membership>();
            }

            var (dateBegin, dateEndExclusive) = NormalizeLeaveDateRange(BaseParameter);
            var memberships = await BuildMembershipScopeQuery(
                BaseParameter, filter, includeSelectedDepartment, includeSelectedEmployees: false).ToListAsync();
            if (memberships.Count == 0)
            {
                return memberships;
            }

            var userNames = memberships
                .Where(o => !string.IsNullOrWhiteSpace(o.UserName))
                .Select(o => o.UserName!.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
            var officeLeaveData = await GetApprovedOfficeLeaveDataAsync(
                userNames,
                dateBegin,
                dateEndExclusive);
            var workerDetails = await _workerDetailRepository
                .GetApprovedByCompanyEmployeeCodesAndDateRangeAsync(
                    BaseParameter.CompanyID.Value,
                    userNames,
                    dateBegin,
                    dateEndExclusive);
            var employeeCodesWithRequests = officeLeaveData.Requests
                .Concat(officeLeaveData.LegacyRequests)
                .Select(request => request.EmployeeCode)
                .Concat(workerDetails.Select(detail => detail.EmployeeCode))
                .Where(employeeCode => !string.IsNullOrWhiteSpace(employeeCode))
                .Select(employeeCode => employeeCode!.Trim())
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
            var membershipByUserName = memberships
                .Where(o => !string.IsNullOrWhiteSpace(o.UserName))
                .GroupBy(o => o.UserName!.Trim(), StringComparer.OrdinalIgnoreCase)
                .ToDictionary(o => o.Key, o => o.First(), StringComparer.OrdinalIgnoreCase);

            return employeeCodesWithRequests
                .Select(code => membershipByUserName.TryGetValue(code, out var membership) ? membership : null)
                .OfType<Membership>()
                .ToList();
        }

        private IQueryable<Membership> BuildMembershipScopeQuery(
            BaseParameter<AnnualLeaveRequest> baseParameter,
            AnnualLeaveRequestFilter? filter = null,
            bool includeSelectedDepartment = true,
            bool includeSelectedEmployees = true)
        {
            var membershipQuery = _MembershipRepository.GetByCondition(membership =>
                membership.CompanyID == baseParameter.CompanyID);
            var searchText = baseParameter.SearchString?.Trim();
            if (!string.IsNullOrEmpty(searchText))
            {
                membershipQuery = membershipQuery.Where(membership =>
                    (membership.UserName != null && membership.UserName.Contains(searchText))
                    || (membership.Name != null && membership.Name.Contains(searchText)));
            }
            if (baseParameter.IsOffice.HasValue)
            {
                membershipQuery = membershipQuery.Where(membership => baseParameter.IsOffice.Value
                    ? membership.IsOffice == true
                    : membership.IsOffice == false || membership.IsOffice == null);
            }
            if (includeSelectedDepartment)
            {
                var departmentIds = filter?.DepartmentIds
                    ?? (baseParameter.CategoryDepartmentID.HasValue && baseParameter.CategoryDepartmentID.Value > 0
                        ? new List<long> { baseParameter.CategoryDepartmentID.Value }
                        : new List<long>());
                if (departmentIds.Count > 0)
                {
                    membershipQuery = membershipQuery.Where(membership =>
                        membership.CategoryHRMPhongBanID.HasValue
                        && departmentIds.Contains(membership.CategoryHRMPhongBanID.Value));
                }
            }
            if (includeSelectedEmployees && filter?.EmployeeCodes?.Count > 0)
            {
                var employeeCodes = filter.EmployeeCodes
                    .Where(code => !string.IsNullOrWhiteSpace(code))
                    .Select(code => code.Trim())
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();
                membershipQuery = membershipQuery.Where(membership =>
                    membership.UserName != null && employeeCodes.Contains(membership.UserName));
            }
            return membershipQuery;
        }

        private static BaseParameter<AnnualLeaveRequest> BuildBaseParameter(AnnualLeaveRequestFilter filter)
        {
            return new BaseParameter<AnnualLeaveRequest>
            {
                CompanyID = filter.CompanyID,
                DateBegin = filter.DateBegin,
                DateEnd = filter.DateEnd,
                SearchString = filter.SearchString,
                IsOffice = filter.IsOffice,
                CategoryDepartmentID = filter.CategoryDepartmentID
            };
        }

        private static (DateTime DateBegin, DateTime DateEndExclusive) NormalizeLeaveDateRange(
            BaseParameter<AnnualLeaveRequest> BaseParameter)
        {
            BaseParameter.DateBegin ??= GlobalHelper.InitializationDateTime;
            BaseParameter.DateEnd ??= BaseParameter.DateBegin.Value.AddDays(1);
            return (
                BaseParameter.DateBegin.Value.Date,
                BaseParameter.DateEnd.Value.Date.AddDays(1));
        }

        private static List<string> GetEmployeeCodes(List<Membership> memberships)
        {
            return memberships
                .Where(membership => !string.IsNullOrWhiteSpace(membership.UserName))
                .Select(membership => membership.UserName!.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        private async Task<(
            List<AnnualLeaveRequest> Requests,
            List<AnnualLeaveDetails> MatchingDetails,
            List<AnnualLeaveRequest> LegacyRequests,
            Dictionary<int, AnnualLeaveRequest> RequestsById)> GetApprovedOfficeLeaveDataAsync(
                List<string> employeeCodes,
                DateTime dateBegin,
                DateTime dateEndExclusive)
        {
            var emptyResult = (
                new List<AnnualLeaveRequest>(),
                new List<AnnualLeaveDetails>(),
                new List<AnnualLeaveRequest>(),
                new Dictionary<int, AnnualLeaveRequest>());
            if (employeeCodes.Count == 0)
            {
                return emptyResult;
            }

            var approvedRequests = await _AnnualLeaveRequestRepository.GetByCondition(request =>
                    employeeCodes.Contains(request.EmployeeCode!)
                    && request.Status == "Approved"
                    && request.IsDeleted == 0)
                .ToListAsync();
            if (approvedRequests.Count == 0)
            {
                return emptyResult;
            }

            var requestsById = approvedRequests.ToDictionary(
                request => checked((int)request.Id));
            var requestIds = requestsById.Keys.ToList();
            var matchingDetails = await _AnnualLeaveDetailsRepository.GetByRequestIdsAndDateRangeAsync(
                requestIds,
                dateBegin,
                dateEndExclusive);
            var requestIdsWithDatedDetails = (await _AnnualLeaveDetailsRepository
                    .GetByCondition(detail => detail.AnnualLeaveRequestId.HasValue
                        && requestIds.Contains(detail.AnnualLeaveRequestId.Value)
                        && detail.FromDate.HasValue
                        && detail.ToDate.HasValue)
                    .Select(detail => detail.AnnualLeaveRequestId!.Value)
                    .Distinct()
                    .ToListAsync())
                .ToHashSet();
            var matchingRequestIds = matchingDetails
                .Where(detail => detail.AnnualLeaveRequestId.HasValue)
                .Select(detail => detail.AnnualLeaveRequestId!.Value)
                .ToHashSet();
            var requests = approvedRequests
                .Where(request => matchingRequestIds.Contains(checked((int)request.Id)))
                .ToList();
            var legacyRequests = approvedRequests
                .Where(request => !requestIdsWithDatedDetails.Contains(checked((int)request.Id))
                    && IsDateRangeOverlapping(
                        request.FromDate,
                        request.ToDate,
                        dateBegin,
                        dateEndExclusive))
                .ToList();

            return (requests, matchingDetails, legacyRequests, requestsById);
        }

        private static bool IsDateRangeOverlapping(
            DateTime? fromDate,
            DateTime? toDate,
            DateTime dateBegin,
            DateTime dateEndExclusive)
        {
            return fromDate.HasValue
                && toDate.HasValue
                && fromDate.Value.Date < dateEndExclusive
                && toDate.Value.Date >= dateBegin
                && toDate.Value.Date >= fromDate.Value.Date;
        }

        private static AnnualLeaveRequest MapWorkerDetailToAnnualLeaveRequest(
            AnnualLeaveWorkerDetail detail)
        {
            var approvalRequest = detail.AnnualLeaveWorkerRequest.ApprovalRequest;
            return new AnnualLeaveRequest
            {
                Id = approvalRequest.Id,
                RequestCode = approvalRequest.RequestCode,
                EmployeeCode = detail.EmployeeCode,
                EmployeeName = detail.EmployeeName,
                DepartmentName = detail.DepartmentName,
                CreatedBy = approvalRequest.CreatedBy,
                Status = approvalRequest.Status,
                Year = detail.FromDate?.Year,
                FromDate = detail.FromDate,
                FromTime = detail.FromTime,
                ToDate = detail.ToDate,
                ToTime = detail.ToTime,
                LeaveType = detail.LeaveType,
                LeaveReason = detail.LeaveReason,
                LeaveDays = detail.LeaveDays,
                CreatedDate = approvalRequest.CreatedDate,
                UpdatedDate = approvalRequest.UpdatedDate,
                SubmitDate = approvalRequest.SubmitDate,
                CompletedDate = approvalRequest.CompletedDate,
                IsDeleted = 0,
                CompanyID = detail.AnnualLeaveWorkerRequest.CompanyId,
                IsWorker = true
            };
        }

        private static List<AnnualLeaveRequest> BuildListFilter(
            List<AnnualLeaveDetails> officeDetails,
            Dictionary<int, AnnualLeaveRequest> officeRequestsById,
            List<AnnualLeaveRequest> legacyOfficeRequests,
            List<AnnualLeaveWorkerDetail> workerDetails)
        {
            var summaryRows = new List<(string? EmployeeCode, string? EmployeeName, decimal? LeaveDays)>();
            foreach (var detail in officeDetails)
            {
                if (detail.AnnualLeaveRequestId.HasValue
                    && officeRequestsById.TryGetValue(detail.AnnualLeaveRequestId.Value, out var request))
                {
                    summaryRows.Add((request.EmployeeCode, request.EmployeeName, detail.LeaveDays));
                }
            }

            summaryRows.AddRange(legacyOfficeRequests.Select(request =>
                (request.EmployeeCode, request.EmployeeName, request.LeaveDays)));
            summaryRows.AddRange(workerDetails.Select(detail =>
                ((string?)detail.EmployeeCode, detail.EmployeeName, detail.LeaveDays)));

            return summaryRows
                .Where(row => !string.IsNullOrWhiteSpace(row.EmployeeCode) && row.LeaveDays.HasValue)
                .GroupBy(row => row.EmployeeCode!.Trim(), StringComparer.OrdinalIgnoreCase)
                .OrderBy(group => group.Key)
                .Select(group => new AnnualLeaveRequest
                {
                    EmployeeCode = group.Key,
                    EmployeeName = group.Select(row => row.EmployeeName)
                        .FirstOrDefault(name => !string.IsNullOrWhiteSpace(name)),
                    LeaveDays = group.Sum(row => row.LeaveDays ?? 0m)
                })
                .ToList();
        }

        private void InitializationExcel(
            List<AnnualLeaveRequest> list,
            MemoryStream streamExport,
            List<AnnualLeaveDetails> ListAnnualLeaveDetails,
            Dictionary<string, string> departmentNameByEmployeeCode)
        {
            using (var package = new ExcelPackage(streamExport))
            {
                var workSheet = package.Workbook.Worksheets.Add("Sheet01");
                var headers = new[]
                {
                    "ID",
                    "Mã đơn",
                    "Mã nhân viên",
                    "Tên nhân viên",
                    "Bộ phận",
                    "Loại phép",
                    "Số ngày nghỉ",
                    "Từ ngày",
                    "Đến ngày",
                    "Lý do nghỉ",
                    "Trạng thái",
                    "Ngày tạo"
                };

                for (int column = 0; column < headers.Length; column++)
                {
                    workSheet.Cells[1, column + 1].Value = headers[column];
                }

                var headerRange = workSheet.Cells[1, 1, 1, headers.Length];
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Font.Color.SetColor(System.Drawing.Color.White);
                headerRange.Style.Fill.PatternType = ExcelFillStyle.Solid;
                headerRange.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(41, 128, 185));
                headerRange.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                headerRange.Style.VerticalAlignment = ExcelVerticalAlignment.Center;

                var detailsByRequestId = ListAnnualLeaveDetails
                    .GroupBy(detail => (long)(detail.AnnualLeaveRequestId ?? 0))
                    .ToDictionary(group => group.Key, group => group.ToList());
                var orderedRequests = list
                    .OrderByDescending(request => request.SubmitDate)
                    .ThenByDescending(request => request.CompletedDate)
                    .ToList();
                int row = 2;

                void WriteRequestRow(AnnualLeaveRequest request, AnnualLeaveDetails? detail)
                {
                    departmentNameByEmployeeCode.TryGetValue(request.EmployeeCode?.Trim() ?? string.Empty, out var departmentName);
                    if (request.IsWorker && !string.IsNullOrWhiteSpace(request.DepartmentName))
                    {
                        departmentName = request.DepartmentName;
                    }

                    workSheet.Cells[row, 1].Value = request.Id;
                    workSheet.Cells[row, 2].Value = request.RequestCode ?? string.Empty;
                    workSheet.Cells[row, 3].Value = request.EmployeeCode ?? string.Empty;
                    workSheet.Cells[row, 4].Value = request.EmployeeName ?? string.Empty;
                    workSheet.Cells[row, 5].Value = departmentName ?? string.Empty;
                    workSheet.Cells[row, 6].Value = detail?.LeaveType ?? request.LeaveType ?? string.Empty;
                    workSheet.Cells[row, 7].Value = detail?.LeaveDays ?? request.LeaveDays;
                    workSheet.Cells[row, 8].Value = (detail?.FromDate ?? request.FromDate)?.ToString("dd/MM/yyyy") ?? string.Empty;
                    workSheet.Cells[row, 9].Value = (detail?.ToDate ?? request.ToDate)?.ToString("dd/MM/yyyy") ?? string.Empty;
                    workSheet.Cells[row, 10].Value = detail?.LeaveReason ?? request.LeaveReason ?? string.Empty;
                    workSheet.Cells[row, 11].Value = request.Status ?? string.Empty;
                    workSheet.Cells[row, 12].Value = request.CreatedDate?.ToString("dd/MM/yyyy HH:mm")
                        ?? request.SubmitDate?.ToString("dd/MM/yyyy HH:mm")
                        ?? string.Empty;

                    row++;
                }

                foreach (var request in orderedRequests)
                {
                    if (!request.IsWorker
                        && detailsByRequestId.TryGetValue(request.Id, out var requestDetails)
                        && requestDetails.Count > 0)
                    {
                        foreach (var detail in requestDetails)
                        {
                            WriteRequestRow(request, detail);
                        }
                    }
                    else
                    {
                        WriteRequestRow(request, null);
                    }
                }

                for (int column = 1; column <= headers.Length; column++)
                {
                    workSheet.Column(column).AutoFit();
                }
                package.Save();
            }
            streamExport.Position = 0;
        }
    }
}
