namespace Service.Implement
{
    public class MembershipMenuService : BaseService<MembershipMenu, IMembershipMenuRepository>
    , IMembershipMenuService
    {
        private readonly IMembershipMenuRepository _MembershipMenuRepository;
        private readonly IMembershipRepository _MembershipRepository;
        private readonly ICategoryMenuRepository _CategoryMenuRepository;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        private readonly IMembershipDepartmentRepository _MembershipDepartmentRepository;
        private readonly IMembershipApplicationRepository _MembershipApplicationRepository;
        private readonly IMembershipCompanyRepository _MembershipCompanyRepository;
        public MembershipMenuService(IMembershipMenuRepository MembershipMenuRepository
            , IMembershipRepository MembershipRepository
            , ICategoryMenuRepository CategoryMenuRepository
            , IWebHostEnvironment WebHostEnvironment
            , IMembershipDepartmentRepository MembershipDepartmentRepository
            , IMembershipApplicationRepository MembershipApplicationRepository
            , IMembershipCompanyRepository MembershipCompanyRepository


            ) : base(MembershipMenuRepository)
        {
            _MembershipMenuRepository = MembershipMenuRepository;
            _MembershipRepository = MembershipRepository;
            _CategoryMenuRepository = CategoryMenuRepository;
            _WebHostEnvironment = WebHostEnvironment;
            _MembershipDepartmentRepository = MembershipDepartmentRepository;
            _MembershipApplicationRepository = MembershipApplicationRepository;
            _MembershipCompanyRepository = MembershipCompanyRepository;
        }
        public override void BaseInitialization(MembershipMenu model)
        {
            //string folderPathRoot = Path.Combine(_WebHostEnvironment.WebRootPath, model.GetType().Name);
            //bool isFolderExists = System.IO.Directory.Exists(folderPathRoot);
            //if (!isFolderExists)
            //{
            //    System.IO.Directory.CreateDirectory(folderPathRoot);
            //}
            //string fileName = model.GetType().Name + "_" + GlobalHelper.InitializationDateTimeCode + ".json";
            //string path = Path.Combine(folderPathRoot, fileName);
            //bool isFileExists = System.IO.File.Exists(path);
            //if (!isFileExists)
            //{
            //    var List = GetAllToList();
            //    string json = JsonConvert.SerializeObject(List);
            //    using (FileStream fs = new FileStream(path, FileMode.Create))
            //    {
            //        using (StreamWriter w = new StreamWriter(fs, Encoding.UTF8))
            //        {
            //            w.WriteLine(json);
            //        }
            //    }
            //}
        }
        public override void Initialization(MembershipMenu model)
        {
            BaseInitialization(model);
            if (model.ParentID > 0)
            {
                var Membership = _MembershipRepository.GetByID(model.ParentID.Value);
                model.ParentName = Membership.Code + "-" + Membership.Name;
            }
            if (model.CategoryMenuID > 0)
            {
                var CategoryMenu = _CategoryMenuRepository.GetByID(model.CategoryMenuID.Value);
                model.CategoryMenuName = CategoryMenu.NameEnglish;
                model.Display = CategoryMenu.ParentName;
            }
        }
        public override async Task<BaseResult<MembershipMenu>> SaveAsync(BaseParameter<MembershipMenu> BaseParameter)
        {
            var result = new BaseResult<MembershipMenu>();
            var ModelCheck = await GetByCondition(o => o.ParentID == BaseParameter.BaseModel.ParentID && o.CategoryMenuID == BaseParameter.BaseModel.CategoryMenuID).FirstOrDefaultAsync();
            SetModelByModelCheck(BaseParameter.BaseModel, ModelCheck);
            if (BaseParameter.BaseModel.ID > 0)
            {
                result = await UpdateAsync(BaseParameter);
            }
            else
            {
                result = await AddAsync(BaseParameter);
            }
            if (result.BaseModel.ID > 0)
            {
            }
            return result;
        }
        public override async Task<BaseResult<MembershipMenu>> GetByParentIDToListAsync(BaseParameter<MembershipMenu> BaseParameter)
        {
            var result = new BaseResult<MembershipMenu>();
            result.List = new List<MembershipMenu>();
            if (BaseParameter.ParentID > 0)
            {
                var ListCategoryMenu = await _CategoryMenuRepository.GetAllToListAsync();
                foreach (var CategoryMenu in ListCategoryMenu)
                {
                    var MembershipMenu = new MembershipMenu();
                    MembershipMenu.CategoryMenuID = CategoryMenu.ID;
                    MembershipMenu.SortOrder = CategoryMenu.SortOrder;
                    MembershipMenu.ParentID = BaseParameter.ParentID;
                    MembershipMenu.ApplicationID = BaseParameter.ApplicationID;
                    BaseParameter.BaseModel = MembershipMenu;
                    await SaveAsync(BaseParameter);
                }
                result.List = await _MembershipMenuRepository.GetByParentIDToListAsync(BaseParameter.ParentID.Value);
            }
            return result;
        }
        public virtual async Task<BaseResult<MembershipMenu>> GetByParentID_ApplicationIDToListAsync(BaseParameter<MembershipMenu> BaseParameter)
        {
            var result = new BaseResult<MembershipMenu>();
            if (BaseParameter.ParentID > 0 && BaseParameter.ApplicationID > 0)
            {
                var ListCategoryMenu = await _CategoryMenuRepository.GetByCondition(o => o.ApplicationID == BaseParameter.ApplicationID && o.Active == true).ToListAsync();
                var ListCategoryMenuID = ListCategoryMenu.Select(o => o.ID).ToList();
                result.ListFilter = await _MembershipMenuRepository.GetByCondition(o => o.ParentID == BaseParameter.ParentID && o.ApplicationID == BaseParameter.ApplicationID && !ListCategoryMenuID.Contains(o.CategoryMenuID ?? 0)).ToListAsync();
                await _MembershipMenuRepository.RemoveRangeAsync(result.ListFilter);
                foreach (var CategoryMenu in ListCategoryMenu)
                {
                    var MembershipMenu = new MembershipMenu();
                    MembershipMenu.CategoryMenuID = CategoryMenu.ID;
                    MembershipMenu.SortOrder = CategoryMenu.SortOrder;
                    MembershipMenu.ParentID = BaseParameter.ParentID;
                    MembershipMenu.ApplicationID = BaseParameter.ApplicationID;
                    BaseParameter.BaseModel = MembershipMenu;
                    await SaveAsync(BaseParameter);
                }
                result.List = await GetByCondition(o => o.ParentID == BaseParameter.ParentID && o.ApplicationID == BaseParameter.ApplicationID).ToListAsync();
            }
            return result;
        }
        public virtual async Task<BaseResult<MembershipMenu>> CopyBySearchStringAsync(BaseParameter<MembershipMenu> BaseParameter)
        {
            var result = new BaseResult<MembershipMenu>();
            if (!string.IsNullOrEmpty(BaseParameter.SearchString) && BaseParameter.ParentID > 0)
            {
                BaseParameter.SearchString = BaseParameter.SearchString.Trim();
                var Membership = await _MembershipRepository.GetByCondition(o => o.UserName == BaseParameter.SearchString).FirstOrDefaultAsync();
                if (Membership != null && Membership.ID > 0)
                {
                    var ListMembershipMenuRoot = await _MembershipMenuRepository.GetByParentIDToListAsync(Membership.ID);
                    var ListMembershipMenu = await _MembershipMenuRepository.GetByParentIDToListAsync(BaseParameter.ParentID.Value);
                    for (int i = 0; i < ListMembershipMenu.Count; i++)
                    {
                        var MembershipMenu = ListMembershipMenuRoot.Where(o => o.CategoryMenuID == ListMembershipMenu[i].CategoryMenuID).FirstOrDefault();
                        if (MembershipMenu != null && MembershipMenu.ID > 0)
                        {
                            ListMembershipMenu[i].Active = MembershipMenu.Active;
                        }
                    }
                    await _MembershipMenuRepository.UpdateRangeAsync(ListMembershipMenu);

                    var ListMembershipApplicationRoot = await _MembershipApplicationRepository.GetByParentIDToListAsync(Membership.ID);
                    var ListMembershipApplication = await _MembershipApplicationRepository.GetByParentIDToListAsync(BaseParameter.ParentID.Value);
                    for (int i = 0; i < ListMembershipApplication.Count; i++)
                    {
                        var MembershipApplication = ListMembershipApplicationRoot.Where(o => o.ApplicationID == ListMembershipMenu[i].ApplicationID).FirstOrDefault();
                        if (MembershipApplication != null && MembershipApplication.ID > 0)
                        {
                            ListMembershipApplication[i].Active = MembershipApplication.Active;
                        }
                    }
                    await _MembershipApplicationRepository.UpdateRangeAsync(ListMembershipApplication);

                    var ListMembershipCompanyRoot = await _MembershipCompanyRepository.GetByParentIDToListAsync(Membership.ID);
                    var ListMembershipCompany = await _MembershipCompanyRepository.GetByParentIDToListAsync(BaseParameter.ParentID.Value);
                    for (int i = 0; i < ListMembershipCompany.Count; i++)
                    {
                        var MembershipCompany = ListMembershipCompanyRoot.Where(o => o.CompanyID == ListMembershipMenu[i].CompanyID).FirstOrDefault();
                        if (MembershipCompany != null && MembershipCompany.ID > 0)
                        {
                            ListMembershipCompany[i].Active = MembershipCompany.Active;
                        }
                    }
                    await _MembershipCompanyRepository.UpdateRangeAsync(ListMembershipCompany);

                    var ListMembershipDepartmentRoot = await _MembershipDepartmentRepository.GetByParentIDToListAsync(Membership.ID);
                    var ListMembershipDepartment = await _MembershipDepartmentRepository.GetByParentIDToListAsync(BaseParameter.ParentID.Value);
                    for (int i = 0; i < ListMembershipDepartment.Count; i++)
                    {
                        var MembershipDepartment = ListMembershipDepartmentRoot.Where(o => o.CompanyID == ListMembershipMenu[i].CompanyID).FirstOrDefault();
                        if (MembershipDepartment != null && MembershipDepartment.ID > 0)
                        {
                            ListMembershipDepartment[i].Active = MembershipDepartment.Active;
                        }
                    }
                    await _MembershipDepartmentRepository.UpdateRangeAsync(ListMembershipDepartment);


                }
            }
            return result;
        }
        public virtual async Task<BaseResult<MembershipMenu>> CreateAutoAsync(BaseParameter<MembershipMenu> BaseParameter)
        {
            var result = new BaseResult<MembershipMenu>();
            var ListMembership = await _MembershipRepository.GetAllToListAsync();
            var ListCategoryMenu = await _CategoryMenuRepository.GetByCondition(o => o.IsAll == true).ToListAsync();
            var ListMembershipMenu = await _MembershipMenuRepository.GetAllToListAsync();

            var ListMembershipMenuAdd = new List<MembershipMenu>();
            var ListMembershipMenuUpdate = new List<MembershipMenu>();

            foreach (var Membership in ListMembership)
            {
                foreach (var CategoryMenu in ListCategoryMenu)
                {
                    var MembershipMenu = new MembershipMenu();
                    MembershipMenu.ApplicationID = CategoryMenu.ApplicationID;
                    MembershipMenu.ApplicationName = CategoryMenu.ApplicationName;
                    MembershipMenu.CategoryMenuID = CategoryMenu.ID;
                    MembershipMenu.CategoryMenuName = CategoryMenu.Name;
                    MembershipMenu.Name = CategoryMenu.Name;
                    MembershipMenu.Code = CategoryMenu.Code;
                    MembershipMenu.Description = CategoryMenu.Description;
                    MembershipMenu.FileName = CategoryMenu.FileName;
                    MembershipMenu.SortOrder = CategoryMenu.SortOrder;
                    MembershipMenu.ParentID = Membership.ID;
                    MembershipMenu.Active = true;
                    var MembershipMenuCheck = ListMembershipMenu.FirstOrDefault(o => o.ParentID == MembershipMenu.ParentID && o.CategoryMenuID == MembershipMenu.CategoryMenuID);
                    if (MembershipMenuCheck == null)
                    {
                        ListMembershipMenuAdd.Add(MembershipMenu);
                    }
                    else
                    {
                        ListMembershipMenuUpdate.Add(MembershipMenu);
                    }
                }
            }
            await _MembershipMenuRepository.AddRangeAsync(ListMembershipMenuAdd);
            await _MembershipMenuRepository.UpdateRangeAsync(ListMembershipMenuUpdate);
            return result;
        }

        public virtual async Task<BaseResult<MembershipExternalRoleModel>> GetExternalRolesAsync(long applicationID, string? userName)
        {
            var result = new BaseResult<MembershipExternalRoleModel>();
            result.List = new List<MembershipExternalRoleModel>();

            try
            {
                userName = userName?.Trim();

                // 16: R&D (RaD_DB)
                if (applicationID == 16)
                {
                    long? currentUserRoleId = null;
                    if (!string.IsNullOrEmpty(userName) && !string.IsNullOrWhiteSpace(GlobalHelper.RD_MariaDBConectionString))
                    {
                        const string sqlUserRole = "SELECT UserRoleID FROM ContactPerson WHERE EmployeeCode = @EmployeeCode LIMIT 1;";
                        var userParams = new[]
                        {
                            new MySqlParameter("@EmployeeCode", MySqlDbType.VarChar) { Value = userName }
                        };

                        DataSet dsUser = await MySQLHelper.FillDataSetBySQLAsync(GlobalHelper.RD_MariaDBConectionString, sqlUserRole, userParams);
                        if (dsUser != null && dsUser.Tables.Count > 0 && dsUser.Tables[0].Rows.Count > 0)
                        {
                            var row = dsUser.Tables[0].Rows[0];
                            if (row["UserRoleID"] != DBNull.Value)
                            {
                                currentUserRoleId = Convert.ToInt64(row["UserRoleID"]);
                            }
                        }
                    }

                    if (!string.IsNullOrWhiteSpace(GlobalHelper.RD_MariaDBConectionString))
                    {
                        const string sqlRoles = "SELECT ID, RoleCode, RoleName FROM UserRole WHERE IsActive = 1 ORDER BY RoleName;";
                        DataSet dsRoles = await MySQLHelper.FillDataSetBySQLAsync(GlobalHelper.RD_MariaDBConectionString, sqlRoles);
                        if (dsRoles != null && dsRoles.Tables.Count > 0)
                        {
                            foreach (DataRow row in dsRoles.Tables[0].Rows)
                            {
                                long roleId = Convert.ToInt64(row["ID"]);
                                result.List.Add(new MembershipExternalRoleModel
                                {
                                    RoleID = roleId,
                                    RoleCode = row["RoleCode"] == DBNull.Value ? "" : row["RoleCode"]?.ToString(),
                                    RoleName = row["RoleName"] == DBNull.Value ? "" : row["RoleName"]?.ToString(),
                                    Active = currentUserRoleId.HasValue && currentUserRoleId.Value == roleId
                                });
                            }
                        }
                    }
                }
                // 14: MES DJG, 18: MES DJM
                else if (applicationID == 14 || applicationID == 18)
                {
                    string connectionString = applicationID == 14
                        ? GlobalHelper.MariaDBConectionString
                        : GlobalHelper.MariaDBConectionStringDJM;

                    if (!string.IsNullOrWhiteSpace(connectionString))
                    {
                        long? currentAuthIdx = null;
                        if (!string.IsNullOrEmpty(userName))
                        {
                            const string sqlUserAuth = @"SELECT r.AUTH_IDX 
                                                         FROM tsuser u 
                                                         INNER JOIN tsurau r ON u.USER_IDX = r.USER_IDX 
                                                         WHERE u.USER_ID = @UserID LIMIT 1;";
                            var authParams = new[]
                            {
                                new MySqlParameter("@UserID", MySqlDbType.VarChar) { Value = userName }
                            };

                            DataSet dsUser = await MySQLHelper.FillDataSetBySQLAsync(connectionString, sqlUserAuth, authParams);
                            if (dsUser != null && dsUser.Tables.Count > 0 && dsUser.Tables[0].Rows.Count > 0)
                            {
                                var row = dsUser.Tables[0].Rows[0];
                                if (row["AUTH_IDX"] != DBNull.Value)
                                {
                                    currentAuthIdx = Convert.ToInt64(row["AUTH_IDX"]);
                                }
                            }
                        }

                        const string sqlAuth = "SELECT AUTH_IDX, AUTH_ID, AUTH_NM FROM TSAUTH ORDER BY AUTH_IDX;";
                        DataSet dsAuth = await MySQLHelper.FillDataSetBySQLAsync(connectionString, sqlAuth);
                        if (dsAuth != null && dsAuth.Tables.Count > 0)
                        {
                            foreach (DataRow row in dsAuth.Tables[0].Rows)
                            {
                                long authIdx = Convert.ToInt64(row["AUTH_IDX"]);
                                result.List.Add(new MembershipExternalRoleModel
                                {
                                    RoleID = authIdx,
                                    RoleCode = row["AUTH_ID"] == DBNull.Value ? "" : row["AUTH_ID"]?.ToString(),
                                    RoleName = row["AUTH_NM"] == DBNull.Value ? "" : row["AUTH_NM"]?.ToString(),
                                    Active = currentAuthIdx.HasValue && currentAuthIdx.Value == authIdx
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }

            return result;
        }

        public virtual async Task<BaseResult<MembershipExternalRoleModel>> UpdateExternalRoleAsync(long applicationID, string? userName, long roleID, string? updateUser, string? fullName = null)
        {
            var result = new BaseResult<MembershipExternalRoleModel>();
            userName = userName?.Trim();

            if (string.IsNullOrWhiteSpace(userName))
            {
                result.StatusCode = 400;
                result.Message = "UserName không được để trống.";
                return result;
            }

            if (roleID <= 0)
            {
                result.StatusCode = 400;
                result.Message = "RoleID phải lớn hơn 0.";
                return result;
            }

            try
            {
                if (applicationID == 16)
                {
                    if (string.IsNullOrWhiteSpace(GlobalHelper.RD_MariaDBConectionString))
                    {
                        result.StatusCode = 500;
                        result.Message = "Chưa cấu hình kết nối cơ sở dữ liệu R&D.";
                        return result;
                    }

                    const string sqlRole = "SELECT ID FROM UserRole WHERE ID = @RoleID AND IsActive = 1 LIMIT 1;";
                    var roleParameters = new[]
                    {
                        new MySqlParameter("@RoleID", MySqlDbType.Int64) { Value = roleID }
                    };
                    DataSet roleData = await MySQLHelper.FillDataSetBySQLAsync(GlobalHelper.RD_MariaDBConectionString, sqlRole, roleParameters);
                    if (roleData.Tables.Count == 0 || roleData.Tables[0].Rows.Count == 0)
                    {
                        result.StatusCode = 404;
                        result.Message = "Nhóm quyền R&D không tồn tại hoặc đã bị khóa.";
                        return result;
                    }

                    const string sqlUser = "SELECT ID, UserRoleID FROM ContactPerson WHERE EmployeeCode = @EmployeeCode LIMIT 1;";
                    var userParameters = new[]
                    {
                        new MySqlParameter("@EmployeeCode", MySqlDbType.VarChar) { Value = userName }
                    };
                    DataSet userData = await MySQLHelper.FillDataSetBySQLAsync(GlobalHelper.RD_MariaDBConectionString, sqlUser, userParameters);
                    if (userData.Tables.Count == 0 || userData.Tables[0].Rows.Count == 0)
                    {
                        string FullName = fullName?.Trim() ?? string.Empty;
                        if (string.IsNullOrWhiteSpace(FullName))
                        {
                            var Membership = await _MembershipRepository.GetByCondition(o => o.UserName == userName)
                                .FirstOrDefaultAsync();
                            FullName = Membership?.Name?.Trim() ?? string.Empty;
                            if (string.IsNullOrWhiteSpace(FullName))
                            {
                                FullName = userName;
                            }
                        }
                        string? InitialPassword = GlobalHelper.Password;
                        if (string.IsNullOrWhiteSpace(InitialPassword))
                        {
                            result.StatusCode = 500;
                            result.Message = "Chưa cấu hình mật khẩu khởi tạo tài khoản hệ thống.";
                            return result;
                        }

                        string PasswordHash = SecurityHelper.HashPassword(InitialPassword);
                        const string SqlInsert = @"INSERT INTO ContactPerson
                                                   (EmployeeCode, FullName, UserRoleID, Password, IsActive, CreatedDate, UpdatedDate)
                                                   VALUES
                                                   (@EmployeeCode, @FullName, @RoleID, @Password, 1, NOW(), NOW());";
                        var InsertParameters = new[]
                        {
                            new MySqlParameter("@EmployeeCode", MySqlDbType.VarChar) { Value = userName },
                            new MySqlParameter("@FullName", MySqlDbType.VarChar) { Value = FullName },
                            new MySqlParameter("@RoleID", MySqlDbType.Int32) { Value = Convert.ToInt32(roleID) },
                            new MySqlParameter("@Password", MySqlDbType.VarChar) { Value = PasswordHash }
                        };
                        string InsertResult = await MySQLHelper.ExecuteNonQueryAsync(
                            GlobalHelper.RD_MariaDBConectionString,
                            SqlInsert,
                            InsertParameters);
                        if (!int.TryParse(InsertResult, out var InsertedRows) || InsertedRows <= 0)
                        {
                            result.StatusCode = 500;
                            result.Message = int.TryParse(InsertResult, out _)
                                ? "Không thể tạo tài khoản trong hệ thống R&D."
                                : InsertResult;
                            return result;
                        }

                        result.Message = "Tạo tài khoản và cập nhật nhóm quyền R&D thành công.";
                        return result;
                    }

                    DataRow ExistingContactPerson = userData.Tables[0].Rows[0];
                    if (ExistingContactPerson["UserRoleID"] != DBNull.Value
                        && Convert.ToInt64(ExistingContactPerson["UserRoleID"]) > 0)
                    {
                        result.Message = "User đã có nhóm quyền R&D; giữ nguyên nhóm quyền hiện tại.";
                        return result;
                    }

                    const string sqlUpdate = "UPDATE ContactPerson SET UserRoleID = @RoleID, UpdatedDate = NOW() WHERE EmployeeCode = @EmployeeCode AND (UserRoleID IS NULL OR UserRoleID = 0);";
                    var updateParameters = new[]
                    {
                        new MySqlParameter("@RoleID", MySqlDbType.Int32) { Value = Convert.ToInt32(roleID) },
                        new MySqlParameter("@EmployeeCode", MySqlDbType.VarChar) { Value = userName }
                    };
                    string updateResult = await MySQLHelper.ExecuteNonQueryAsync(GlobalHelper.RD_MariaDBConectionString, sqlUpdate, updateParameters);
                    if (!int.TryParse(updateResult, out _))
                    {
                        result.StatusCode = 500;
                        result.Message = updateResult;
                        return result;
                    }
                }
                else if (applicationID == 14 || applicationID == 18)
                {
                    string connectionString = applicationID == 14
                        ? GlobalHelper.MariaDBConectionString
                        : GlobalHelper.MariaDBConectionStringDJM;
                    if (string.IsNullOrWhiteSpace(connectionString))
                    {
                        result.StatusCode = 500;
                        result.Message = "Chưa cấu hình kết nối cơ sở dữ liệu MES.";
                        return result;
                    }

                    const string sqlRole = "SELECT AUTH_IDX FROM TSAUTH WHERE AUTH_IDX = @AuthIndex LIMIT 1;";
                    var roleParameters = new[]
                    {
                        new MySqlParameter("@AuthIndex", MySqlDbType.Int64) { Value = roleID }
                    };
                    DataSet roleData = await MySQLHelper.FillDataSetBySQLAsync(connectionString, sqlRole, roleParameters);
                    if (roleData.Tables.Count == 0 || roleData.Tables[0].Rows.Count == 0)
                    {
                        result.StatusCode = 404;
                        result.Message = "Nhóm quyền MES không tồn tại.";
                        return result;
                    }

                    const string sqlUser = "SELECT USER_IDX FROM tsuser WHERE USER_ID = @UserID LIMIT 1;";
                    var userParameters = new[]
                    {
                        new MySqlParameter("@UserID", MySqlDbType.VarChar) { Value = userName }
                    };
                    DataSet userData = await MySQLHelper.FillDataSetBySQLAsync(connectionString, sqlUser, userParameters);
                    bool IsNewMesUser = false;
                    if (userData.Tables.Count == 0 || userData.Tables[0].Rows.Count == 0)
                    {
                        string? InitialPassword = GlobalHelper.Password;
                        if (string.IsNullOrWhiteSpace(InitialPassword))
                        {
                            result.StatusCode = 500;
                            result.Message = "Chưa cấu hình mật khẩu khởi tạo tài khoản hệ thống.";
                            return result;
                        }

                        string FullName = fullName?.Trim() ?? string.Empty;
                        if (string.IsNullOrWhiteSpace(FullName))
                        {
                            var Membership = await _MembershipRepository.GetByCondition(o => o.UserName == userName)
                                .FirstOrDefaultAsync();
                            FullName = Membership?.Name?.Trim() ?? string.Empty;
                            if (string.IsNullOrWhiteSpace(FullName))
                            {
                                FullName = userName;
                            }
                        }

                        const string SqlInsertUser = @"INSERT INTO tsuser
                                                       (USER_ID, USER_NM, PW, Dept, Note, DESC_YN, CREATE_DTM, CREATE_USER, UPDATE_DTM, UPDATE_USER)
                                                       VALUES
                                                       (@UserID, @UserName, @Password, '', '', 'Y', NOW(), @UpdateUser, NOW(), @UpdateUser);";
                        var InsertUserParameters = new[]
                        {
                            new MySqlParameter("@UserID", MySqlDbType.VarChar) { Value = userName },
                            new MySqlParameter("@UserName", MySqlDbType.VarChar) { Value = FullName },
                            new MySqlParameter("@Password", MySqlDbType.VarChar) { Value = InitialPassword },
                            new MySqlParameter("@UpdateUser", MySqlDbType.VarChar) { Value = updateUser?.Trim() ?? string.Empty }
                        };
                        string InsertUserResult = await MySQLHelper.ExecuteNonQueryAsync(
                            connectionString,
                            SqlInsertUser,
                            InsertUserParameters);
                        if (!int.TryParse(InsertUserResult, out var InsertedUserRows) || InsertedUserRows <= 0)
                        {
                            result.StatusCode = 500;
                            result.Message = int.TryParse(InsertUserResult, out _)
                                ? "Không thể tạo tài khoản trong hệ thống MES."
                                : InsertUserResult;
                            return result;
                        }

                        userData = await MySQLHelper.FillDataSetBySQLAsync(connectionString, sqlUser, userParameters);
                        if (userData.Tables.Count == 0 || userData.Tables[0].Rows.Count == 0)
                        {
                            result.StatusCode = 500;
                            result.Message = "Không thể lấy thông tin tài khoản MES vừa tạo.";
                            return result;
                        }

                        IsNewMesUser = true;
                    }

                    long userIndex = Convert.ToInt64(userData.Tables[0].Rows[0]["USER_IDX"]);
                    const string SqlCurrentRole = "SELECT AUTH_IDX FROM tsurau WHERE USER_IDX = @UserIndex LIMIT 1;";
                    var CurrentRoleParameters = new[]
                    {
                        new MySqlParameter("@UserIndex", MySqlDbType.Int32) { Value = Convert.ToInt32(userIndex) }
                    };
                    DataSet CurrentRoleData = await MySQLHelper.FillDataSetBySQLAsync(
                        connectionString,
                        SqlCurrentRole,
                        CurrentRoleParameters);
                    bool HasCurrentRole = CurrentRoleData.Tables.Count > 0
                        && CurrentRoleData.Tables[0].Rows.Count > 0;
                    bool HasAssignedRole = HasCurrentRole
                        && CurrentRoleData.Tables[0].Rows[0]["AUTH_IDX"] != DBNull.Value
                        && Convert.ToInt64(CurrentRoleData.Tables[0].Rows[0]["AUTH_IDX"]) > 0;
                    if (HasAssignedRole)
                    {
                        result.Message = "User đã có nhóm quyền MES; giữ nguyên nhóm quyền hiện tại.";
                        return result;
                    }

                    string SqlSaveRole = HasCurrentRole
                        ? @"UPDATE tsurau
                            SET AUTH_IDX = @AuthIndex, UPDATE_DTM = NOW(), UPDATE_USER = @UpdateUser
                            WHERE USER_IDX = @UserIndex AND (AUTH_IDX IS NULL OR AUTH_IDX = 0);"
                        : @"INSERT INTO tsurau (USER_IDX, AUTH_IDX, CREATE_DTM, CREATE_USER)
                            VALUES (@UserIndex, @AuthIndex, NOW(), @UpdateUser);";
                    var SaveRoleParameters = new[]
                    {
                        new MySqlParameter("@UserIndex", MySqlDbType.Int32) { Value = Convert.ToInt32(userIndex) },
                        new MySqlParameter("@AuthIndex", MySqlDbType.Int32) { Value = Convert.ToInt32(roleID) },
                        new MySqlParameter("@UpdateUser", MySqlDbType.VarChar) { Value = updateUser?.Trim() ?? string.Empty }
                    };
                    string SaveRoleResult = await MySQLHelper.ExecuteNonQueryAsync(
                        connectionString,
                        SqlSaveRole,
                        SaveRoleParameters);
                    if (!int.TryParse(SaveRoleResult, out var SavedRoleRows) || SavedRoleRows <= 0)
                    {
                        result.StatusCode = 500;
                        result.Message = int.TryParse(SaveRoleResult, out _)
                            ? "Không thể cập nhật nhóm quyền trong hệ thống MES."
                            : SaveRoleResult;
                        return result;
                    }

                    result.Message = IsNewMesUser
                        ? "Tạo tài khoản và cập nhật nhóm quyền MES thành công."
                        : "Cập nhật nhóm quyền MES thành công.";
                    return result;
                }
                else
                {
                    result.StatusCode = 400;
                    result.Message = "ApplicationID không hỗ trợ cập nhật nhóm quyền ngoài.";
                    return result;
                }

                result.Message = "Cập nhật nhóm quyền thành công.";
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }

            return result;
        }
    }
}

