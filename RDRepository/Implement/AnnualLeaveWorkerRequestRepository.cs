namespace RDRepository.Implement;

public class AnnualLeaveWorkerRequestRepository : IAnnualLeaveWorkerRequestRepository
{
    private readonly RDContext.Context.Context _context;

    public AnnualLeaveWorkerRequestRepository(RDContext.Context.Context context)
    {
        _context = context;
    }

    public void Add(AnnualLeaveWorkerRequest request)
    {
        _context.AnnualLeaveWorkerRequests.Add(request);
    }

    public Task<AnnualLeaveWorkerRequest?> GetByApprovalRequestIdAsync(int approvalRequestId,
        CancellationToken cancellationToken = default)
    {
        return _context.AnnualLeaveWorkerRequests.SingleOrDefaultAsync(
            request => request.ApprovalRequestId == approvalRequestId, cancellationToken);
    }

    public async Task<AnnualLeaveWorkerCreateDraftResult> CreateDraftAsync(
        int creatorId, string? employeeCode, long companyId, long? createdByDepartmentId,
        string? createdByDepartmentName, int? radDepartmentId, string? creatorName,
        CancellationToken cancellationToken = default)
    {
        if (creatorId <= 0) throw new ArgumentOutOfRangeException(nameof(creatorId));
        if (companyId <= 0) throw new ArgumentOutOfRangeException(nameof(companyId));

        var createdDate = DateTime.Now;
        var strategy = _context.Database.CreateExecutionStrategy();
        return await strategy.ExecuteAsync(async () =>
        {
            using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            var dateCode = createdDate.ToString("yyMMdd");
            var dayStart = createdDate.Date;
            var dayEnd = dayStart.AddDays(1);
            var requestSequence = await _context.ApprovalRequests
                .CountAsync(r => r.CreatedDate >= dayStart && r.CreatedDate < dayEnd, cancellationToken) + 1;

            var projectCodes = await _context.ApprovalRequests
                .Where(r => r.ProjectCode != null && r.ProjectCode.StartsWith($"Project_{dateCode}_"))
                .Select(r => r.ProjectCode!)
                .ToListAsync(cancellationToken);
            var projectSequence = projectCodes
                .Select(code => int.TryParse(code.Split('_').Last(), out var number) ? number : 0)
                .DefaultIfEmpty(0)
                .Max() + 1;

            var approval = new RDModels.Entities.ApprovalRequest
            {
                // Mã tạm duy nhất vì RequestCode có unique index; cập nhật về định dạng RAD sau khi cấp ID.
                RequestCode = "TMP_" + Guid.NewGuid().ToString("N"),
                ProjectCode = $"Project_{dateCode}_{projectSequence:D3}",
                DocumentTitle = "Nghỉ phép công nhân",
                Title = string.Empty,
                Department_Id = radDepartmentId,
                StoragePeriod = 10,
                TemplateId = 9,
                RelatedModule = "AnnualLeaveWorker",
                Status = "Draft",
                Priority = "Normal",
                CreatedBy = creatorId,
                CreatedDate = createdDate,
                IsDeleted = false
            };
            _context.ApprovalRequests.Add(approval);
            await _context.SaveChangesAsync(cancellationToken);

            approval.RequestCode = $"{dateCode}_{requestSequence:D3}_{approval.Id}";
            await _context.SaveChangesAsync(cancellationToken);

            _context.ApprovalHistories.Add(new RDModels.Entities.ApprovalHistory
            {
                ApprovalRequestId = approval.Id,
                Action = "Create",
                Description = $"Tạo yêu cầu: {approval.Title}",
                PerformedBy = creatorId,
                PerformedByName = creatorName,
                ActionDate = createdDate
            });

            var request = new AnnualLeaveWorkerRequest
            {
                ApprovalRequestId = approval.Id,
                CompanyId = companyId,
                CreatedByDepartmentId = createdByDepartmentId,
                CreatedByDepartmentName = createdByDepartmentName,
                CreatedBy = creatorId,
                CreatedEmployeeCode = employeeCode,
                CreatedDate = createdDate,
                UpdatedBy = creatorId,
                UpdatedEmployeeCode = employeeCode,
                UpdatedDate = createdDate
            };
            _context.AnnualLeaveWorkerRequests.Add(request);
            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            return new AnnualLeaveWorkerCreateDraftResult
            {
                StatusCode = 200,
                ApprovalRequestId = approval.Id,
                WorkerRequestId = request.Id,
                RequestCode = approval.RequestCode,
                CompanyId = companyId,
                CreatedByDepartmentId = createdByDepartmentId,
                CreatedByDepartmentName = createdByDepartmentName,
                EmployeeCode = employeeCode
            };
        });
    }

    public async Task<AnnualLeaveWorkerDraftResult?> GetDraftAsync(
        int creatorId, int approvalRequestId, CancellationToken cancellationToken = default)
    {
        if (creatorId <= 0) throw new ArgumentOutOfRangeException(nameof(creatorId));
        if (approvalRequestId <= 0) throw new ArgumentOutOfRangeException(nameof(approvalRequestId));

        var request = await _context.AnnualLeaveWorkerRequests
            .AsNoTracking()
            .Where(r => r.ApprovalRequestId == approvalRequestId
                && r.ApprovalRequest.CreatedBy == creatorId
                && !r.ApprovalRequest.IsDeleted
                && r.ApprovalRequest.TemplateId == 9
                && r.ApprovalRequest.RelatedModule == "AnnualLeaveWorker")
            .Select(r => new
            {
                r.Id,
                r.ApprovalRequestId,
                r.CompanyId,
                r.CreatedByDepartmentName,
                r.CreatedDate,
                r.CreatedEmployeeCode,
                RequestCode = r.ApprovalRequest.RequestCode,
                Title = r.ApprovalRequest.Title,
                Status = r.ApprovalRequest.Status
            })
            .FirstOrDefaultAsync(cancellationToken);
        if (request == null) return null;

        var details = await _context.AnnualLeaveWorkerDetails
            .AsNoTracking()
            .Where(d => d.AnnualLeaveWorkerRequestId == request.Id)
            .OrderBy(d => d.SortOrder).ThenBy(d => d.Id)
            .Select(d => new AnnualLeaveWorkerDraftDetail
            {
                Id = d.Id, MembershipId = d.MembershipId,
                EmployeeCode = d.EmployeeCode, EmployeeName = d.EmployeeName,
                DepartmentId = d.DepartmentId, DepartmentName = d.DepartmentName,
                FromDate = d.FromDate, FromTime = d.FromTime,
                ToDate = d.ToDate, ToTime = d.ToTime,
                LeaveDays = d.LeaveDays, LeaveType = d.LeaveType, LeaveReason = d.LeaveReason,
                SortOrder = d.SortOrder
            })
            .ToListAsync(cancellationToken);

        var approvers = await _context.ApprovalApprovers
            .AsNoTracking()
            .Where(a => a.ApprovalRequestId == approvalRequestId)
            .OrderBy(a => a.Sequence).ThenBy(a => a.Id)
            .Select(a => new AnnualLeaveWorkerDraftApprover
            {
                ApproverId = a.ApproverId,
                DepartmentId = a.ApproverDepartmentID,
                ApproverRole = a.ApproverRole,
                Sequence = a.Sequence,
                Status = a.Status
            })
            .ToListAsync(cancellationToken);

        var viewers = await _context.ApprovalViewer.AsNoTracking()
            .Where(viewer => viewer.ApprovalRequestId == approvalRequestId)
            .OrderBy(viewer => viewer.Id)
            .Select(viewer => new AnnualLeaveWorkerDraftViewer
            {
                ViewerId = viewer.ViewerId,
                DepartmentId = viewer.ViewerDepartmentID,
                Permission = viewer.Permission
            }).ToListAsync(cancellationToken);

        var histories = await _context.ApprovalHistories.AsNoTracking()
            .Where(history => history.ApprovalRequestId == approvalRequestId)
            .OrderByDescending(history => history.ActionDate).ThenByDescending(history => history.Id)
            .Select(history => new AnnualLeaveWorkerHistoryItem
            {
                Id = history.Id,
                Action = history.Action,
                Description = history.Description,
                PerformedByName = history.PerformedByName,
                ActionDate = history.ActionDate
            })
            .ToListAsync(cancellationToken);

        return new AnnualLeaveWorkerDraftResult
        {
            ApprovalRequestId = request.ApprovalRequestId,
            WorkerRequestId = request.Id,
            RequestCode = request.RequestCode,
            Title = request.Title,
            CompanyId = request.CompanyId,
            CreatedByDepartmentName = request.CreatedByDepartmentName,
            CreatedByEmployeeCode = request.CreatedEmployeeCode,
            CreatedDate = request.CreatedDate,
            Status = request.Status,
            CanEdit = request.Status == "Draft",
            CanCopy = true,
            CanSubmit = request.Status == "Draft",
            CanRecall = request.Status == "Pending" || request.Status == "InProgress" || request.Status == "RelatedPending",
            Details = details,
            Approvers = approvers,
            Viewers = viewers,
            Histories = histories
        };
    }

    public async Task<bool> DeleteDraftAsync(
        int creatorId, int approvalRequestId, CancellationToken cancellationToken = default)
    {
        if (creatorId <= 0) throw new ArgumentOutOfRangeException(nameof(creatorId));
        if (approvalRequestId <= 0) throw new ArgumentOutOfRangeException(nameof(approvalRequestId));

        var deletedAt = DateTime.Now;
        var affectedRows = await _context.ApprovalRequests
            .Where(r => r.Id == approvalRequestId
                && r.CreatedBy == creatorId
                && r.TemplateId == 9
                && r.RelatedModule == "AnnualLeaveWorker"
                && r.Status == "Draft"
                && !r.IsDeleted)
            .ExecuteUpdateAsync(update => update
                .SetProperty(r => r.IsDeleted, true)
                .SetProperty(r => r.UpdatedDate, deletedAt), cancellationToken);
        return affectedRows == 1;
    }

    public async Task<AnnualLeaveWorkerRequestListResult> GetListAsync(
        int creatorId,
        AnnualLeaveWorkerRequestListFilter filter,
        CancellationToken cancellationToken = default)
    {
        // creatorId phải được service resolve từ token, không phải tham số người dùng tự chọn.
        if (creatorId <= 0)
            throw new ArgumentOutOfRangeException(nameof(creatorId));
        ArgumentNullException.ThrowIfNull(filter);

        var fromDate = filter.FromDate?.Date;
        var toDate = filter.ToDate?.Date;
        if (fromDate.HasValue && toDate.HasValue && fromDate.Value > toDate.Value)
            throw new ArgumentException("Ngày bắt đầu không được sau ngày kết thúc.", nameof(filter));

        var dateFilterMode = filter.DateFilterMode?.Trim().ToLowerInvariant();
        if (dateFilterMode != "created" && dateFilterMode != "period")
            throw new ArgumentException("DateFilterMode chỉ chấp nhận created hoặc period.", nameof(filter));

        var sortBy = filter.SortBy?.Trim().ToLowerInvariant();
        if (sortBy is not ("approvalrequestid" or "requestcode" or "createdbyname" or "createdbydepartment"
            or "employeecount" or "status" or "createddate"))
            throw new ArgumentException("SortBy không thuộc danh sách cột được phép.", nameof(filter));

        var sortDirection = filter.SortDirection?.Trim().ToLowerInvariant();
        if (sortDirection != "asc" && sortDirection != "desc")
            throw new ArgumentException("SortDirection chỉ chấp nhận asc hoặc desc.", nameof(filter));

        if (filter.PageSize < 1 || filter.PageSize > 100)
            throw new ArgumentOutOfRangeException(nameof(filter.PageSize), "PageSize phải từ 1 đến 100.");
        if (filter.Page < 1 || (long)(filter.Page - 1) * filter.PageSize > int.MaxValue)
            throw new ArgumentOutOfRangeException(nameof(filter.Page), "Page không hợp lệ hoặc vượt phạm vi phân trang.");

        var pageSize = filter.PageSize;
        var page = filter.Page;
        var query = _context.AnnualLeaveWorkerRequests.AsNoTracking()
            .Where(o => !o.ApprovalRequest.IsDeleted && o.ApprovalRequest.CreatedBy == creatorId);

        if (dateFilterMode == "period")
        {
            if (fromDate.HasValue || toDate.HasValue)
            {
                // Hai mốc phải khớp cùng một dòng nghỉ, không ghép từ hai công nhân khác nhau.
                query = query.Where(o => o.AnnualLeaveWorkerDetails.Any(d =>
                    d.FromDate.HasValue && d.ToDate.HasValue
                    && (!fromDate.HasValue || d.ToDate >= fromDate)
                    && (!toDate.HasValue || d.FromDate <= toDate)));
            }
        }
        else
        {
            if (fromDate.HasValue)
                query = query.Where(o => o.ApprovalRequest.CreatedDate >= fromDate.Value);
            if (toDate.HasValue && toDate.Value < DateTime.MaxValue.Date)
            {
                var exclusiveEnd = toDate.Value.AddDays(1);
                query = query.Where(o => o.ApprovalRequest.CreatedDate < exclusiveEnd);
            }
        }

        var search = filter.Search?.Trim();
        if (!string.IsNullOrEmpty(search))
        {
            query = query.Where(o => o.ApprovalRequest.RequestCode.Contains(search)
                || o.AnnualLeaveWorkerDetails.Any(d => d.EmployeeCode.Contains(search)
                    || d.EmployeeName.Contains(search)));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        // Tổng hợp độc lập để không sinh derived table tham chiếu alias của query ngoài.
        var employeeCounts = _context.AnnualLeaveWorkerDetails.AsNoTracking()
            .Where(d => query.Select(r => r.Id).Contains(d.AnnualLeaveWorkerRequestId))
            .Select(d => new { d.AnnualLeaveWorkerRequestId, d.MembershipId })
            .Distinct()
            .GroupBy(d => d.AnnualLeaveWorkerRequestId)
            .Select(group => new { WorkerRequestId = group.Key, EmployeeCount = (int?)group.Count() });

        var rows = from request in query
                   join person in _context.ContactPerson.AsNoTracking()
                       on (long)request.ApprovalRequest.CreatedBy equals person.Id into creators
                   from creator in creators.DefaultIfEmpty()
                   join count in employeeCounts on request.Id equals count.WorkerRequestId into counts
                   from employeeCount in counts.DefaultIfEmpty()
                   select new AnnualLeaveWorkerRequestListItem
                   {
                       WorkerRequestId = request.Id,
                       ApprovalRequestId = request.ApprovalRequestId,
                       RequestCode = request.ApprovalRequest.RequestCode,
                       CreatedByName = creator == null ? string.Empty : creator.FullName ?? string.Empty,
                       CreatedByDepartment = request.CreatedByDepartmentName ?? string.Empty,
                        EmployeeCount = employeeCount.EmployeeCount ?? 0,
                       Status = request.ApprovalRequest.Status,
                       CreatedDate = request.ApprovalRequest.CreatedDate
                   };

        var ascending = sortDirection == "asc";
        var sorted = sortBy switch
        {
            "approvalrequestid" => Sort(rows, o => o.ApprovalRequestId, ascending),
            "requestcode" => Sort(rows, o => o.RequestCode, ascending),
            "createdbyname" => Sort(rows, o => o.CreatedByName, ascending),
            "createdbydepartment" => Sort(rows, o => o.CreatedByDepartment, ascending),
            "employeecount" => Sort(rows, o => o.EmployeeCount, ascending),
            "status" => Sort(rows, o => o.Status, ascending),
            "createddate" => Sort(rows, o => o.CreatedDate, ascending),
            _ => throw new ArgumentException("SortBy không thuộc danh sách cột được phép.", nameof(filter))
        };
        var items = await sorted.ThenByDescending(o => o.ApprovalRequestId)
            .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);

        if (items.Count > 0)
        {
            var requestIds = items.Select(o => o.WorkerRequestId).ToArray();
            var departments = await _context.AnnualLeaveWorkerDetails.AsNoTracking()
                .Where(o => requestIds.Contains(o.AnnualLeaveWorkerRequestId)
                    && o.DepartmentName != null && o.DepartmentName != "")
                .Select(o => new { o.AnnualLeaveWorkerRequestId, o.DepartmentName })
                .Distinct().ToListAsync(cancellationToken);
            var departmentMap = departments.ToLookup(o => o.AnnualLeaveWorkerRequestId);
            foreach (var item in items)
            {
                item.WorkerDepartments = departmentMap[item.WorkerRequestId]
                    .Select(o => o.DepartmentName!.Trim()).Where(o => o.Length > 0)
                    .Distinct().OrderBy(o => o).ToList();
            }
        }

        return new AnnualLeaveWorkerRequestListResult
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public Task<List<AnnualLeaveWorkerRequestExportRow>> GetExportRowsAsync(
        int creatorId, int[] workerRequestIds, CancellationToken cancellationToken = default)
    {
        if (creatorId <= 0) throw new ArgumentOutOfRangeException(nameof(creatorId));
        ArgumentNullException.ThrowIfNull(workerRequestIds);
        return _context.AnnualLeaveWorkerDetails.AsNoTracking()
            .Where(d => workerRequestIds.Contains(d.AnnualLeaveWorkerRequestId)
                && !d.AnnualLeaveWorkerRequest.ApprovalRequest.IsDeleted
                && d.AnnualLeaveWorkerRequest.ApprovalRequest.CreatedBy == creatorId)
            .OrderBy(d => d.EmployeeCode).ThenBy(d => d.FromDate).ThenBy(d => d.FromTime).ThenBy(d => d.Id)
            .Select(d => new AnnualLeaveWorkerRequestExportRow
            {
                WorkerRequestId = d.AnnualLeaveWorkerRequestId,
                Title = d.AnnualLeaveWorkerRequest.ApprovalRequest.Title,
                EmployeeCode = d.EmployeeCode, EmployeeName = d.EmployeeName,
                DepartmentName = d.DepartmentName,
                FromDate = d.FromDate, FromTime = d.FromTime, ToDate = d.ToDate, ToTime = d.ToTime,
                LeaveDays = d.LeaveDays, LeaveType = d.LeaveType, LeaveReason = d.LeaveReason
            }).ToListAsync(cancellationToken);
    }

    private static IOrderedQueryable<AnnualLeaveWorkerRequestListItem> Sort<TKey>(
        IQueryable<AnnualLeaveWorkerRequestListItem> query,
        Expression<Func<AnnualLeaveWorkerRequestListItem, TKey>> key,
        bool ascending)
    {
        return ascending ? query.OrderBy(key) : query.OrderByDescending(key);
    }
}
