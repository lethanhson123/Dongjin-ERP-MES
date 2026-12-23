using Microsoft.Extensions.Logging;

namespace Service.Implement
{
    public class MembershipMenuGroupService : BaseService<MembershipMenuGroup, IMembershipMenuGroupRepository>
        , IMembershipMenuGroupService
    {
        private readonly IMembershipMenuGroupRepository _MembershipMenuGroupRepository;
        private readonly IMembershipMenuGroupDetailService _MembershipMenuGroupDetailService;
        private readonly IMembershipMenuGroupDetailRepository _MembershipMenuGroupDetailRepository;
        private readonly IMembershipMenuService _MembershipMenuService;
        private readonly IMembershipRepository _MembershipRepository;
        private readonly IMembershipCompanyRepository _MembershipCompanyRepository;
        private readonly IMembershipDepartmentRepository _MembershipDepartmentRepository;
        private readonly IMembershipApplicationRepository _MembershipApplicationRepository;
        private readonly IMembershipMenuRepository _MembershipMenuRepository;
        private readonly ILogger<MembershipMenuGroupService> _Logger;

        public MembershipMenuGroupService(
            IMembershipMenuGroupRepository MembershipMenuGroupRepository,
            IMembershipMenuGroupDetailService MembershipMenuGroupDetailService,
            IMembershipMenuGroupDetailRepository MembershipMenuGroupDetailRepository,
            IMembershipMenuService MembershipMenuService,
            IMembershipRepository MembershipRepository,
            IMembershipCompanyRepository MembershipCompanyRepository,
            IMembershipDepartmentRepository MembershipDepartmentRepository,
            IMembershipApplicationRepository MembershipApplicationRepository,
            IMembershipMenuRepository MembershipMenuRepository,
            ILogger<MembershipMenuGroupService> Logger)
            : base(MembershipMenuGroupRepository)
        {
            _MembershipMenuGroupRepository = MembershipMenuGroupRepository;
            _MembershipMenuGroupDetailService = MembershipMenuGroupDetailService;
            _MembershipMenuGroupDetailRepository = MembershipMenuGroupDetailRepository;
            _MembershipMenuService = MembershipMenuService;
            _MembershipRepository = MembershipRepository;
            _MembershipCompanyRepository = MembershipCompanyRepository;
            _MembershipDepartmentRepository = MembershipDepartmentRepository;
            _MembershipApplicationRepository = MembershipApplicationRepository;
            _MembershipMenuRepository = MembershipMenuRepository;
            _Logger = Logger;
        }

        public override async Task<BaseResult<MembershipMenuGroup>> SaveAsync(BaseParameter<MembershipMenuGroup> BaseParameter)
        {
            var result = new BaseResult<MembershipMenuGroup>();

            if (BaseParameter == null || BaseParameter.BaseModel == null)
            {
                result.StatusCode = 400;
                result.Message = "Tên group là bắt buộc.";
                return result;
            }

            var membershipMenuGroup = BaseParameter.BaseModel;
            membershipMenuGroup.Name = membershipMenuGroup.Name?.Trim();

            if (string.IsNullOrEmpty(membershipMenuGroup.Name))
            {
                result.StatusCode = 400;
                result.Message = "Tên group là bắt buộc.";
                return result;
            }

            if (membershipMenuGroup.Name.Length > 200)
            {
                result.StatusCode = 400;
                result.Message = "Tên group không được vượt quá 200 ký tự.";
                return result;
            }

            var normalizedName = membershipMenuGroup.Name.ToLower();
            var existingGroupWithSameName = await GetByCondition(group =>
                group.Name != null && group.Name.ToLower() == normalizedName).FirstOrDefaultAsync();

            if (existingGroupWithSameName != null && existingGroupWithSameName.ID != membershipMenuGroup.ID)
            {
                result.StatusCode = 400;
                result.Message = "Tên group đã tồn tại.";
                return result;
            }

            membershipMenuGroup.Active = membershipMenuGroup.Active ?? true;

            if (membershipMenuGroup.ID > 0)
            {
                var existingGroup = await GetByCondition(group => group.ID == membershipMenuGroup.ID).FirstOrDefaultAsync();
                if (existingGroup == null)
                {
                    result.StatusCode = 404;
                    result.Message = "Không tìm thấy group cần cập nhật.";
                    return result;
                }

                // Giữ lại audit tạo và các giá trị base hiện có khi cập nhật từ form chỉ có Name/Active.
                existingGroup.Name = membershipMenuGroup.Name;
                existingGroup.Active = membershipMenuGroup.Active;
                existingGroup.UpdateUserID = membershipMenuGroup.UpdateUserID;
                existingGroup.UpdateUserCode = membershipMenuGroup.UpdateUserCode;
                existingGroup.UpdateUserName = membershipMenuGroup.UpdateUserName;
                BaseParameter.BaseModel = existingGroup;
                result = await UpdateAsync(BaseParameter);
            }
            else
            {
                result = await AddAsync(BaseParameter);
            }

            return result;
        }

        private async Task<string> BuildUniqueCopyNameAsync(string sourceGroupName)
        {
            var copyName = $"{sourceGroupName.Trim()} - Copy";
            while (await GetByCondition(group =>
                group.Name != null && group.Name.ToLower() == copyName.ToLower()).AnyAsync())
            {
                copyName += " - Copy";
            }

            return copyName;
        }

        public async Task<BaseResult<MembershipMenuGroup>> CopyGroupAsync(
            long sourceGroupID,
            long? currentUserID,
            string? currentUserCode,
            string? currentUserName)
        {
            return await _MembershipMenuGroupRepository
                .CreateExecutionStrategy()
                .ExecuteAsync(() => CopyGroupInTransactionAsync(
                    sourceGroupID,
                    currentUserID,
                    currentUserCode,
                    currentUserName));
        }

        private async Task<BaseResult<MembershipMenuGroup>> CopyGroupInTransactionAsync(
            long sourceGroupID,
            long? currentUserID,
            string? currentUserCode,
            string? currentUserName)
        {
            var result = new BaseResult<MembershipMenuGroup>();
            if (sourceGroupID <= 0)
            {
                result.StatusCode = 400;
                result.Message = "ID group nguồn không hợp lệ.";
                return result;
            }

            await using var transaction = await _MembershipMenuGroupRepository.BeginTransactionAsync();
            try
            {
                var sourceGroup = await GetByCondition(group => group.ID == sourceGroupID)
                    .AsNoTracking()
                    .FirstOrDefaultAsync();
                if (sourceGroup == null)
                {
                    await transaction.RollbackAsync();
                    result.StatusCode = 404;
                    result.Message = "Không tìm thấy group cần sao chép.";
                    return result;
                }

                var copyName = await BuildUniqueCopyNameAsync(sourceGroup.Name ?? string.Empty);
                if (copyName.Length > 200)
                {
                    await transaction.RollbackAsync();
                    result.StatusCode = 400;
                    result.Message = "Tên group sau khi thêm '- Copy' không được vượt quá 200 ký tự.";
                    return result;
                }

                var currentDateTime = DateTime.Now;
                var maximumSortOrder = await GetByCondition(group => true)
                    .Select(group => group.SortOrder)
                    .MaxAsync() ?? 0;
                var copiedGroup = new MembershipMenuGroup
                {
                    ParentID = sourceGroup.ParentID,
                    ParentName = sourceGroup.ParentName,
                    CreateDate = currentDateTime,
                    CreateUserID = currentUserID,
                    CreateUserCode = currentUserCode,
                    CreateUserName = currentUserName,
                    UpdateDate = currentDateTime,
                    UpdateUserID = currentUserID,
                    UpdateUserCode = currentUserCode,
                    UpdateUserName = currentUserName,
                    RowVersion = 0,
                    SortOrder = maximumSortOrder + 10,
                    Active = sourceGroup.Active,
                    Code = sourceGroup.Code,
                    Name = copyName,
                    Display = sourceGroup.Display,
                    Description = sourceGroup.Description,
                    Note = sourceGroup.Note,
                    FileName = sourceGroup.FileName,
                    CompanyID = sourceGroup.CompanyID,
                    CompanyName = sourceGroup.CompanyName
                };

                var groupSaveResult = await SaveAsync(new BaseParameter<MembershipMenuGroup>
                {
                    BaseModel = copiedGroup
                });
                if (groupSaveResult.StatusCode != 200
                    || groupSaveResult.BaseModel == null
                    || groupSaveResult.BaseModel.ID <= 0
                    || groupSaveResult.Count.GetValueOrDefault() <= 0)
                {
                    await transaction.RollbackAsync();
                    return groupSaveResult;
                }

                var sourceDetailList = await _MembershipMenuGroupDetailRepository
                    .GetByCondition(detail => detail.ParentID == sourceGroupID)
                    .AsNoTracking()
                    .ToListAsync();
                var copiedDetailList = sourceDetailList.Select(sourceDetail => new MembershipMenuGroupDetail
                {
                    ParentID = groupSaveResult.BaseModel.ID,
                    ParentName = groupSaveResult.BaseModel.Name,
                    CreateDate = currentDateTime,
                    CreateUserID = currentUserID,
                    CreateUserCode = currentUserCode,
                    CreateUserName = currentUserName,
                    UpdateDate = currentDateTime,
                    UpdateUserID = currentUserID,
                    UpdateUserCode = currentUserCode,
                    UpdateUserName = currentUserName,
                    RowVersion = 0,
                    SortOrder = sourceDetail.SortOrder,
                    Active = sourceDetail.Active,
                    Code = sourceDetail.Code,
                    Name = sourceDetail.Name,
                    Display = sourceDetail.Display,
                    Description = sourceDetail.Description,
                    Note = sourceDetail.Note,
                    FileName = sourceDetail.FileName,
                    CompanyID = sourceDetail.CompanyID,
                    CompanyName = sourceDetail.CompanyName,
                    CategoryDepartmentID = sourceDetail.CategoryDepartmentID,
                    CategoryDepartmentName = sourceDetail.CategoryDepartmentName,
                    ApplicationID = sourceDetail.ApplicationID,
                    ApplicationName = sourceDetail.ApplicationName,
                    CategoryMenuID = sourceDetail.CategoryMenuID,
                    CategoryMenuName = sourceDetail.CategoryMenuName,
                    RoleID = sourceDetail.RoleID,
                    RoleName = sourceDetail.RoleName
                }).ToList();

                if (copiedDetailList.Count > 0)
                {
                    var copiedDetailCount = await _MembershipMenuGroupDetailRepository
                        .AddRangeAsync(copiedDetailList);
                    if (copiedDetailCount <= 0)
                    {
                        await transaction.RollbackAsync();
                        result.StatusCode = 500;
                        result.Message = "Không thể sao chép quyền của group.";
                        return result;
                    }
                }

                await transaction.CommitAsync();
                result.StatusCode = 200;
                result.Message = "Sao chép group thành công.";
                result.BaseModel = groupSaveResult.BaseModel;
                result.Count = 1;
                return result;
            }
            catch (Exception exception)
            {
                await transaction.RollbackAsync();
                result.StatusCode = 500;
                result.Message = exception.Message;
                return result;
            }
        }

        public async Task<BaseResult<MembershipMenuGroup>> SaveWithPermissionsAsync(
            MembershipMenuGroupSaveParameter? Request)
        {
            return await _MembershipMenuGroupRepository
                .CreateExecutionStrategy()
                .ExecuteAsync(() => SaveWithPermissionsInTransactionAsync(Request));
        }

        private async Task<BaseResult<MembershipMenuGroup>> SaveWithPermissionsInTransactionAsync(
            MembershipMenuGroupSaveParameter? Request)
        {
            var result = new BaseResult<MembershipMenuGroup>();

            if (Request?.BaseModel == null)
            {
                result.StatusCode = 400;
                result.Message = "Thông tin group không hợp lệ.";
                return result;
            }

            var isExistingGroup = Request.BaseModel.ID > 0;
            string? oldGroupName = null;
            if (isExistingGroup)
            {
                var currentGroupInDb = await GetByCondition(g => g.ID == Request.BaseModel.ID)
                    .AsNoTracking()
                    .FirstOrDefaultAsync();
                oldGroupName = currentGroupInDb?.Name;
            }

            await using var transaction = await _MembershipMenuGroupRepository.BeginTransactionAsync();
            try
            {
                var groupSaveResult = await SaveAsync(Request);

                if (groupSaveResult.StatusCode != 200
                    || groupSaveResult.BaseModel == null
                    || groupSaveResult.BaseModel.ID <= 0
                    || groupSaveResult.Count.GetValueOrDefault() <= 0)
                {
                    await transaction.RollbackAsync();
                    return groupSaveResult;
                }

                var companyPermissionParameter = new BaseParameter<MembershipMenuGroupDetail>
                {
                    BaseModel = new MembershipMenuGroupDetail
                    {
                        ParentID = groupSaveResult.BaseModel.ID,
                        CreateUserID = Request.BaseModel.CreateUserID,
                        CreateUserCode = Request.BaseModel.CreateUserCode,
                        CreateUserName = Request.BaseModel.CreateUserName,
                        UpdateUserID = Request.BaseModel.UpdateUserID,
                        UpdateUserCode = Request.BaseModel.UpdateUserCode,
                        UpdateUserName = Request.BaseModel.UpdateUserName
                    },
                    ListID = Request.ListID
                };

                var companyPermissionResult = await _MembershipMenuGroupDetailService
                    .SyncCompanyPermissionsAsync(companyPermissionParameter);

                if (companyPermissionResult.StatusCode != 200)
                {
                    await transaction.RollbackAsync();
                    result.StatusCode = companyPermissionResult.StatusCode;
                    result.Message = companyPermissionResult.Message;
                    return result;
                }

                var departmentPermissionParameter = new BaseParameter<MembershipMenuGroupDetail>
                {
                    BaseModel = new MembershipMenuGroupDetail
                    {
                        ParentID = groupSaveResult.BaseModel.ID,
                        CreateUserID = Request.BaseModel.CreateUserID,
                        CreateUserCode = Request.BaseModel.CreateUserCode,
                        CreateUserName = Request.BaseModel.CreateUserName,
                        UpdateUserID = Request.BaseModel.UpdateUserID,
                        UpdateUserCode = Request.BaseModel.UpdateUserCode,
                        UpdateUserName = Request.BaseModel.UpdateUserName
                    },
                    ListID01 = Request.ListID01
                };

                var departmentPermissionResult = await _MembershipMenuGroupDetailService
                    .SyncDepartmentPermissionsAsync(departmentPermissionParameter);

                if (departmentPermissionResult.StatusCode != 200)
                {
                    await transaction.RollbackAsync();
                    result.StatusCode = departmentPermissionResult.StatusCode;
                    result.Message = departmentPermissionResult.Message;
                    return result;
                }

                var applicationPermissionParameter = new BaseParameter<MembershipMenuGroupDetail>
                {
                    BaseModel = new MembershipMenuGroupDetail
                    {
                        ParentID = groupSaveResult.BaseModel.ID,
                        CreateUserID = Request.BaseModel.CreateUserID,
                        CreateUserCode = Request.BaseModel.CreateUserCode,
                        CreateUserName = Request.BaseModel.CreateUserName,
                        UpdateUserID = Request.BaseModel.UpdateUserID,
                        UpdateUserCode = Request.BaseModel.UpdateUserCode,
                        UpdateUserName = Request.BaseModel.UpdateUserName
                    },
                    ListID02 = Request.ListID02
                };

                var applicationPermissionResult = await _MembershipMenuGroupDetailService
                    .SyncApplicationPermissionsAsync(applicationPermissionParameter);

                if (applicationPermissionResult.StatusCode != 200)
                {
                    await transaction.RollbackAsync();
                    result.StatusCode = applicationPermissionResult.StatusCode;
                    result.Message = applicationPermissionResult.Message;
                    return result;
                }

                var menuPermissionParameter = new BaseParameter<MembershipMenuGroupDetail>
                {
                    BaseModel = new MembershipMenuGroupDetail
                    {
                        ParentID = groupSaveResult.BaseModel.ID,
                        CreateUserID = Request.BaseModel.CreateUserID,
                        CreateUserCode = Request.BaseModel.CreateUserCode,
                        CreateUserName = Request.BaseModel.CreateUserName,
                        UpdateUserID = Request.BaseModel.UpdateUserID,
                        UpdateUserCode = Request.BaseModel.UpdateUserCode,
                        UpdateUserName = Request.BaseModel.UpdateUserName
                    },
                    ListID03 = Request.ListID03
                };

                var menuPermissionResult = await _MembershipMenuGroupDetailService
                    .SyncMenuPermissionsAsync(menuPermissionParameter);

                if (menuPermissionResult.StatusCode != 200)
                {
                    await transaction.RollbackAsync();
                    result.StatusCode = menuPermissionResult.StatusCode;
                    result.Message = menuPermissionResult.Message;
                    return result;
                }

                var externalRolePermissionParameter = new BaseParameter<MembershipMenuGroupDetail>
                {
                    BaseModel = new MembershipMenuGroupDetail
                    {
                        ParentID = groupSaveResult.BaseModel.ID,
                        CreateUserID = Request.BaseModel.UpdateUserID ?? Request.BaseModel.CreateUserID,
                        CreateUserCode = Request.BaseModel.UpdateUserCode ?? Request.BaseModel.CreateUserCode,
                        CreateUserName = Request.BaseModel.UpdateUserName ?? Request.BaseModel.CreateUserName,
                        UpdateUserID = Request.BaseModel.UpdateUserID ?? Request.BaseModel.CreateUserID,
                        UpdateUserCode = Request.BaseModel.UpdateUserCode ?? Request.BaseModel.CreateUserCode,
                        UpdateUserName = Request.BaseModel.UpdateUserName ?? Request.BaseModel.CreateUserName
                    },
                    List = Request.ExternalRolePermissions ?? new List<MembershipMenuGroupDetail>()
                };

                var externalRolePermissionResult = await _MembershipMenuGroupDetailService
                    .SyncExternalRolePermissionsAsync(externalRolePermissionParameter);

                if (externalRolePermissionResult.StatusCode != 200)
                {
                    await transaction.RollbackAsync();
                    result.StatusCode = externalRolePermissionResult.StatusCode;
                    result.Message = externalRolePermissionResult.Message;
                    return result;
                }

                // 1. Kiểm tra xem quyền của Group có thực sự thay đổi không
                var totalPermissionChanges = (companyPermissionResult.Count ?? 0)
                    + (departmentPermissionResult.Count ?? 0)
                    + (applicationPermissionResult.Count ?? 0)
                    + (menuPermissionResult.Count ?? 0);

                // 2. Nếu tên Group thay đổi -> đồng bộ tên mới cho tất cả Member thuộc Group
                bool hasNameChanged = isExistingGroup
                    && !string.Equals(oldGroupName, groupSaveResult.BaseModel.Name, StringComparison.OrdinalIgnoreCase);

                if (hasNameChanged)
                {
                    var assignedMemberList = await _MembershipRepository
                        .GetByCondition(m => m.MembershipMenuGroupID == groupSaveResult.BaseModel.ID)
                        .ToListAsync();

                    if (assignedMemberList.Count > 0)
                    {
                        var currentDateTime = DateTime.Now;
                        foreach (var member in assignedMemberList)
                        {
                            member.MembershipMenuGroupName = groupSaveResult.BaseModel.Name;
                            member.UpdateDate = currentDateTime;
                            member.UpdateUserID = Request.BaseModel.UpdateUserID;
                            member.UpdateUserCode = Request.BaseModel.UpdateUserCode;
                            member.UpdateUserName = Request.BaseModel.UpdateUserName;
                            member.RowVersion = (member.RowVersion ?? 0) + 1;
                        }

                        var updatedMemberCount = await _MembershipRepository.UpdateRangeAsync(assignedMemberList);
                        if (updatedMemberCount <= 0)
                        {
                            await transaction.RollbackAsync();
                            result.StatusCode = 500;
                            result.Message = "Không thể cập nhật tên group cho các member liên kết.";
                            return result;
                        }
                    }
                }

                // 3. CHỈ KHI bộ quyền của Group thực sự thay đổi mới lan truyền ghi đè quyền các member liên kết
                if (isExistingGroup && totalPermissionChanges > 0)
                {
                    var syncMemberPermissionResult = await SyncPermissionsToAssignedMembersAsync(
                        groupSaveResult.BaseModel.ID,
                        Request.BaseModel.UpdateUserID,
                        Request.BaseModel.UpdateUserCode,
                        Request.BaseModel.UpdateUserName);

                    if (syncMemberPermissionResult.StatusCode != 200)
                    {
                        await transaction.RollbackAsync();
                        result.StatusCode = syncMemberPermissionResult.StatusCode;
                        result.Message = syncMemberPermissionResult.Message;
                        return result;
                    }
                }

                await transaction.CommitAsync();
                if (isExistingGroup && (externalRolePermissionResult.Count ?? 0) > 0)
                {
                    await SyncExternalRolePermissionsToAssignedMembersAsync(
                        groupSaveResult.BaseModel.ID,
                        Request.BaseModel.UpdateUserCode ?? Request.BaseModel.CreateUserCode);
                }

                return groupSaveResult;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                result.StatusCode = 500;
                result.Message = ex.Message;
                return result;
            }
        }

        /// <summary>
        /// Bổ sung 4 loại quyền (Company, Department, Application, Menu) đang Active của Group sang Membership.
        /// Quyền đã có của member nhưng không thuộc Group được giữ nguyên.
        /// </summary>
        public async Task<BaseResult<Membership>> SyncPermissionsToMembershipAsync(
            long membershipID,
            long? membershipMenuGroupID,
            long? updateUserID = null,
            string? updateUserCode = null,
            string? updateUserName = null,
            Membership? existingMembership = null)
        {
            var result = new BaseResult<Membership>();

            if (membershipID <= 0)
            {
                result.StatusCode = 400;
                result.Message = "ID membership không hợp lệ.";
                return result;
            }

            var membership = existingMembership
                ?? await _MembershipRepository.GetByCondition(o => o.ID == membershipID).FirstOrDefaultAsync();

            if (membership == null)
            {
                result.StatusCode = 404;
                result.Message = "Không tìm thấy membership cần đồng bộ quyền.";
                return result;
            }

            var membershipParentName = $"{membership.Code}-{membership.Name}";
            var currentDateTime = DateTime.Now;

            // 1. Nạp danh sách quyền đang Active của Group (nếu có Group).
            var listGroupDetail = new List<MembershipMenuGroupDetail>();
            if (membershipMenuGroupID.HasValue && membershipMenuGroupID.Value > 0)
            {
                listGroupDetail = await _MembershipMenuGroupDetailRepository.GetByCondition(o =>
                    o.ParentID == membershipMenuGroupID.Value && o.Active == true).ToListAsync();
            }

            // Gom nhóm quyền active theo từng loại
            var activeCompanyMap = listGroupDetail
                .Where(o => o.CompanyID.HasValue && o.CategoryDepartmentID == null && o.ApplicationID == null && o.CategoryMenuID == null)
                .GroupBy(o => o.CompanyID!.Value)
                .ToDictionary(g => g.Key, g => g.First());

            var activeDepartmentMap = listGroupDetail
                .Where(o => o.CategoryDepartmentID.HasValue && o.ApplicationID == null && o.CategoryMenuID == null)
                .GroupBy(o => o.CategoryDepartmentID!.Value)
                .ToDictionary(g => g.Key, g => g.First());

            var activeApplicationMap = listGroupDetail
                .Where(o => o.ApplicationID.HasValue && o.CategoryMenuID == null && !o.RoleID.HasValue)
                .GroupBy(o => o.ApplicationID!.Value)
                .ToDictionary(g => g.Key, g => g.First());

            var activeMenuMap = listGroupDetail
                .Where(o => o.CategoryMenuID.HasValue)
                .GroupBy(o => o.CategoryMenuID!.Value)
                .ToDictionary(g => g.Key, g => g.First());

            // 2. Bổ sung quyền Company
            var listMembershipCompany = await _MembershipCompanyRepository.GetByCondition(o => o.ParentID == membershipID).ToListAsync();
            var listMembershipCompanyAdd = new List<MembershipCompany>();
            var listMembershipCompanyUpdate = new List<MembershipCompany>();
            var setExistingCompanyID = new HashSet<long>();

            foreach (var existingCompany in listMembershipCompany)
            {
                if (!existingCompany.CompanyID.HasValue) continue;
                setExistingCompanyID.Add(existingCompany.CompanyID.Value);

                if (activeCompanyMap.ContainsKey(existingCompany.CompanyID.Value) && existingCompany.Active != true)
                {
                    existingCompany.Active = true;
                    existingCompany.UpdateDate = currentDateTime;
                    existingCompany.UpdateUserID = updateUserID;
                    existingCompany.UpdateUserCode = updateUserCode;
                    existingCompany.UpdateUserName = updateUserName;
                    existingCompany.RowVersion = (existingCompany.RowVersion ?? 0) + 1;
                    listMembershipCompanyUpdate.Add(existingCompany);
                }
            }

            foreach (var groupCompany in activeCompanyMap.Values)
            {
                if (!groupCompany.CompanyID.HasValue || setExistingCompanyID.Contains(groupCompany.CompanyID.Value))
                {
                    continue;
                }

                listMembershipCompanyAdd.Add(new MembershipCompany
                {
                    ParentID = membershipID,
                    ParentName = membershipParentName,
                    CompanyID = groupCompany.CompanyID,
                    CompanyName = groupCompany.CompanyName,
                    SortOrder = groupCompany.SortOrder,
                    Active = true,
                    CreateDate = currentDateTime,
                    CreateUserID = updateUserID,
                    CreateUserCode = updateUserCode,
                    CreateUserName = updateUserName,
                    UpdateDate = currentDateTime,
                    UpdateUserID = updateUserID,
                    UpdateUserCode = updateUserCode,
                    UpdateUserName = updateUserName
                });
            }

            if (listMembershipCompanyAdd.Count > 0)
            {
                var addedCount = await _MembershipCompanyRepository.AddRangeAsync(listMembershipCompanyAdd);
                if (addedCount <= 0)
                {
                    result.StatusCode = 500;
                    result.Message = "Không thể thêm quyền Company cho member.";
                    return result;
                }
            }

            if (listMembershipCompanyUpdate.Count > 0)
            {
                var updatedCount = await _MembershipCompanyRepository.UpdateRangeAsync(listMembershipCompanyUpdate);
                if (updatedCount <= 0)
                {
                    result.StatusCode = 500;
                    result.Message = "Không thể cập nhật quyền Company cho member.";
                    return result;
                }
            }

            // 3. Bổ sung quyền Department
            var listMembershipDepartment = await _MembershipDepartmentRepository.GetByCondition(o => o.ParentID == membershipID).ToListAsync();
            var listMembershipDepartmentAdd = new List<MembershipDepartment>();
            var listMembershipDepartmentUpdate = new List<MembershipDepartment>();
            var setExistingDepartmentID = new HashSet<long>();

            foreach (var existingDept in listMembershipDepartment)
            {
                if (!existingDept.CategoryDepartmentID.HasValue) continue;
                setExistingDepartmentID.Add(existingDept.CategoryDepartmentID.Value);

                if (activeDepartmentMap.ContainsKey(existingDept.CategoryDepartmentID.Value) && existingDept.Active != true)
                {
                    existingDept.Active = true;
                    existingDept.UpdateDate = currentDateTime;
                    existingDept.UpdateUserID = updateUserID;
                    existingDept.UpdateUserCode = updateUserCode;
                    existingDept.UpdateUserName = updateUserName;
                    existingDept.RowVersion = (existingDept.RowVersion ?? 0) + 1;
                    listMembershipDepartmentUpdate.Add(existingDept);
                }
            }

            foreach (var groupDept in activeDepartmentMap.Values)
            {
                if (!groupDept.CategoryDepartmentID.HasValue || setExistingDepartmentID.Contains(groupDept.CategoryDepartmentID.Value))
                {
                    continue;
                }

                listMembershipDepartmentAdd.Add(new MembershipDepartment
                {
                    ParentID = membershipID,
                    ParentName = membershipParentName,
                    CategoryDepartmentID = groupDept.CategoryDepartmentID,
                    CategoryDepartmentName = groupDept.CategoryDepartmentName,
                    CompanyID = groupDept.CompanyID,
                    CompanyName = groupDept.CompanyName,
                    SortOrder = groupDept.SortOrder,
                    Active = true,
                    CreateDate = currentDateTime,
                    CreateUserID = updateUserID,
                    CreateUserCode = updateUserCode,
                    CreateUserName = updateUserName,
                    UpdateDate = currentDateTime,
                    UpdateUserID = updateUserID,
                    UpdateUserCode = updateUserCode,
                    UpdateUserName = updateUserName
                });
            }

            if (listMembershipDepartmentAdd.Count > 0)
            {
                var addedCount = await _MembershipDepartmentRepository.AddRangeAsync(listMembershipDepartmentAdd);
                if (addedCount <= 0)
                {
                    result.StatusCode = 500;
                    result.Message = "Không thể thêm quyền Department cho member.";
                    return result;
                }
            }

            if (listMembershipDepartmentUpdate.Count > 0)
            {
                var updatedCount = await _MembershipDepartmentRepository.UpdateRangeAsync(listMembershipDepartmentUpdate);
                if (updatedCount <= 0)
                {
                    result.StatusCode = 500;
                    result.Message = "Không thể cập nhật quyền Department cho member.";
                    return result;
                }
            }

            // 4. Bổ sung quyền Application
            var listMembershipApplication = await _MembershipApplicationRepository.GetByCondition(o => o.ParentID == membershipID).ToListAsync();
            var listMembershipApplicationAdd = new List<MembershipApplication>();
            var listMembershipApplicationUpdate = new List<MembershipApplication>();
            var setExistingApplicationID = new HashSet<long>();

            foreach (var existingApp in listMembershipApplication)
            {
                if (!existingApp.ApplicationID.HasValue) continue;
                setExistingApplicationID.Add(existingApp.ApplicationID.Value);

                if (activeApplicationMap.ContainsKey(existingApp.ApplicationID.Value) && existingApp.Active != true)
                {
                    existingApp.Active = true;
                    existingApp.UpdateDate = currentDateTime;
                    existingApp.UpdateUserID = updateUserID;
                    existingApp.UpdateUserCode = updateUserCode;
                    existingApp.UpdateUserName = updateUserName;
                    existingApp.RowVersion = (existingApp.RowVersion ?? 0) + 1;
                    listMembershipApplicationUpdate.Add(existingApp);
                }
            }

            foreach (var groupApp in activeApplicationMap.Values)
            {
                if (!groupApp.ApplicationID.HasValue || setExistingApplicationID.Contains(groupApp.ApplicationID.Value))
                {
                    continue;
                }

                listMembershipApplicationAdd.Add(new MembershipApplication
                {
                    ParentID = membershipID,
                    ParentName = membershipParentName,
                    ApplicationID = groupApp.ApplicationID,
                    ApplicationName = groupApp.ApplicationName,
                    Name = groupApp.Name,
                    Code = groupApp.Code,
                    Description = groupApp.Description,
                    FileName = groupApp.FileName,
                    SortOrder = groupApp.SortOrder,
                    Active = true,
                    CreateDate = currentDateTime,
                    CreateUserID = updateUserID,
                    CreateUserCode = updateUserCode,
                    CreateUserName = updateUserName,
                    UpdateDate = currentDateTime,
                    UpdateUserID = updateUserID,
                    UpdateUserCode = updateUserCode,
                    UpdateUserName = updateUserName
                });
            }

            if (listMembershipApplicationAdd.Count > 0)
            {
                var addedCount = await _MembershipApplicationRepository.AddRangeAsync(listMembershipApplicationAdd);
                if (addedCount <= 0)
                {
                    result.StatusCode = 500;
                    result.Message = "Không thể thêm quyền Application cho member.";
                    return result;
                }
            }

            if (listMembershipApplicationUpdate.Count > 0)
            {
                var updatedCount = await _MembershipApplicationRepository.UpdateRangeAsync(listMembershipApplicationUpdate);
                if (updatedCount <= 0)
                {
                    result.StatusCode = 500;
                    result.Message = "Không thể cập nhật quyền Application cho member.";
                    return result;
                }
            }

            // 5. Bổ sung quyền Menu
            var listMembershipMenu = await _MembershipMenuRepository.GetByCondition(o => o.ParentID == membershipID).ToListAsync();
            var listMembershipMenuAdd = new List<MembershipMenu>();
            var listMembershipMenuUpdate = new List<MembershipMenu>();
            var setExistingMenuID = new HashSet<long>();

            foreach (var existingMenu in listMembershipMenu)
            {
                if (!existingMenu.CategoryMenuID.HasValue) continue;
                setExistingMenuID.Add(existingMenu.CategoryMenuID.Value);

                if (activeMenuMap.ContainsKey(existingMenu.CategoryMenuID.Value) && existingMenu.Active != true)
                {
                    existingMenu.Active = true;
                    existingMenu.UpdateDate = currentDateTime;
                    existingMenu.UpdateUserID = updateUserID;
                    existingMenu.UpdateUserCode = updateUserCode;
                    existingMenu.UpdateUserName = updateUserName;
                    existingMenu.RowVersion = (existingMenu.RowVersion ?? 0) + 1;
                    listMembershipMenuUpdate.Add(existingMenu);
                }
            }

            foreach (var groupMenu in activeMenuMap.Values)
            {
                if (!groupMenu.CategoryMenuID.HasValue || setExistingMenuID.Contains(groupMenu.CategoryMenuID.Value))
                {
                    continue;
                }

                listMembershipMenuAdd.Add(new MembershipMenu
                {
                    ParentID = membershipID,
                    ParentName = membershipParentName,
                    CategoryMenuID = groupMenu.CategoryMenuID,
                    CategoryMenuName = groupMenu.CategoryMenuName,
                    Display = groupMenu.Display,
                    ApplicationID = groupMenu.ApplicationID,
                    SortOrder = groupMenu.SortOrder,
                    Active = true,
                    CreateDate = currentDateTime,
                    CreateUserID = updateUserID,
                    CreateUserCode = updateUserCode,
                    CreateUserName = updateUserName,
                    UpdateDate = currentDateTime,
                    UpdateUserID = updateUserID,
                    UpdateUserCode = updateUserCode,
                    UpdateUserName = updateUserName
                });
            }

            if (listMembershipMenuAdd.Count > 0)
            {
                var addedCount = await _MembershipMenuRepository.AddRangeAsync(listMembershipMenuAdd);
                if (addedCount <= 0)
                {
                    result.StatusCode = 500;
                    result.Message = "Không thể thêm quyền Menu cho member.";
                    return result;
                }
            }

            if (listMembershipMenuUpdate.Count > 0)
            {
                var updatedCount = await _MembershipMenuRepository.UpdateRangeAsync(listMembershipMenuUpdate);
                if (updatedCount <= 0)
                {
                    result.StatusCode = 500;
                    result.Message = "Không thể cập nhật quyền Menu cho member.";
                    return result;
                }
            }

            result.StatusCode = 200;
            result.Message = "Đồng bộ quyền thành công.";
            result.BaseModel = membership;
            result.Count = listMembershipCompanyAdd.Count + listMembershipCompanyUpdate.Count
                + listMembershipDepartmentAdd.Count + listMembershipDepartmentUpdate.Count
                + listMembershipApplicationAdd.Count + listMembershipApplicationUpdate.Count
                + listMembershipMenuAdd.Count + listMembershipMenuUpdate.Count;

            return result;
        }

        public async Task SyncExternalRolePermissionsToMembershipAsync(
            long membershipID,
            long? membershipMenuGroupID,
            string? updateUserCode = null,
            Membership? existingMembership = null)
        {
            if (membershipID <= 0 || !membershipMenuGroupID.HasValue || membershipMenuGroupID.Value <= 0)
            {
                return;
            }

            try
            {
                var membership = existingMembership
                    ?? await _MembershipRepository.GetByCondition(member => member.ID == membershipID)
                        .FirstOrDefaultAsync();
                if (membership == null)
                {
                    _Logger.LogWarning("Không tìm thấy Membership {MembershipID} để đồng bộ Role ngoài.", membershipID);
                    return;
                }

                var activeRolePermissionList = await _MembershipMenuGroupDetailRepository.GetByCondition(permission =>
                    permission.ParentID == membershipMenuGroupID.Value
                    && permission.RoleID.HasValue
                    && permission.Active == true)
                    .ToListAsync();

                await ApplyExternalRolePermissionsToMembershipAsync(
                    membership,
                    activeRolePermissionList,
                    updateUserCode);
            }
            catch (Exception exception)
            {
                _Logger.LogWarning(exception,
                    "Không thể đồng bộ Role ngoài cho Membership {MembershipID}; thao tác lưu ERP vẫn được giữ.",
                    membershipID);
            }
        }

        private async Task SyncExternalRolePermissionsToAssignedMembersAsync(
            long membershipMenuGroupID,
            string? updateUserCode)
        {
            try
            {
                var activeRolePermissionList = await _MembershipMenuGroupDetailRepository.GetByCondition(permission =>
                    permission.ParentID == membershipMenuGroupID
                    && permission.RoleID.HasValue
                    && permission.Active == true)
                    .ToListAsync();
                if (activeRolePermissionList.Count == 0)
                {
                    return;
                }

                var assignedMemberList = await _MembershipRepository
                    .GetByCondition(member => member.MembershipMenuGroupID == membershipMenuGroupID)
                    .ToListAsync();

                foreach (var member in assignedMemberList)
                {
                    await ApplyExternalRolePermissionsToMembershipAsync(
                        member,
                        activeRolePermissionList,
                        updateUserCode);
                }
            }
            catch (Exception exception)
            {
                _Logger.LogWarning(exception,
                    "Không thể đồng bộ Role ngoài cho các thành viên của Group {MembershipMenuGroupID}; thao tác lưu ERP vẫn được giữ.",
                    membershipMenuGroupID);
            }
        }

        private async Task ApplyExternalRolePermissionsToMembershipAsync(
            Membership membership,
            List<MembershipMenuGroupDetail> activeRolePermissionList,
            string? updateUserCode)
        {
            if (string.IsNullOrWhiteSpace(membership.UserName))
            {
                _Logger.LogInformation(
                    "Bỏ qua đồng bộ Role ngoài vì Membership {MembershipID} không có UserName.",
                    membership.ID);
                return;
            }

            foreach (var rolePermission in activeRolePermissionList)
            {
                if (!rolePermission.ApplicationID.HasValue || !rolePermission.RoleID.HasValue)
                {
                    continue;
                }

                var updateResult = await _MembershipMenuService.UpdateExternalRoleAsync(
                    rolePermission.ApplicationID.Value,
                    membership.UserName,
                    rolePermission.RoleID.Value,
                    updateUserCode ?? membership.UserName,
                    membership.Name);

                if (updateResult.StatusCode == 200)
                {
                    continue;
                }

                if (updateResult.StatusCode == 404)
                {
                    _Logger.LogInformation(
                        "Bỏ qua đồng bộ Role ngoài cho {UserName}, ApplicationID {ApplicationID}: {Message}",
                        membership.UserName,
                        rolePermission.ApplicationID,
                        updateResult.Message);
                    continue;
                }

                _Logger.LogWarning(
                    "Đồng bộ Role ngoài thất bại cho {UserName}, ApplicationID {ApplicationID}: {Message}",
                    membership.UserName,
                    rolePermission.ApplicationID,
                    updateResult.Message);
            }
        }

        public async Task<BaseResult<MembershipMenuGroup>> SyncPermissionsToAssignedMembersAsync(
            long membershipMenuGroupID,
            long? updateUserID = null,
            string? updateUserCode = null,
            string? updateUserName = null)
        {
            var result = new BaseResult<MembershipMenuGroup>();

            if (membershipMenuGroupID <= 0)
            {
                result.StatusCode = 400;
                result.Message = "ID group không hợp lệ.";
                return result;
            }

            var assignedMemberList = await _MembershipRepository
                .GetByCondition(member => member.MembershipMenuGroupID == membershipMenuGroupID)
                .ToListAsync();

            var totalChangedCount = 0;
            foreach (var member in assignedMemberList)
            {
                var syncResult = await SyncPermissionsToMembershipAsync(
                    member.ID,
                    membershipMenuGroupID,
                    updateUserID,
                    updateUserCode,
                    updateUserName,
                    member);

                if (syncResult.StatusCode != 200)
                {
                    result.StatusCode = syncResult.StatusCode;
                    result.Message = $"Lỗi khi đồng bộ quyền cho member {member.UserName ?? member.ID.ToString()}: {syncResult.Message}";
                    return result;
                }

                totalChangedCount += syncResult.Count ?? 0;
            }

            result.StatusCode = 200;
            result.Message = "Đồng bộ quyền cho các member trong group thành công.";
            result.Count = totalChangedCount;
            return result;
        }
    }
}
