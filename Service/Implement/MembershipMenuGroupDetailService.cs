namespace Service.Implement
{
    public class MembershipMenuGroupDetailService : BaseService<MembershipMenuGroupDetail, IMembershipMenuGroupDetailRepository>
    , IMembershipMenuGroupDetailService
    {
        private readonly IMembershipMenuGroupDetailRepository _MembershipMenuGroupDetailRepository;
        private readonly ICompanyRepository _CompanyRepository;
        private readonly ICategoryDepartmentRepository _CategoryDepartmentRepository;
        private readonly IApplicationRepository _ApplicationRepository;
        private readonly ICategoryMenuRepository _CategoryMenuRepository;
        public MembershipMenuGroupDetailService(IMembershipMenuGroupDetailRepository MembershipMenuGroupDetailRepository
            , ICompanyRepository CompanyRepository
            , ICategoryDepartmentRepository CategoryDepartmentRepository
            , IApplicationRepository ApplicationRepository
            , ICategoryMenuRepository CategoryMenuRepository
            ) : base(MembershipMenuGroupDetailRepository)
        {
            _MembershipMenuGroupDetailRepository = MembershipMenuGroupDetailRepository;
            _CompanyRepository = CompanyRepository;
            _CategoryDepartmentRepository = CategoryDepartmentRepository;
            _ApplicationRepository = ApplicationRepository;
            _CategoryMenuRepository = CategoryMenuRepository;
        }

        public async Task<BaseResult<MembershipMenuGroupDetail>> GetCompanyPermissionByParentIDToListAsync(
            BaseParameter<MembershipMenuGroupDetail> BaseParameter)
        {
            var result = new BaseResult<MembershipMenuGroupDetail>();
            long? parentID = BaseParameter?.BaseModel?.ParentID ?? BaseParameter?.ParentID;

            if (!parentID.HasValue || parentID.Value <= 0)
            {
                result.StatusCode = 400;
                result.Message = "ParentID của group không hợp lệ.";
                return result;
            }

            var companyPermissionList = await GetByCondition(detail =>
                detail.ParentID == parentID.Value
                && detail.CompanyID.HasValue
                && detail.CategoryDepartmentID == null
                && detail.ApplicationID == null
                && detail.CategoryMenuID == null)
                .OrderBy(detail => detail.CompanyName)
                .ThenBy(detail => detail.CompanyID)
                .ToListAsync();
            result.List = companyPermissionList;
            result.Count = companyPermissionList.Count;
            return result;
        }

        public async Task<BaseResult<MembershipMenuGroupDetail>> GetDepartmentPermissionByParentIDToListAsync(
            BaseParameter<MembershipMenuGroupDetail> BaseParameter)
        {
            var result = new BaseResult<MembershipMenuGroupDetail>();
            long? parentID = BaseParameter?.BaseModel?.ParentID ?? BaseParameter?.ParentID;

            if (!parentID.HasValue || parentID.Value <= 0)
            {
                result.StatusCode = 400;
                result.Message = "ParentID của group không hợp lệ.";
                return result;
            }

            var departmentPermissionList = await GetByCondition(detail =>
                detail.ParentID == parentID.Value
                && detail.CategoryDepartmentID.HasValue
                && detail.ApplicationID == null
                && detail.CategoryMenuID == null)
                .OrderBy(detail => detail.CategoryDepartmentName)
                .ThenBy(detail => detail.CategoryDepartmentID)
                .ToListAsync();
            result.List = departmentPermissionList;
            result.Count = departmentPermissionList.Count;
            return result;
        }

        public async Task<BaseResult<MembershipMenuGroupDetail>> GetApplicationPermissionByParentIDToListAsync(
            BaseParameter<MembershipMenuGroupDetail> BaseParameter)
        {
            var result = new BaseResult<MembershipMenuGroupDetail>();
            long? parentID = BaseParameter?.BaseModel?.ParentID ?? BaseParameter?.ParentID;

            if (!parentID.HasValue || parentID.Value <= 0)
            {
                result.StatusCode = 400;
                result.Message = "ParentID của group không hợp lệ.";
                return result;
            }

            var applicationPermissionList = await GetByCondition(detail =>
                detail.ParentID == parentID.Value
                && detail.ApplicationID.HasValue
                && detail.CategoryMenuID == null
                && !detail.RoleID.HasValue)
                .OrderBy(detail => detail.ApplicationName)
                .ThenBy(detail => detail.ApplicationID)
                .ToListAsync();
            result.List = applicationPermissionList;
            result.Count = applicationPermissionList.Count;
            return result;
        }

        public async Task<BaseResult<MembershipMenuGroupDetail>> GetMenuPermissionByParentIDToListAsync(
            BaseParameter<MembershipMenuGroupDetail> BaseParameter)
        {
            var result = new BaseResult<MembershipMenuGroupDetail>();
            long? parentID = BaseParameter?.BaseModel?.ParentID ?? BaseParameter?.ParentID;

            if (!parentID.HasValue || parentID.Value <= 0)
            {
                result.StatusCode = 400;
                result.Message = "ParentID của group không hợp lệ.";
                return result;
            }

            // Quyền Menu nhận diện bằng CategoryMenuID; đọc toàn bộ Menu của group,
            // không lọc theo Application đang xem trên dropdown.
            var menuPermissionList = await GetByCondition(detail =>
                detail.ParentID == parentID.Value
                && detail.CategoryMenuID.HasValue)
                .OrderBy(detail => detail.ApplicationName)
                .ThenBy(detail => detail.SortOrder)
                .ToListAsync();
            result.List = menuPermissionList;
            result.Count = menuPermissionList.Count;
            return result;
        }

        public async Task<BaseResult<MembershipMenuGroupDetail>> GetExternalRolePermissionByParentIDToListAsync(
            BaseParameter<MembershipMenuGroupDetail> BaseParameter)
        {
            var result = new BaseResult<MembershipMenuGroupDetail>();
            long? parentID = BaseParameter?.BaseModel?.ParentID ?? BaseParameter?.ParentID;

            if (!parentID.HasValue || parentID.Value <= 0)
            {
                result.StatusCode = 400;
                result.Message = "ParentID của group không hợp lệ.";
                return result;
            }

            var externalRolePermissionList = await GetByCondition(detail =>
                detail.ParentID == parentID.Value
                && detail.RoleID.HasValue
                && detail.Active == true)
                .OrderBy(detail => detail.ApplicationID)
                .ToListAsync();

            result.List = externalRolePermissionList;
            result.Count = externalRolePermissionList.Count;
            return result;
        }

        public async Task<BaseResult<MembershipMenuGroupDetail>> SyncExternalRolePermissionsAsync(
            BaseParameter<MembershipMenuGroupDetail> BaseParameter)
        {
            var result = new BaseResult<MembershipMenuGroupDetail>();
            long? parentID = BaseParameter?.BaseModel?.ParentID ?? BaseParameter?.ParentID;

            if (!parentID.HasValue || parentID.Value <= 0)
            {
                result.StatusCode = 400;
                result.Message = "ParentID của group không hợp lệ.";
                return result;
            }

            var allowedApplicationIDs = new HashSet<long> { 14, 16, 18 };
            var selectedRolePermissionList = BaseParameter?.List ?? new List<MembershipMenuGroupDetail>();
            if (selectedRolePermissionList.Any(permission =>
                !permission.ApplicationID.HasValue
                || !allowedApplicationIDs.Contains(permission.ApplicationID.Value)
                || !permission.RoleID.HasValue
                || permission.RoleID.Value <= 0))
            {
                result.StatusCode = 400;
                result.Message = "Thông tin nhóm quyền ngoài không hợp lệ.";
                return result;
            }

            if (selectedRolePermissionList
                .GroupBy(permission => permission.ApplicationID)
                .Any(applicationPermissions => applicationPermissions.Count() > 1))
            {
                result.StatusCode = 400;
                result.Message = "Mỗi ứng dụng chỉ được chọn một nhóm quyền.";
                return result;
            }

            if (selectedRolePermissionList.Any(permission =>
                (permission.RoleName?.Length ?? 0) > 200
                || (permission.Code?.Length ?? 0) > 200
                || (permission.ApplicationName?.Length ?? 0) > 200))
            {
                result.StatusCode = 400;
                result.Message = "Thông tin nhóm quyền không được vượt quá 200 ký tự.";
                return result;
            }

            var selectedRoleByApplicationID = selectedRolePermissionList
                .ToDictionary(permission => permission.ApplicationID!.Value);
            var existingRolePermissionList = await GetByCondition(detail =>
                detail.ParentID == parentID.Value
                && detail.RoleID.HasValue)
                .ToListAsync();

            var auditModel = BaseParameter?.BaseModel;
            var updateUserID = BaseParameter?.UpdateUserID
                ?? BaseParameter?.CreateUserID
                ?? auditModel?.UpdateUserID
                ?? auditModel?.CreateUserID;
            var updateUserCode = BaseParameter?.UpdateUserCode
                ?? BaseParameter?.CreateUserCode
                ?? auditModel?.UpdateUserCode
                ?? auditModel?.CreateUserCode;
            var updateUserName = BaseParameter?.UpdateUserName
                ?? BaseParameter?.CreateUserName
                ?? auditModel?.UpdateUserName
                ?? auditModel?.CreateUserName;
            var changedRolePermissionList = new List<MembershipMenuGroupDetail>();
            var savedApplicationIDs = new HashSet<long>();

            foreach (var existingPermission in existingRolePermissionList)
            {
                MembershipMenuGroupDetail? selectedPermission = null;
                bool shouldBeActive = existingPermission.ApplicationID.HasValue
                    && selectedRoleByApplicationID.TryGetValue(existingPermission.ApplicationID.Value, out selectedPermission)
                    && savedApplicationIDs.Add(existingPermission.ApplicationID.Value);

                var roleID = shouldBeActive ? selectedPermission?.RoleID : existingPermission.RoleID;
                var roleName = shouldBeActive ? selectedPermission?.RoleName : existingPermission.RoleName;
                var roleCode = shouldBeActive ? selectedPermission?.Code : existingPermission.Code;
                var applicationName = shouldBeActive ? selectedPermission?.ApplicationName : existingPermission.ApplicationName;
                bool hasChanged = existingPermission.Active != shouldBeActive
                    || (shouldBeActive && (existingPermission.RoleID != roleID
                        || existingPermission.RoleName != roleName
                        || existingPermission.Code != roleCode
                        || existingPermission.ApplicationName != applicationName));

                if (!hasChanged)
                {
                    continue;
                }

                existingPermission.Active = shouldBeActive;
                if (shouldBeActive)
                {
                    existingPermission.RoleID = roleID;
                    existingPermission.RoleName = roleName;
                    existingPermission.Code = roleCode;
                    existingPermission.ApplicationName = applicationName;
                }
                existingPermission.UpdateUserID = updateUserID;
                existingPermission.UpdateUserCode = updateUserCode;
                existingPermission.UpdateUserName = updateUserName;
                changedRolePermissionList.Add(existingPermission);
            }

            foreach (var selectedPermission in selectedRolePermissionList)
            {
                var applicationID = selectedPermission.ApplicationID!.Value;
                if (savedApplicationIDs.Contains(applicationID))
                {
                    continue;
                }

                changedRolePermissionList.Add(new MembershipMenuGroupDetail
                {
                    ParentID = parentID.Value,
                    ApplicationID = applicationID,
                    ApplicationName = selectedPermission.ApplicationName,
                    RoleID = selectedPermission.RoleID,
                    RoleName = selectedPermission.RoleName,
                    Code = selectedPermission.Code,
                    Active = true,
                    CreateUserID = updateUserID,
                    CreateUserCode = updateUserCode,
                    CreateUserName = updateUserName,
                    UpdateUserID = updateUserID,
                    UpdateUserCode = updateUserCode,
                    UpdateUserName = updateUserName
                });
                savedApplicationIDs.Add(applicationID);
            }

            if (changedRolePermissionList.Count > 0)
            {
                var savedCount = await SavePermissionChangesInBatchAsync(changedRolePermissionList);
                if (savedCount <= 0)
                {
                    result.StatusCode = 500;
                    result.Message = "Không thể lưu nhóm quyền ngoài.";
                    return result;
                }
            }

            result.List = changedRolePermissionList;
            result.Count = changedRolePermissionList.Count;
            return result;
        }

        public async Task<BaseResult<MembershipMenuGroupDetail>> SyncCompanyPermissionsAsync(
            BaseParameter<MembershipMenuGroupDetail> BaseParameter)
        {
            var result = new BaseResult<MembershipMenuGroupDetail>();
            long? parentID = BaseParameter?.BaseModel?.ParentID ?? BaseParameter?.ParentID;

            if (!parentID.HasValue || parentID.Value <= 0)
            {
                result.StatusCode = 400;
                result.Message = "ParentID của group không hợp lệ.";
                return result;
            }

            var selectedCompanyIDs = BaseParameter?.ListID?.Where(companyID => companyID > 0).Distinct().ToList()
                ?? (BaseParameter?.List ?? new List<MembershipMenuGroupDetail>())
                    .Where(detail => detail.CompanyID.HasValue && detail.CompanyID.Value > 0)
                    .Select(detail => detail.CompanyID!.Value)
                    .Distinct()
                    .ToList();

            var companyList = selectedCompanyIDs.Count == 0
                ? new List<Company>()
                : await _CompanyRepository.GetByCondition(company =>
                    company.Active == true && selectedCompanyIDs.Contains(company.ID))
                    .ToListAsync();

            var companyByID = companyList.ToDictionary(company => company.ID);
            var existingCompanyPermissionList = await GetByCondition(detail =>
                detail.ParentID == parentID.Value
                && detail.CompanyID.HasValue
                && detail.CategoryDepartmentID == null
                && detail.ApplicationID == null
                && detail.CategoryMenuID == null)
                .ToListAsync();

            var auditModel = BaseParameter?.BaseModel;
            var updateUserID = BaseParameter?.UpdateUserID
                ?? BaseParameter?.CreateUserID
                ?? auditModel?.UpdateUserID
                ?? auditModel?.CreateUserID;
            var updateUserCode = BaseParameter?.UpdateUserCode
                ?? BaseParameter?.CreateUserCode
                ?? auditModel?.UpdateUserCode
                ?? auditModel?.CreateUserCode;
            var updateUserName = BaseParameter?.UpdateUserName
                ?? BaseParameter?.CreateUserName
                ?? auditModel?.UpdateUserName
                ?? auditModel?.CreateUserName;
            var changedPermissionList = new List<MembershipMenuGroupDetail>();

            foreach (var existingPermission in existingCompanyPermissionList)
            {
                bool shouldBeActive = existingPermission.CompanyID.HasValue
                    && companyByID.ContainsKey(existingPermission.CompanyID.Value);
                string? currentCompanyName = existingPermission.CompanyID.HasValue
                    && companyByID.TryGetValue(existingPermission.CompanyID.Value, out var currentCompany)
                    ? currentCompany.Name
                    : existingPermission.CompanyName;

                bool hasActiveChanged = existingPermission.Active != shouldBeActive;
                bool hasCompanyNameChanged = existingPermission.CompanyName != currentCompanyName;
                if (!hasActiveChanged && !hasCompanyNameChanged)
                {
                    continue;
                }

                existingPermission.Active = shouldBeActive;
                existingPermission.CompanyName = currentCompanyName;
                existingPermission.UpdateUserID = updateUserID;
                existingPermission.UpdateUserCode = updateUserCode;
                existingPermission.UpdateUserName = updateUserName;
                changedPermissionList.Add(existingPermission);
            }

            var existingCompanyIDs = existingCompanyPermissionList
                .Where(detail => detail.CompanyID.HasValue)
                .Select(detail => detail.CompanyID!.Value)
                .ToHashSet();

            foreach (var company in companyList)
            {
                if (existingCompanyIDs.Contains(company.ID))
                {
                    continue;
                }

                changedPermissionList.Add(new MembershipMenuGroupDetail
                {
                    ParentID = parentID.Value,
                    CompanyID = company.ID,
                    CompanyName = company.Name,
                    Active = true,
                    CreateUserID = updateUserID,
                    CreateUserCode = updateUserCode,
                    CreateUserName = updateUserName,
                    UpdateUserID = updateUserID,
                    UpdateUserCode = updateUserCode,
                    UpdateUserName = updateUserName
                });
            }

            if (changedPermissionList.Count > 0)
            {
                var savedCount = await SavePermissionChangesInBatchAsync(changedPermissionList);

                if (savedCount <= 0)
                {
                    result.StatusCode = 500;
                    result.Message = "Không thể lưu quyền Company.";
                    return result;
                }
            }

            result.List = changedPermissionList;
            result.Count = changedPermissionList.Count;
            return result;
        }

        public async Task<BaseResult<MembershipMenuGroupDetail>> SyncDepartmentPermissionsAsync(
            BaseParameter<MembershipMenuGroupDetail> BaseParameter)
        {
            var result = new BaseResult<MembershipMenuGroupDetail>();
            long? parentID = BaseParameter?.BaseModel?.ParentID ?? BaseParameter?.ParentID;

            if (!parentID.HasValue || parentID.Value <= 0)
            {
                result.StatusCode = 400;
                result.Message = "ParentID của group không hợp lệ.";
                return result;
            }

            var selectedDepartmentIDs = BaseParameter?.ListID01?
                .Where(departmentID => departmentID > 0)
                .Distinct()
                .ToList() ?? new List<long>();

            var departmentList = selectedDepartmentIDs.Count == 0
                ? new List<CategoryDepartment>()
                : await _CategoryDepartmentRepository.GetByCondition(department =>
                    department.Active == true && selectedDepartmentIDs.Contains(department.ID))
                    .ToListAsync();
            var departmentByID = departmentList.ToDictionary(department => department.ID);

            var existingDepartmentPermissionList = await GetByCondition(detail =>
                detail.ParentID == parentID.Value
                && detail.CategoryDepartmentID.HasValue
                && detail.ApplicationID == null
                && detail.CategoryMenuID == null)
                .ToListAsync();

            var auditModel = BaseParameter?.BaseModel;
            var updateUserID = BaseParameter?.UpdateUserID
                ?? BaseParameter?.CreateUserID
                ?? auditModel?.UpdateUserID
                ?? auditModel?.CreateUserID;
            var updateUserCode = BaseParameter?.UpdateUserCode
                ?? BaseParameter?.CreateUserCode
                ?? auditModel?.UpdateUserCode
                ?? auditModel?.CreateUserCode;
            var updateUserName = BaseParameter?.UpdateUserName
                ?? BaseParameter?.CreateUserName
                ?? auditModel?.UpdateUserName
                ?? auditModel?.CreateUserName;
            var changedPermissionList = new List<MembershipMenuGroupDetail>();

            foreach (var existingPermission in existingDepartmentPermissionList)
            {
                bool shouldBeActive = existingPermission.CategoryDepartmentID.HasValue
                    && departmentByID.ContainsKey(existingPermission.CategoryDepartmentID.Value);
                string? currentDepartmentName = null;
                long? currentCompanyID = null;
                string? currentCompanyName = null;

                if (existingPermission.CategoryDepartmentID.HasValue
                    && departmentByID.TryGetValue(existingPermission.CategoryDepartmentID.Value, out var currentDepartment))
                {
                    currentDepartmentName = BuildDepartmentPermissionName(currentDepartment);
                    currentCompanyID = currentDepartment.CompanyID;
                    currentCompanyName = currentDepartment.CompanyName;
                }

                bool hasActiveChanged = existingPermission.Active != shouldBeActive;
                bool hasDepartmentNameChanged = existingPermission.CategoryDepartmentName != currentDepartmentName;
                bool hasCompanyChanged = existingPermission.CompanyID != currentCompanyID
                    || existingPermission.CompanyName != currentCompanyName;
                if (!hasActiveChanged && !hasDepartmentNameChanged && !hasCompanyChanged)
                {
                    continue;
                }

                existingPermission.Active = shouldBeActive;
                existingPermission.CategoryDepartmentName = currentDepartmentName ?? existingPermission.CategoryDepartmentName;
                existingPermission.CompanyID = currentCompanyID ?? existingPermission.CompanyID;
                existingPermission.CompanyName = currentCompanyName ?? existingPermission.CompanyName;
                existingPermission.UpdateUserID = updateUserID;
                existingPermission.UpdateUserCode = updateUserCode;
                existingPermission.UpdateUserName = updateUserName;
                changedPermissionList.Add(existingPermission);
            }

            var existingDepartmentIDs = existingDepartmentPermissionList
                .Where(detail => detail.CategoryDepartmentID.HasValue)
                .Select(detail => detail.CategoryDepartmentID!.Value)
                .ToHashSet();

            foreach (var department in departmentList)
            {
                if (existingDepartmentIDs.Contains(department.ID))
                {
                    continue;
                }

                changedPermissionList.Add(new MembershipMenuGroupDetail
                {
                    ParentID = parentID.Value,
                    CategoryDepartmentID = department.ID,
                    CategoryDepartmentName = BuildDepartmentPermissionName(department),
                    CompanyID = department.CompanyID,
                    CompanyName = department.CompanyName,
                    Active = true,
                    CreateUserID = updateUserID,
                    CreateUserCode = updateUserCode,
                    CreateUserName = updateUserName,
                    UpdateUserID = updateUserID,
                    UpdateUserCode = updateUserCode,
                    UpdateUserName = updateUserName
                });
            }

            if (changedPermissionList.Count > 0)
            {
                var savedCount = await SavePermissionChangesInBatchAsync(changedPermissionList);

                if (savedCount <= 0)
                {
                    result.StatusCode = 500;
                    result.Message = "Không thể lưu quyền Department.";
                    return result;
                }
            }

            result.List = changedPermissionList;
            result.Count = changedPermissionList.Count;
            return result;
        }

        public async Task<BaseResult<MembershipMenuGroupDetail>> SyncApplicationPermissionsAsync(
            BaseParameter<MembershipMenuGroupDetail> BaseParameter)
        {
            var result = new BaseResult<MembershipMenuGroupDetail>();
            long? parentID = BaseParameter?.BaseModel?.ParentID ?? BaseParameter?.ParentID;

            if (!parentID.HasValue || parentID.Value <= 0)
            {
                result.StatusCode = 400;
                result.Message = "ParentID của group không hợp lệ.";
                return result;
            }

            var selectedApplicationIDs = BaseParameter?.ListID02?
                .Where(applicationID => applicationID > 0)
                .Distinct()
                .ToList() ?? new List<long>();

            var applicationList = selectedApplicationIDs.Count == 0
                ? new List<Application>()
                : await _ApplicationRepository.GetByCondition(application =>
                    application.Active == true && selectedApplicationIDs.Contains(application.ID))
                    .ToListAsync();
            var applicationByID = applicationList.ToDictionary(application => application.ID);

            var existingApplicationPermissionList = await GetByCondition(detail =>
                detail.ParentID == parentID.Value
                && detail.ApplicationID.HasValue
                && detail.CategoryMenuID == null
                && !detail.RoleID.HasValue)
                .ToListAsync();

            var auditModel = BaseParameter?.BaseModel;
            var updateUserID = BaseParameter?.UpdateUserID
                ?? BaseParameter?.CreateUserID
                ?? auditModel?.UpdateUserID
                ?? auditModel?.CreateUserID;
            var updateUserCode = BaseParameter?.UpdateUserCode
                ?? BaseParameter?.CreateUserCode
                ?? auditModel?.UpdateUserCode
                ?? auditModel?.CreateUserCode;
            var updateUserName = BaseParameter?.UpdateUserName
                ?? BaseParameter?.CreateUserName
                ?? auditModel?.UpdateUserName
                ?? auditModel?.CreateUserName;
            var changedPermissionList = new List<MembershipMenuGroupDetail>();

            foreach (var existingPermission in existingApplicationPermissionList)
            {
                bool shouldBeActive = existingPermission.ApplicationID.HasValue
                    && applicationByID.ContainsKey(existingPermission.ApplicationID.Value);
                Application? currentApplication = null;

                if (existingPermission.ApplicationID.HasValue)
                {
                    applicationByID.TryGetValue(existingPermission.ApplicationID.Value, out currentApplication);
                }

                bool hasActiveChanged = existingPermission.Active != shouldBeActive;
                bool hasApplicationChanged = currentApplication != null
                    && (existingPermission.ApplicationName != currentApplication.Name
                        || existingPermission.Name != currentApplication.Name
                        || existingPermission.Code != currentApplication.Code
                        || existingPermission.SortOrder != currentApplication.SortOrder);
                if (!hasActiveChanged && !hasApplicationChanged)
                {
                    continue;
                }

                existingPermission.Active = shouldBeActive;
                if (currentApplication != null)
                {
                    existingPermission.ApplicationName = currentApplication.Name;
                    existingPermission.Name = currentApplication.Name;
                    existingPermission.Code = currentApplication.Code;
                    existingPermission.Description = currentApplication.Description;
                    existingPermission.FileName = currentApplication.FileName;
                    existingPermission.SortOrder = currentApplication.SortOrder;
                }
                existingPermission.UpdateUserID = updateUserID;
                existingPermission.UpdateUserCode = updateUserCode;
                existingPermission.UpdateUserName = updateUserName;
                changedPermissionList.Add(existingPermission);
            }

            var existingApplicationIDs = existingApplicationPermissionList
                .Where(detail => detail.ApplicationID.HasValue)
                .Select(detail => detail.ApplicationID!.Value)
                .ToHashSet();

            foreach (var application in applicationList)
            {
                if (existingApplicationIDs.Contains(application.ID))
                {
                    continue;
                }

                changedPermissionList.Add(new MembershipMenuGroupDetail
                {
                    ParentID = parentID.Value,
                    ApplicationID = application.ID,
                    ApplicationName = application.Name,
                    Name = application.Name,
                    Code = application.Code,
                    Description = application.Description,
                    FileName = application.FileName,
                    SortOrder = application.SortOrder,
                    Active = true,
                    CreateUserID = updateUserID,
                    CreateUserCode = updateUserCode,
                    CreateUserName = updateUserName,
                    UpdateUserID = updateUserID,
                    UpdateUserCode = updateUserCode,
                    UpdateUserName = updateUserName
                });
            }

            if (changedPermissionList.Count > 0)
            {
                var savedCount = await SavePermissionChangesInBatchAsync(changedPermissionList);

                if (savedCount <= 0)
                {
                    result.StatusCode = 500;
                    result.Message = "Không thể lưu quyền Application.";
                    return result;
                }
            }

            result.List = changedPermissionList;
            result.Count = changedPermissionList.Count;
            return result;
        }

        public async Task<BaseResult<MembershipMenuGroupDetail>> SyncMenuPermissionsAsync(
            BaseParameter<MembershipMenuGroupDetail> BaseParameter)
        {
            var result = new BaseResult<MembershipMenuGroupDetail>();
            long? parentID = BaseParameter?.BaseModel?.ParentID ?? BaseParameter?.ParentID;

            if (!parentID.HasValue || parentID.Value <= 0)
            {
                result.StatusCode = 400;
                result.Message = "ParentID của group không hợp lệ.";
                return result;
            }

            var selectedMenuIDs = BaseParameter?.ListID03?
                .Where(menuID => menuID > 0)
                .Distinct()
                .ToList() ?? new List<long>();

            var menuList = selectedMenuIDs.Count == 0
                ? new List<CategoryMenu>()
                : await _CategoryMenuRepository.GetByCondition(menu =>
                    menu.Active == true && selectedMenuIDs.Contains(menu.ID))
                    .ToListAsync();
            var menuByID = menuList.ToDictionary(menu => menu.ID);

            var existingMenuPermissionList = await GetByCondition(detail =>
                detail.ParentID == parentID.Value
                && detail.CategoryMenuID.HasValue)
                .ToListAsync();

            var auditModel = BaseParameter?.BaseModel;
            var updateUserID = BaseParameter?.UpdateUserID
                ?? BaseParameter?.CreateUserID
                ?? auditModel?.UpdateUserID
                ?? auditModel?.CreateUserID;
            var updateUserCode = BaseParameter?.UpdateUserCode
                ?? BaseParameter?.CreateUserCode
                ?? auditModel?.UpdateUserCode
                ?? auditModel?.CreateUserCode;
            var updateUserName = BaseParameter?.UpdateUserName
                ?? BaseParameter?.CreateUserName
                ?? auditModel?.UpdateUserName
                ?? auditModel?.CreateUserName;
            var changedPermissionList = new List<MembershipMenuGroupDetail>();

            foreach (var existingPermission in existingMenuPermissionList)
            {
                bool shouldBeActive = existingPermission.CategoryMenuID.HasValue
                    && menuByID.ContainsKey(existingPermission.CategoryMenuID.Value);
                CategoryMenu? currentMenu = null;

                if (existingPermission.CategoryMenuID.HasValue)
                {
                    menuByID.TryGetValue(existingPermission.CategoryMenuID.Value, out currentMenu);
                }

                string? currentMenuName = currentMenu == null ? null : BuildMenuPermissionName(currentMenu);
                bool hasActiveChanged = existingPermission.Active != shouldBeActive;
                bool hasMenuChanged = currentMenu != null
                    && (existingPermission.CategoryMenuName != currentMenuName
                        || existingPermission.Name != currentMenu.Name
                        || existingPermission.Display != currentMenu.Display
                        || existingPermission.Code != currentMenu.Code
                        || existingPermission.SortOrder != currentMenu.SortOrder
                        || existingPermission.ApplicationID != currentMenu.ApplicationID
                        || existingPermission.ApplicationName != currentMenu.ApplicationName);
                if (!hasActiveChanged && !hasMenuChanged)
                {
                    continue;
                }

                existingPermission.Active = shouldBeActive;
                if (currentMenu != null)
                {
                    existingPermission.CategoryMenuName = currentMenuName;
                    existingPermission.Name = currentMenu.Name;
                    existingPermission.Display = currentMenu.Display;
                    existingPermission.Code = currentMenu.Code;
                    existingPermission.SortOrder = currentMenu.SortOrder;
                    existingPermission.ApplicationID = currentMenu.ApplicationID;
                    existingPermission.ApplicationName = currentMenu.ApplicationName;
                }
                existingPermission.UpdateUserID = updateUserID;
                existingPermission.UpdateUserCode = updateUserCode;
                existingPermission.UpdateUserName = updateUserName;
                changedPermissionList.Add(existingPermission);
            }

            var existingMenuIDs = existingMenuPermissionList
                .Where(detail => detail.CategoryMenuID.HasValue)
                .Select(detail => detail.CategoryMenuID!.Value)
                .ToHashSet();

            foreach (var menu in menuList)
            {
                if (existingMenuIDs.Contains(menu.ID))
                {
                    continue;
                }

                changedPermissionList.Add(new MembershipMenuGroupDetail
                {
                    ParentID = parentID.Value,
                    CategoryMenuID = menu.ID,
                    CategoryMenuName = BuildMenuPermissionName(menu),
                    Name = menu.Name,
                    Display = menu.Display,
                    Code = menu.Code,
                    SortOrder = menu.SortOrder,
                    ApplicationID = menu.ApplicationID,
                    ApplicationName = menu.ApplicationName,
                    Active = true,
                    CreateUserID = updateUserID,
                    CreateUserCode = updateUserCode,
                    CreateUserName = updateUserName,
                    UpdateUserID = updateUserID,
                    UpdateUserCode = updateUserCode,
                    UpdateUserName = updateUserName
                });
            }

            if (changedPermissionList.Count > 0)
            {
                var savedCount = await SavePermissionChangesInBatchAsync(changedPermissionList);

                if (savedCount <= 0)
                {
                    result.StatusCode = 500;
                    result.Message = "Không thể lưu quyền Menu.";
                    return result;
                }
            }

            result.List = changedPermissionList;
            result.Count = changedPermissionList.Count;
            return result;
        }

        private static string? BuildMenuPermissionName(CategoryMenu menu)
        {
            // Tên hiển thị ưu tiên tiếng Anh giống cột Menu trên modal, thiếu thì lấy Name.
            return string.IsNullOrWhiteSpace(menu.NameEnglish) ? menu.Name : menu.NameEnglish;
        }

        private async Task<int> SavePermissionChangesInBatchAsync(
            List<MembershipMenuGroupDetail> changedPermissionList)
        {
            if (changedPermissionList.Count == 0)
            {
                return 0;
            }

            var currentDateTime = DateTime.Now;
            foreach (var permission in changedPermissionList)
            {
                permission.UpdateDate = currentDateTime;

                if (permission.ID > 0)
                {
                    permission.RowVersion = (permission.RowVersion ?? 0) + 1;
                }
                else
                {
                    permission.CreateDate ??= currentDateTime;
                }
            }

            var newPermissionList = changedPermissionList
                .Where(permission => permission.ID <= 0)
                .ToList();
            var existingPermissionList = changedPermissionList
                .Where(permission => permission.ID > 0)
                .ToList();

            var savedCount = 0;
            if (newPermissionList.Count > 0)
            {
                savedCount += await _MembershipMenuGroupDetailRepository
                    .AddRangeAsync(newPermissionList);
            }

            if (existingPermissionList.Count > 0)
            {
                savedCount += await _MembershipMenuGroupDetailRepository
                    .UpdateRangeAsync(existingPermissionList);
            }

            return savedCount;
        }

        private static string? BuildDepartmentPermissionName(CategoryDepartment department)
        {
            var departmentNameParts = new[]
            {
                department.CompanyName,
                department.ParentName,
                department.Name
            };

            return string.Join("-", departmentNameParts.Where(name => !string.IsNullOrWhiteSpace(name)));
        }
    }
}
