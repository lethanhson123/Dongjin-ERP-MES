using Microsoft.IdentityModel.Tokens;

namespace Service.Implement
{
    using Microsoft.Extensions.Logging;

    public class MembershipService : BaseService<Membership, IMembershipRepository>
    , IMembershipService
    {
        private readonly IMembershipRepository _MembershipRepository;
        private readonly IMembershipTokenRepository _MembershipTokenRepository;
        private readonly ICategoryDepartmentRepository _CategoryDepartmentRepository;
        private readonly ICategoryPositionRepository _CategoryPositionRepository;
        private readonly IWebHostEnvironment _WebHostEnvironment;

        private readonly ICategoryHRMChucDanhRepository _CategoryHRMChucDanhRepository;
        private readonly ICategoryHRMChuyenNganhRepository _CategoryHRMChuyenNganhRepository;
        private readonly ICategoryHRMDanTocRepository _CategoryHRMDanTocRepository;
        private readonly ICategoryHRMGioiTinhRepository _CategoryHRMGioiTinhRepository;
        private readonly ICategoryHRMHonNhanRepository _CategoryHRMHonNhanRepository;
        private readonly ICategoryHRMKhoiRepository _CategoryHRMKhoiRepository;
        private readonly ICategoryHRMQuanHuyenRepository _CategoryHRMQuanHuyenRepository;
        private readonly ICategoryHRMQuocGiaRepository _CategoryHRMQuocGiaRepository;
        private readonly ICategoryHRMTinhThanhRepository _CategoryHRMTinhThanhRepository;
        private readonly ICategoryHRMTinhTrangLamViecRepository _CategoryHRMTinhTrangLamViecRepository;
        private readonly ICategoryHRMTrinhDoRepository _CategoryHRMTrinhDoRepository;
        private readonly ICategoryHRMXaPhuongRepository _CategoryHRMXaPhuongRepository;
        private readonly ICategoryHRMPhongBanRepository _CategoryHRMPhongBanRepository;
        private readonly ICategoryHRMCapDoToChucRepository _CategoryHRMCapDoToChucRepository;
        private readonly ICategoryHRMDieuKienHopDongRepository _CategoryHRMDieuKienHopDongRepository;
        private readonly IHRMChamCongNhatKyRepository _HRMChamCongNhatKyRepository;
        private readonly ICategoryHRMKyNangRepository _CategoryHRMKyNangRepository;
        private readonly ICategoryProcessRepository _CategoryProcessRepository;


        private readonly IApplicationRepository _ApplicationRepository;
        private readonly IMembershipApplicationRepository _MembershipApplicationRepository;
        private readonly IMembershipDepartmentRepository _MembershipDepartmentRepository;
        private readonly ICompanyRepository _CompanyRepository;
        private readonly IMembershipMenuGroupRepository _MembershipMenuGroupRepository;
        private readonly IMembershipMenuGroupService _MembershipMenuGroupService;





        public MembershipService(IMembershipRepository MembershipRepository
            , IMembershipTokenRepository MembershipTokenRepository
            , ICategoryDepartmentRepository CategoryDepartmentRepository
            , ICategoryPositionRepository CategoryPositionRepository
            , IWebHostEnvironment WebHostEnvironment
            , ICategoryHRMChucDanhRepository CategoryHRMChucDanhRepository
            , ICategoryHRMChuyenNganhRepository CategoryHRMChuyenNganhRepository
            , ICategoryHRMDanTocRepository CategoryHRMDanTocRepository
            , ICategoryHRMGioiTinhRepository CategoryHRMGioiTinhRepository
            , ICategoryHRMHonNhanRepository CategoryHRMHonNhanRepository
            , ICategoryHRMKhoiRepository CategoryHRMKhoiRepository
            , ICategoryHRMQuanHuyenRepository CategoryHRMQuanHuyenRepository
            , ICategoryHRMQuocGiaRepository CategoryHRMQuocGiaRepository
            , ICategoryHRMTinhThanhRepository CategoryHRMTinhThanhRepository
            , ICategoryHRMTinhTrangLamViecRepository CategoryHRMTinhTrangLamViecRepository
            , ICategoryHRMTrinhDoRepository CategoryHRMTrinhDoRepository
            , ICategoryHRMXaPhuongRepository CategoryHRMXaPhuongRepository
            , ICategoryHRMPhongBanRepository CategoryHRMPhongBanRepository
            , ICategoryHRMCapDoToChucRepository CategoryHRMCapDoToChucRepository
            , ICategoryHRMDieuKienHopDongRepository CategoryHRMDieuKienHopDongRepository
            , IHRMChamCongNhatKyRepository HRMChamCongNhatKyRepository
            , ICategoryHRMKyNangRepository CategoryHRMKyNangRepository
            , ICategoryProcessRepository CategoryProcessRepository
            , IApplicationRepository ApplicationRepository
            , IMembershipApplicationRepository MembershipApplicationRepository
            , IMembershipDepartmentRepository membershipDepartmentRepository
            , ICompanyRepository CompanyRepository
            , IMembershipMenuGroupRepository MembershipMenuGroupRepository
            , IMembershipMenuGroupService MembershipMenuGroupService

            ) : base(MembershipRepository)
        {
            _MembershipRepository = MembershipRepository;
            _MembershipTokenRepository = MembershipTokenRepository;
            _CategoryDepartmentRepository = CategoryDepartmentRepository;
            _CategoryPositionRepository = CategoryPositionRepository;
            _WebHostEnvironment = WebHostEnvironment;

            _CategoryHRMChucDanhRepository = CategoryHRMChucDanhRepository;
            _CategoryHRMChuyenNganhRepository = CategoryHRMChuyenNganhRepository;
            _CategoryHRMDanTocRepository = CategoryHRMDanTocRepository;
            _CategoryHRMGioiTinhRepository = CategoryHRMGioiTinhRepository;
            _CategoryHRMHonNhanRepository = CategoryHRMHonNhanRepository;
            _CategoryHRMKhoiRepository = CategoryHRMKhoiRepository;
            _CategoryHRMQuanHuyenRepository = CategoryHRMQuanHuyenRepository;
            _CategoryHRMQuocGiaRepository = CategoryHRMQuocGiaRepository;
            _CategoryHRMTinhThanhRepository = CategoryHRMTinhThanhRepository;
            _CategoryHRMTinhTrangLamViecRepository = CategoryHRMTinhTrangLamViecRepository;
            _CategoryHRMTrinhDoRepository = CategoryHRMTrinhDoRepository;
            _CategoryHRMXaPhuongRepository = CategoryHRMXaPhuongRepository;
            _CategoryHRMPhongBanRepository = CategoryHRMPhongBanRepository;
            _CategoryHRMCapDoToChucRepository = CategoryHRMCapDoToChucRepository;
            _CategoryHRMDieuKienHopDongRepository = CategoryHRMDieuKienHopDongRepository;
            _HRMChamCongNhatKyRepository = HRMChamCongNhatKyRepository;
            _CategoryHRMKyNangRepository = CategoryHRMKyNangRepository;
            _CategoryProcessRepository = CategoryProcessRepository;
            _ApplicationRepository = ApplicationRepository;
            _MembershipApplicationRepository = MembershipApplicationRepository;
            _MembershipDepartmentRepository = membershipDepartmentRepository;
            _CompanyRepository = CompanyRepository;
            _MembershipMenuGroupRepository = MembershipMenuGroupRepository;
            _MembershipMenuGroupService = MembershipMenuGroupService;
        }

        public async Task<BaseResult<OrganizationChartMemberDto>> GetOrganizationMembersPagedAsync(BaseParameter<Membership> BaseParameter)
        {
            var result = new BaseResult<OrganizationChartMemberDto>();
            if (BaseParameter == null || !BaseParameter.CompanyID.HasValue || BaseParameter.CompanyID <= 0)
            {
                result.StatusCode = 400;
                result.Message = "Thiếu công ty để tải danh sách nhân sự.";
                return result;
            }

            var pageIndex = BaseParameter.PageIndex ?? BaseParameter.Page ?? 0;
            var requestedPageSize = BaseParameter.PageSize ?? 20;
            var safePageSize = requestedPageSize switch { 10 => 10, 20 => 20, 50 => 50, 100 => 100, 1000 => 1000, _ => 20 };
            var sortField = BaseParameter.SortField switch
            {
                "Name" => "Name",
                "Department" => "Department",
                "Level" => "Level",
                _ => "UserName"
            };
            var sortDescending = string.Equals(BaseParameter.SortDirection, "desc", StringComparison.OrdinalIgnoreCase);
            var departmentIDs = BaseParameter.ListID != null
                ? BaseParameter.ListID.Where(id => id > 0).Distinct().ToList()
                : null;
            var assignmentStatus = BaseParameter.Action is 1 or 2 ? BaseParameter.Action : null;
            var page = await _MembershipRepository.GetOrganizationMembersPagedAsync(
                BaseParameter.CompanyID.Value, BaseParameter.SearchString, pageIndex, safePageSize,
                sortField, sortDescending, departmentIDs, assignmentStatus);
            result.List = page.Employees.Select(employee => new OrganizationChartMemberDto
            {
                ID = employee.ID,
                CompanyID = employee.CompanyID,
                UserName = employee.UserName,
                Name = employee.Name,
                CategoryHRMPhongBanID = employee.CategoryHRMPhongBanID,
                CategoryHRMPhongBanName = employee.CategoryHRMPhongBanName,
                CategoryHRMCapDoToChucID = employee.CategoryHRMCapDoToChucID,
                DirectManagerMembershipID = employee.DirectManagerMembershipID
            }).ToList();
            await ApplyOrganizationDepartmentNamesAsync(result.List, BaseParameter.Language);
            result.TotalCount = page.Count;
            result.PageIndex = Math.Max(0, pageIndex);
            result.PageSize = safePageSize;
            return result;
        }

        public async Task<BaseResult<OrganizationChartNodeDto>> GetOrganizationChartNodesAsync(BaseParameter<Membership> BaseParameter)
        {
            var result = new BaseResult<OrganizationChartNodeDto>();
            if (BaseParameter == null || !BaseParameter.CompanyID.HasValue || BaseParameter.CompanyID <= 0)
            {
                result.StatusCode = 400;
                result.Message = "Thiếu công ty để tải sơ đồ tổ chức.";
                return result;
            }

            var companyID = BaseParameter.CompanyID.Value;
            var members = await _MembershipRepository.GetOrganizationChartMembersAsync(companyID);
            var levels = await _CategoryHRMCapDoToChucRepository.GetByCompanyIDToListAsync(companyID);
            var levelsByID = levels
                .GroupBy(level => level.ID)
                .ToDictionary(group => group.Key, group => group.First());

            result.List = members.Select(member =>
            {
                levelsByID.TryGetValue(member.CategoryHRMCapDoToChucID ?? 0, out var level);
                return new OrganizationChartNodeDto
                {
                    ID = member.ID,
                    CompanyID = member.CompanyID,
                    UserName = member.UserName,
                    Name = member.Name,
                    NameKorean = member.NameKorean,
                    CategoryHRMPhongBanID = member.CategoryHRMPhongBanID,
                    CategoryHRMPhongBanName = member.CategoryHRMPhongBanName,
                    DepartmentKorean = member.DepartmentKorean,
                    CategoryHRMChucDanhName = member.CategoryHRMChucDanhName,
                    CategoryPositionName = member.CategoryPositionName,
                    PositionKorean = member.PositionKorean,
                    Rank = member.Rank,
                    RankKorean = member.RankKorean,
                    CategoryHRMCapDoToChucID = member.CategoryHRMCapDoToChucID,
                    LevelCode = level?.Code,
                    LevelName = level?.Name,
                    LevelDisplay = level?.Display,
                    LevelDescription = level?.Description,
                    LocalizedLevelName = ResolveOrganizationLevelName(level, BaseParameter.Language, member.CategoryHRMCapDoToChucID),
                    LevelSortOrder = level?.SortOrder,
                    LevelActive = level?.Active,
                    DirectManagerMembershipID = member.DirectManagerMembershipID
                };
            }).ToList();
            await ApplyOrganizationChartDepartmentNamesAsync(result.List, BaseParameter.Language);
            result.TotalCount = result.List.Count;
            return result;
        }

        public async Task<List<OrganizationChartDepartmentOptionDto>> GetOrganizationDepartmentOptionsAsync(BaseParameter<Membership> BaseParameter)
        {
            if (BaseParameter == null || !BaseParameter.CompanyID.HasValue || BaseParameter.CompanyID <= 0)
            {
                return new List<OrganizationChartDepartmentOptionDto>();
            }

            var departments = await _MembershipRepository.GetActiveOrganizationDepartmentsAsync(BaseParameter.CompanyID.Value);
            var options = departments.Select(department => new OrganizationChartDepartmentOptionDto
            {
                Id = department.ID,
                Name = department.Name ?? string.Empty,
                LocalizedName = ResolveOrganizationDepartmentName(department, BaseParameter.Language)
            }).ToList();
            return options;
        }

        private string ResolveOrganizationDepartmentName(CategoryHRMPhongBan department, string? language)
        {
            var names = (language ?? string.Empty).Trim().ToLowerInvariant() switch
            {
                "vi" or "vn" => new[] { department.Description, department.Name, department.Display },
                "kr" or "ko" => new[] { department.Display, department.Name, department.Description },
                _ => new[] { department.Name, department.Display, department.Description }
            };
            return names.FirstOrDefault(name => !string.IsNullOrWhiteSpace(name))?.Trim()
                ?? (string.IsNullOrWhiteSpace(department.Name) ? "—" : department.Name.Trim());
        }

        private async Task ApplyOrganizationDepartmentNamesAsync(List<OrganizationChartMemberDto> members, string? language)
        {
            var departmentIDs = members
                .Where(member => member.CategoryHRMPhongBanID.HasValue && member.CategoryHRMPhongBanID.Value > 0)
                .Select(member => member.CategoryHRMPhongBanID!.Value)
                .Distinct()
                .ToList();
            var departments = departmentIDs.Count > 0
                ? await _CategoryHRMPhongBanRepository.GetByListIDToListAsync(departmentIDs)
                : new List<CategoryHRMPhongBan>();
            var departmentsByID = departments
                .Where(department => department.Active == true)
                .GroupBy(department => department.ID)
                .ToDictionary(group => group.Key, group => group.First());

            foreach (var member in members)
            {
                departmentsByID.TryGetValue(member.CategoryHRMPhongBanID ?? 0, out var department);
                var names = (language ?? string.Empty).Trim().ToLowerInvariant() switch
                {
                    "vi" or "vn" => new[] { department?.Description, department?.Name, department?.Display },
                    "kr" or "ko" => new[] { department?.Display, department?.Name, department?.Description },
                    _ => new[] { department?.Name, department?.Display, department?.Description }
                };
                member.LocalizedDepartmentName = names.FirstOrDefault(name => !string.IsNullOrWhiteSpace(name))?.Trim()
                    ?? (string.IsNullOrWhiteSpace(member.CategoryHRMPhongBanName) ? "—" : member.CategoryHRMPhongBanName.Trim());
            }
        }

        private static string ResolveOrganizationLevelName(CategoryHRMCapDoToChuc? level, string? language, long? levelID)
        {
            var names = (language ?? string.Empty).Trim().ToLowerInvariant() switch
            {
                "vi" or "vn" => new[] { level?.Display, level?.Name, level?.Code },
                "kr" or "ko" => new[] { level?.Name, level?.Display, level?.Code },
                _ => new[] { level?.Name, level?.Display, level?.Code }
            };
            return names.FirstOrDefault(name => !string.IsNullOrWhiteSpace(name))?.Trim()
                ?? (levelID.HasValue ? levelID.Value.ToString() : "—");
        }

        private async Task ApplyOrganizationChartDepartmentNamesAsync(List<OrganizationChartNodeDto> nodes, string? language)
        {
            var departmentIDs = nodes
                .Where(node => node.CategoryHRMPhongBanID.HasValue && node.CategoryHRMPhongBanID.Value > 0)
                .Select(node => node.CategoryHRMPhongBanID!.Value)
                .Distinct()
                .ToList();
            var departments = departmentIDs.Count > 0
                ? await _CategoryHRMPhongBanRepository.GetByListIDToListAsync(departmentIDs)
                : new List<CategoryHRMPhongBan>();
            var departmentsByID = departments
                .Where(department => department.Active == true)
                .GroupBy(department => department.ID)
                .ToDictionary(group => group.Key, group => group.First());

            foreach (var node in nodes)
            {
                departmentsByID.TryGetValue(node.CategoryHRMPhongBanID ?? 0, out var department);
                node.CategoryHRMPhongBanNameEnglish = department?.Name?.Trim();
                node.CategoryHRMPhongBanNameKorean = department?.Display?.Trim();
                node.LocalizedDepartmentName = department != null
                    ? ResolveOrganizationDepartmentName(department, language)
                    : (string.IsNullOrWhiteSpace(node.CategoryHRMPhongBanName) ? "—" : node.CategoryHRMPhongBanName.Trim());
            }
        }

        public async Task<BaseResult<Membership>> GetOrganizationManagerCandidatesAsync(BaseParameter<Membership> BaseParameter)
        {
            var result = new BaseResult<Membership>();
            if (BaseParameter == null || !BaseParameter.CompanyID.HasValue || BaseParameter.CompanyID <= 0)
            {
                result.StatusCode = 400;
                result.Message = "Thiếu công ty để tải danh sách quản lý.";
                return result;
            }

            result.List = await _MembershipRepository.GetOrganizationManagerCandidatesAsync(BaseParameter.CompanyID.Value);
            return result;
        }

        public async Task<BaseResult<Membership>> GetOrganizationDirectManagerIDsAsync(BaseParameter<Membership> BaseParameter)
        {
            var result = new BaseResult<Membership>();
            if (BaseParameter == null || !BaseParameter.CompanyID.HasValue || BaseParameter.CompanyID <= 0)
            {
                result.StatusCode = 400;
                result.Message = "Thiếu công ty để kiểm tra liên kết quản lý.";
                return result;
            }

            result.ListID = await _MembershipRepository.GetOrganizationDirectManagerIDsAsync(BaseParameter.CompanyID.Value);
            return result;
        }

        public async Task<BaseResult<Membership>> UpdateOrganizationAssignmentAsync(BaseParameter<Membership> BaseParameter)
        {
            var result = new BaseResult<Membership>();
            var membership = BaseParameter?.BaseModel;
            if (membership == null || membership.ID <= 0)
            {
                result.StatusCode = 400;
                result.Message = "Thiếu nhân viên cần cập nhật.";
                return result;
            }

            var updateResult = await _MembershipRepository.UpdateOrganizationAssignmentAsync(
                membership.ID, membership.CategoryHRMCapDoToChucID, membership.DirectManagerMembershipID);
            result.Count = updateResult.Count;
            if (!updateResult.IsValid)
            {
                result.StatusCode = 400;
                result.Message = updateResult.Message;
            }
            else
            {
                result.BaseModel = membership;
            }
            return result;
        }

        public override void BaseInitialization(Membership model)
        {
            string folderPathRoot = Path.Combine(_WebHostEnvironment.WebRootPath, model.GetType().Name);
            bool isFolderExists = System.IO.Directory.Exists(folderPathRoot);
            if (!isFolderExists)
            {
                System.IO.Directory.CreateDirectory(folderPathRoot);
            }
            string fileName = model.GetType().Name + "_" + GlobalHelper.InitializationDateTimeCode + ".json";
            string path = Path.Combine(folderPathRoot, fileName);
            bool isFileExists = System.IO.File.Exists(path);
            if (!isFileExists)
            {
                var List = GetAllToList();
                string json = JsonConvert.SerializeObject(List);
                using (FileStream fs = new FileStream(path, FileMode.Create))
                {
                    using (StreamWriter w = new StreamWriter(fs, Encoding.UTF8))
                    {
                        w.WriteLine(json);
                    }
                }
            }
        }
        public override void InitializationSave(Membership model)
        {
            BaseInitialization(model);
            model.GUID = model.GUID ?? GlobalHelper.InitializationGUICode;
            model.Password = model.Password ?? GlobalHelper.Password;
            model.CompanyID = model.CompanyID ?? GlobalHelper.CompanyID;
            if (model.Active != true)
            {
                model.CategoryHRMTinhTrangLamViecID = 15;
            }
            if (model.CompanyID > 0)
            {
                var Company = _CompanyRepository.GetByID(model.CompanyID.Value);
                if (Company != null)
                {
                    model.CompanyName = Company.Name;
                }
            }
            if (model.CategoryDepartmentID > 0)
            {
                var CategoryDepartment = _CategoryDepartmentRepository.GetByID(model.CategoryDepartmentID.Value);
                if (CategoryDepartment != null)
                {
                    model.CategoryDepartmentName = CategoryDepartment.Name;
                    model.IsOffice = model.IsOffice ?? CategoryDepartment.IsOffice;
                    model.IsOffice = model.IsOffice ?? false;
                }
            }
            if (model.CategoryPositionID > 0)
            {
                var CategoryPosition = _CategoryPositionRepository.GetByID(model.CategoryPositionID.Value);
                if (CategoryPosition != null)
                {
                    model.CategoryPositionName = CategoryPosition.Name;
                }
            }
            if (model.MembershipMenuGroupID > 0)
            {
                var MembershipMenuGroup = _MembershipMenuGroupRepository.GetByID(model.MembershipMenuGroupID.Value);
                if (MembershipMenuGroup != null)
                {
                    model.MembershipMenuGroupName = MembershipMenuGroup.Name;
                }
            }
            else
            {
                model.MembershipMenuGroupID = null;
                model.MembershipMenuGroupName = null;
            }
            if (!string.IsNullOrEmpty(model.Name))
            {
                model.Code = model.Name.Trim();
                model.Code = model.Code.Replace(" ", "");
                model.Code = model.Code.Replace(" ", "");
                model.Code = model.Code.Replace(" ", "");
                model.Code = GlobalHelper.SetName(model.Code);
            }
            model.URL = GlobalHelper.TraceabilitySite + "EmployeeInfo/" + model.UserName;

        }

        private async Task SyncPasswordToLegacySystemsAsync(string userName, string plainPassword, bool isTemporaryPassword, string ipAddress)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrEmpty(plainPassword))
                {
                    return;
                }

                var passwordHash = CreateLegacyPasswordHash(plainPassword);
                var mesPasswordValue = isTemporaryPassword ? plainPassword : passwordHash;

                var radUpdatedRows = await UpdateRadPasswordAsync(userName, passwordHash);
                var mesResult = await SyncPasswordToMesAsync(userName, mesPasswordValue, isTemporaryPassword, ipAddress);

                // Một dòng duy nhất cho biết từng hệ legacy đã cập nhật bao nhiêu dòng (-1 = lỗi/chưa cấu hình).
                Console.WriteLine("[PasswordFlow] Legacy sync done. UserName=" + userName
                    + ", RAD=" + radUpdatedRows
                    + ", MES_DJG=" + mesResult.DjgUpdatedRows
                    + ", MES_DJM=" + mesResult.DjmUpdatedRows);
            }
            catch
            {
                // Lỗi đồng bộ legacy không được làm thay đổi kết quả lưu mật khẩu ERP.
                Console.WriteLine("[PasswordFlow] Legacy sync failed. UserName=" + userName);
            }
        }

        private async Task<(int DjgUpdatedRows, int DjmUpdatedRows)> SyncPasswordToMesAsync(
            string userName,
            string passwordValue,
            bool isTemporaryPassword,
            string ipAddress)
        {
            var djgUpdatedRows = await UpdateMesPasswordAsync(
                GlobalHelper.MariaDBConectionString,
                userName,
                passwordValue);
            if (!isTemporaryPassword && djgUpdatedRows > 0)
            {
                await InsertMesPasswordHistoryAsync(GlobalHelper.MariaDBConectionString, userName, ipAddress);
            }

            var djmUpdatedRows = await UpdateMesPasswordAsync(
                GlobalHelper.MariaDBConectionStringDJM,
                userName,
                passwordValue);
            if (!isTemporaryPassword && djmUpdatedRows > 0)
            {
                await InsertMesPasswordHistoryAsync(GlobalHelper.MariaDBConectionStringDJM, userName, ipAddress);
            }

            return (djgUpdatedRows, djmUpdatedRows);
        }

        private async Task InsertMesPasswordHistoryAsync(string connectionString, string userName, string ipAddress)
        {
            if (string.IsNullOrWhiteSpace(connectionString) || string.IsNullOrWhiteSpace(userName))
            {
                return;
            }

            // Giữ lịch sử MES tách biệt để lỗi schema legacy không ảnh hưởng mật khẩu ERP.
            const string sql = "INSERT INTO TSUSER_ChangePassHisstory (UserAccount, ChangePasswordTime, IPConnected) VALUES (@UserName, NOW(), @IPAddress)";

            try
            {
                await MySQLHelper.ExecuteNonQueryAsync(
                    connectionString,
                    sql,
                    new MySqlParameter("@UserName", userName),
                    new MySqlParameter("@IPAddress", string.IsNullOrWhiteSpace(ipAddress) ? "Unknown" : ipAddress));
            }
            catch
            {
            }
        }

        private string CreateLegacyPasswordHash(string plainPassword)
        {
            return SecurityHelper.HashPassword(plainPassword);
        }

        private async Task<int> UpdateRadPasswordAsync(string employeeCode, string passwordHash)
        {
            if (string.IsNullOrWhiteSpace(GlobalHelper.RD_MariaDBConectionString))
            {
                // -1: chưa cấu hình kết nối nên không xác định được kết quả.
                return -1;
            }

            // Giữ SQL tách biệt để schema RAD thay đổi không ảnh hưởng luồng lưu mật khẩu ERP.
            const string sql = "UPDATE ContactPerson SET Password = @Password WHERE EmployeeCode = @EmployeeCode";

            try
            {
                var updateResult = await MySQLHelper.ExecuteNonQueryAsync(
                    GlobalHelper.RD_MariaDBConectionString,
                    sql,
                    new MySqlParameter("@Password", passwordHash),
                    new MySqlParameter("@EmployeeCode", employeeCode));

                return int.TryParse(updateResult, out var updatedRows) ? updatedRows : 0;
            }
            catch
            {
                return -1;
            }
        }

        private async Task<int> UpdateMesPasswordAsync(string connectionString, string userName, string passwordValue)
        {
            if (string.IsNullOrWhiteSpace(connectionString)
                || string.IsNullOrWhiteSpace(userName)
                || string.IsNullOrEmpty(passwordValue))
            {
                // -1: chưa cấu hình kết nối nên không xác định được kết quả.
                return -1;
            }

            // Giữ SQL tách biệt để schema MES thay đổi không ảnh hưởng luồng lưu mật khẩu ERP.
            const string sql = "UPDATE tsuser SET PW = @Password WHERE USER_ID = @UserName AND DESC_YN = 'Y'";

            try
            {
                var updateResult = await MySQLHelper.ExecuteNonQueryAsync(
                    connectionString,
                    sql,
                    new MySqlParameter("@Password", passwordValue),
                    new MySqlParameter("@UserName", userName));

                return int.TryParse(updateResult, out var updatedRows) ? updatedRows : 0;
            }
            catch
            {
                return -1;
            }
        }

        public virtual void InitializationSave2026(Membership model)
        {
            BaseInitialization(model);
            model.CompanyID = model.CompanyID ?? GlobalHelper.CompanyID;
            model.CategoryHRMQuocGiaID = model.CategoryHRMQuocGiaID ?? 13;
            model.NguyenQuanID = model.NguyenQuanID ?? 13;
            model.CategoryHRMTinhThanhID = model.CategoryHRMTinhThanhID ?? model.NguyenQuanID;
            model.CategoryHRMTinhThanhName = model.CategoryHRMTinhThanhName ?? model.NguyenQuanName;
            if (model.Active != true)
            {
                model.CategoryHRMTinhTrangLamViecID = 15;
                model.Password = null;
            }

            switch (model.CompanyID)
            {
                case 16:
                    model.CategoryDepartmentID = model.CategoryDepartmentID ?? 23;
                    break;
                case 17:
                    model.CategoryDepartmentID = model.CategoryDepartmentID ?? 188;
                    break;
            }
            if (model.CompanyID > 0)
            {
                var Company = _CompanyRepository.GetByID(model.CompanyID.Value);
                if (Company != null)
                {
                    model.CompanyName = Company.Name;
                }
            }
            if (!string.IsNullOrEmpty(model.CategoryHRMChucDanhName))
            {
                model.CategoryHRMChucDanhName = model.CategoryHRMChucDanhName.Trim();
                if (model.CategoryHRMChucDanhName.ToLower().Contains("nhân viên")
                    || model.CategoryHRMChucDanhName.ToLower().Contains("phó phòng")
                    || model.CategoryHRMChucDanhName.ToLower().Contains("trưởng phòng")
                    || model.CategoryHRMChucDanhName.ToLower().Contains("manager")
                    || model.CategoryHRMChucDanhName.ToLower().Contains("kế toán")
                    || model.CategoryHRMChucDanhName.ToLower().Contains("spervisor")
                    || model.CategoryHRMChucDanhName.ToLower().Contains("supervisor")
                    || model.CategoryHRMChucDanhName.ToLower().Contains("assistant manager")
                    || model.CategoryHRMChucDanhName.ToLower().Contains("staff"))
                {
                    switch (model.CompanyID)
                    {
                        case 16:
                            model.CategoryDepartmentID = 14;
                            break;
                        case 17:
                            model.CategoryDepartmentID = 194;
                            break;
                    }
                }
            }
            if (!string.IsNullOrEmpty(model.CategoryHRMKhoiName))
            {
                model.CategoryHRMKhoiName = model.CategoryHRMKhoiName.Trim();
                if (model.CategoryHRMKhoiName.ToLower().Contains("gián tiếp"))
                {
                    model.IsOffice = true;
                    switch (model.CompanyID)
                    {
                        case 16:
                            model.CategoryDepartmentID = 14;
                            break;
                        case 17:
                            model.CategoryDepartmentID = 194;
                            break;
                    }
                    if (model.CategoryHRMKhoiName.ToLower().Contains("trực tiếp"))
                    {
                        model.IsOffice = null;
                    }
                }
            }

            if (model.CategoryDepartmentID > 0)
            {
                var CategoryDepartment = _CategoryDepartmentRepository.GetByID(model.CategoryDepartmentID.Value);
                if (CategoryDepartment != null)
                {
                    model.CategoryDepartmentName = CategoryDepartment.Name;
                    model.IsOffice = CategoryDepartment.IsOffice;
                }
            }
            if (model.CategoryPositionID > 0)
            {
                var CategoryPosition = _CategoryPositionRepository.GetByID(model.CategoryPositionID.Value);
                if (CategoryPosition != null)
                {
                    model.CategoryPositionName = CategoryPosition.Name;
                }
            }
            if (model.CategoryHRMKhoiID > 0)
            {
                var CategoryHRMKhoi = _CategoryHRMKhoiRepository.GetByID(model.CategoryHRMKhoiID.Value);
                model.CategoryHRMKhoiName = CategoryHRMKhoi.Name;
            }
            else
            {
                if (!string.IsNullOrEmpty(model.CategoryHRMKhoiName))
                {
                    var CategoryHRMKhoi = _CategoryHRMKhoiRepository.GetByName(model.CategoryHRMKhoiName);
                    if (CategoryHRMKhoi.ID == 0)
                    {
                        CategoryHRMKhoi.Active = true;
                        CategoryHRMKhoi.Name = model.CategoryHRMKhoiName;
                        _CategoryHRMKhoiRepository.Add(CategoryHRMKhoi);
                    }
                    model.CategoryHRMKhoiID = CategoryHRMKhoi.ID;
                }
            }
            if (model.CategoryHRMDanTocID > 0)
            {
                var CategoryHRMDanToc = _CategoryHRMDanTocRepository.GetByID(model.CategoryHRMDanTocID.Value);
                model.CategoryHRMDanTocName = CategoryHRMDanToc.Name;
            }
            else
            {
                if (!string.IsNullOrEmpty(model.CategoryHRMDanTocName))
                {
                    var CategoryHRMDanToc = _CategoryHRMDanTocRepository.GetByName(model.CategoryHRMDanTocName);
                    if (CategoryHRMDanToc.ID == 0)
                    {
                        CategoryHRMDanToc.Active = true;
                        CategoryHRMDanToc.Name = model.CategoryHRMDanTocName;
                        _CategoryHRMDanTocRepository.Add(CategoryHRMDanToc);
                    }
                    model.CategoryHRMDanTocID = CategoryHRMDanToc.ID;
                }
            }
            if (model.CategoryHRMGioiTinhID > 0)
            {
                var CategoryHRMGioiTinh = _CategoryHRMGioiTinhRepository.GetByID(model.CategoryHRMGioiTinhID.Value);
                model.CategoryHRMGioiTinhName = CategoryHRMGioiTinh.Name;
            }
            else
            {
                if (!string.IsNullOrEmpty(model.CategoryHRMGioiTinhName))
                {
                    var CategoryHRMGioiTinh = _CategoryHRMGioiTinhRepository.GetByName(model.CategoryHRMGioiTinhName);
                    if (CategoryHRMGioiTinh.ID == 0)
                    {
                        CategoryHRMGioiTinh.Active = true;
                        CategoryHRMGioiTinh.Name = model.CategoryHRMGioiTinhName;
                        _CategoryHRMGioiTinhRepository.Add(CategoryHRMGioiTinh);
                    }
                    model.CategoryHRMGioiTinhID = CategoryHRMGioiTinh.ID;
                }
            }
            if (model.CategoryHRMHonNhanID > 0)
            {
                var CategoryHRMHonNhan = _CategoryHRMHonNhanRepository.GetByID(model.CategoryHRMHonNhanID.Value);
                model.CategoryHRMHonNhanName = CategoryHRMHonNhan.Name;
            }
            else
            {
                if (!string.IsNullOrEmpty(model.CategoryHRMHonNhanName))
                {
                    var CategoryHRMHonNhan = _CategoryHRMHonNhanRepository.GetByName(model.CategoryHRMHonNhanName);
                    if (CategoryHRMHonNhan.ID == 0)
                    {
                        CategoryHRMHonNhan.Active = true;
                        CategoryHRMHonNhan.Name = model.CategoryHRMHonNhanName;
                        _CategoryHRMHonNhanRepository.Add(CategoryHRMHonNhan);
                    }
                    model.CategoryHRMHonNhanID = CategoryHRMHonNhan.ID;
                }
            }
            if (model.CategoryHRMTrinhDoID > 0)
            {
                var CategoryHRMTrinhDo = _CategoryHRMTrinhDoRepository.GetByID(model.CategoryHRMTrinhDoID.Value);
                model.CategoryHRMTrinhDoName = CategoryHRMTrinhDo.Name;
            }
            else
            {
                if (!string.IsNullOrEmpty(model.CategoryHRMTrinhDoName))
                {
                    var CategoryHRMTrinhDo = _CategoryHRMTrinhDoRepository.GetByName(model.CategoryHRMTrinhDoName);
                    if (CategoryHRMTrinhDo.ID == 0)
                    {
                        CategoryHRMTrinhDo.Active = true;
                        CategoryHRMTrinhDo.Name = model.CategoryHRMTrinhDoName;
                        _CategoryHRMTrinhDoRepository.Add(CategoryHRMTrinhDo);
                    }
                    model.CategoryHRMTrinhDoID = CategoryHRMTrinhDo.ID;
                }
            }

            if (model.NguyenQuanID > 0)
            {
                var CategoryHRMTinhThanh = _CategoryHRMTinhThanhRepository.GetByID(model.NguyenQuanID.Value);
                model.NguyenQuanName = CategoryHRMTinhThanh.Name;
                model.NguyenQuanCode = CategoryHRMTinhThanh.Code;
            }
            else
            {
                if (!string.IsNullOrEmpty(model.NguyenQuanCode))
                {
                    var CategoryHRMTinhThanh = _CategoryHRMTinhThanhRepository.GetByCode(model.NguyenQuanCode);
                    if (CategoryHRMTinhThanh.ID == 0)
                    {
                        CategoryHRMTinhThanh.Active = true;
                        CategoryHRMTinhThanh.Name = model.NguyenQuanName;
                        CategoryHRMTinhThanh.Code = model.NguyenQuanCode;
                        _CategoryHRMTinhThanhRepository.Add(CategoryHRMTinhThanh);
                    }
                    model.NguyenQuanID = CategoryHRMTinhThanh.ID;
                }
            }
            if (model.CategoryHRMTinhThanhID > 0)
            {
                var CategoryHRMTinhThanh = _CategoryHRMTinhThanhRepository.GetByID(model.CategoryHRMTinhThanhID.Value);
                model.CategoryHRMTinhThanhName = CategoryHRMTinhThanh.Name;
            }
            else
            {
                if (!string.IsNullOrEmpty(model.CategoryHRMTinhThanhName))
                {
                    var CategoryHRMTinhThanh = _CategoryHRMTinhThanhRepository.GetByName(model.CategoryHRMTinhThanhName);
                    if (CategoryHRMTinhThanh.ID == 0)
                    {
                        CategoryHRMTinhThanh.Active = true;
                        CategoryHRMTinhThanh.Name = model.CategoryHRMTinhThanhName;
                        _CategoryHRMTinhThanhRepository.Add(CategoryHRMTinhThanh);
                    }
                    model.CategoryHRMTinhThanhID = CategoryHRMTinhThanh.ID;
                }
            }
            if (model.CategoryHRMQuanHuyenID > 0)
            {
                var CategoryHRMQuanHuyen = _CategoryHRMQuanHuyenRepository.GetByID(model.CategoryHRMQuanHuyenID.Value);
                model.CategoryHRMQuanHuyenName = CategoryHRMQuanHuyen.Name;
            }
            else
            {
                if (!string.IsNullOrEmpty(model.CategoryHRMQuanHuyenName))
                {
                    var CategoryHRMQuanHuyen = _CategoryHRMQuanHuyenRepository.GetByName(model.CategoryHRMQuanHuyenName);
                    if (CategoryHRMQuanHuyen.ID == 0)
                    {
                        CategoryHRMQuanHuyen.Active = true;
                        CategoryHRMQuanHuyen.Name = model.CategoryHRMQuanHuyenName;
                        _CategoryHRMQuanHuyenRepository.Add(CategoryHRMQuanHuyen);
                    }
                    model.CategoryHRMQuanHuyenID = CategoryHRMQuanHuyen.ID;
                }
            }
            if (model.CategoryHRMXaPhuongID > 0)
            {
                var CategoryHRMXaPhuong = _CategoryHRMXaPhuongRepository.GetByID(model.CategoryHRMXaPhuongID.Value);
                model.CategoryHRMXaPhuongName = CategoryHRMXaPhuong.Name;
            }
            else
            {
                if (!string.IsNullOrEmpty(model.CategoryHRMXaPhuongName))
                {
                    var CategoryHRMXaPhuong = _CategoryHRMXaPhuongRepository.GetByName(model.CategoryHRMXaPhuongName);
                    if (CategoryHRMXaPhuong.ID == 0)
                    {
                        CategoryHRMXaPhuong.Active = true;
                        CategoryHRMXaPhuong.Name = model.CategoryHRMXaPhuongName;
                        _CategoryHRMXaPhuongRepository.Add(CategoryHRMXaPhuong);
                    }
                    model.CategoryHRMXaPhuongID = CategoryHRMXaPhuong.ID;
                }
            }
            if (model.CategoryHRMChucDanhID > 0)
            {
                var CategoryHRMChucDanh = _CategoryHRMChucDanhRepository.GetByID(model.CategoryHRMChucDanhID.Value);
                model.CategoryHRMChucDanhName = CategoryHRMChucDanh.Name;
            }
            else
            {
                if (!string.IsNullOrEmpty(model.CategoryHRMChucDanhName))
                {
                    var CategoryHRMChucDanh = _CategoryHRMChucDanhRepository.GetByName(model.CategoryHRMChucDanhName);
                    if (CategoryHRMChucDanh.ID == 0)
                    {
                        CategoryHRMChucDanh.Active = true;
                        CategoryHRMChucDanh.Name = model.CategoryHRMChucDanhName;
                        _CategoryHRMChucDanhRepository.Add(CategoryHRMChucDanh);
                    }
                    model.CategoryHRMChucDanhID = CategoryHRMChucDanh.ID;
                }
            }
            if (model.CategoryHRMTinhTrangLamViecID > 0)
            {
                var CategoryHRMTinhTrangLamViec = _CategoryHRMTinhTrangLamViecRepository.GetByID(model.CategoryHRMTinhTrangLamViecID.Value);
                model.CategoryHRMTinhTrangLamViecName = CategoryHRMTinhTrangLamViec.Name;
            }
            else
            {
                if (!string.IsNullOrEmpty(model.CategoryHRMTinhTrangLamViecName))
                {
                    var CategoryHRMTinhTrangLamViec = _CategoryHRMTinhTrangLamViecRepository.GetByName(model.CategoryHRMTinhTrangLamViecName);
                    if (CategoryHRMTinhTrangLamViec.ID == 0)
                    {
                        CategoryHRMTinhTrangLamViec.Active = true;
                        CategoryHRMTinhTrangLamViec.Name = model.CategoryHRMTinhTrangLamViecName;
                        _CategoryHRMTinhTrangLamViecRepository.Add(CategoryHRMTinhTrangLamViec);
                    }
                    model.CategoryHRMTinhTrangLamViecID = CategoryHRMTinhTrangLamViec.ID;
                }
            }
            if (model.CategoryHRMChuyenNganhID > 0)
            {
                var CategoryHRMChuyenNganh = _CategoryHRMChuyenNganhRepository.GetByID(model.CategoryHRMChuyenNganhID.Value);
                model.CategoryHRMChuyenNganhName = CategoryHRMChuyenNganh.Name;
            }
            else
            {
                if (!string.IsNullOrEmpty(model.CategoryHRMChuyenNganhName))
                {
                    var CategoryHRMChuyenNganh = _CategoryHRMChuyenNganhRepository.GetByName(model.CategoryHRMChuyenNganhName);
                    if (CategoryHRMChuyenNganh.ID == 0)
                    {
                        CategoryHRMChuyenNganh.Active = true;
                        CategoryHRMChuyenNganh.Name = model.CategoryHRMChuyenNganhName;
                        _CategoryHRMChuyenNganhRepository.Add(CategoryHRMChuyenNganh);
                    }
                    model.CategoryHRMChuyenNganhID = CategoryHRMChuyenNganh.ID;
                }
            }
            if (model.CategoryHRMQuocGiaID > 0)
            {
                var CategoryHRMQuocGia = _CategoryHRMQuocGiaRepository.GetByID(model.CategoryHRMQuocGiaID.Value);
                model.CategoryHRMQuocGiaName = CategoryHRMQuocGia.Name;
            }
            else
            {
                if (!string.IsNullOrEmpty(model.CategoryHRMQuocGiaName))
                {
                    var CategoryHRMQuocGia = _CategoryHRMQuocGiaRepository.GetByName(model.CategoryHRMQuocGiaName);
                    if (CategoryHRMQuocGia.ID == 0)
                    {
                        CategoryHRMQuocGia.Active = true;
                        CategoryHRMQuocGia.Name = model.CategoryHRMQuocGiaName;
                        _CategoryHRMQuocGiaRepository.Add(CategoryHRMQuocGia);
                    }
                    model.CategoryHRMQuocGiaID = CategoryHRMQuocGia.ID;
                }
            }
            if (model.CategoryHRMPhongBanID > 0)
            {
                var categoryHRMPhongBan = _CategoryHRMPhongBanRepository.GetByID(model.CategoryHRMPhongBanID.Value);
                if (categoryHRMPhongBan != null && categoryHRMPhongBan.ID > 0)
                {
                    model.CategoryHRMPhongBanName = categoryHRMPhongBan.Name;
                }
            }
            else if (!string.IsNullOrWhiteSpace(model.CategoryHRMPhongBanName))
            {
                var categoryHRMPhongBan = _CategoryHRMPhongBanRepository.GetByName(model.CategoryHRMPhongBanName.Trim());
                if (categoryHRMPhongBan != null && categoryHRMPhongBan.ID > 0)
                {
                    model.CategoryHRMPhongBanID = categoryHRMPhongBan.ID;
                    model.CategoryHRMPhongBanName = categoryHRMPhongBan.Name;
                }
            }
            if (model.CategoryHRMDieuKienHopDongID > 0)
            {
                var contractCondition = _CategoryHRMDieuKienHopDongRepository.GetByID(model.CategoryHRMDieuKienHopDongID.Value);
                if (contractCondition != null && contractCondition.ID > 0)
                {
                    model.CategoryHRMDieuKienHopDongName = contractCondition.Name;
                }
                else
                {
                    model.CategoryHRMDieuKienHopDongID = null;
                }
            }
            else if (!string.IsNullOrWhiteSpace(model.ContractCondition))
            {
                var legacyContractCondition = _CategoryHRMDieuKienHopDongRepository.GetByName(model.ContractCondition.Trim());
                if (legacyContractCondition != null && legacyContractCondition.ID > 0)
                {
                    model.CategoryHRMDieuKienHopDongID = legacyContractCondition.ID;
                    model.CategoryHRMDieuKienHopDongName = legacyContractCondition.Name;
                }
                else
                {
                    model.CategoryHRMDieuKienHopDongID = null;
                    model.CategoryHRMDieuKienHopDongName = null;
                }
            }
            model.NganHang = model.NganHang ?? "MSB";
            model.CCCDNoiCap = model.CCCDNoiCap ?? "Cục Cảnh Sát Quản Lý Hành Chính Về Trật Tự Xã Hội";
            model.CCCDNgayCap = model.CCCDNgayCap ?? GlobalHelper.InitializationDateTime;
            model.NgaySinh = model.NgaySinh ?? GlobalHelper.InitializationDateTime;
            model.NgayVaoLam = model.NgayVaoLam ?? GlobalHelper.InitializationDateTime;
            model.Tuoi = GlobalHelper.InitializationDateTime.Year - model.NgaySinh.Value.Year;
            TimeSpan difference = GlobalHelper.InitializationDateTime - model.NgayVaoLam.Value;
            model.Year = (int)(difference.TotalDays / 365);
            model.Month = (int)(difference.TotalDays % 365 / 30);
            model.Day = (int)(difference.TotalDays % 365 % 30);

            if (model.Active == true)
            {
                model.CategoryHRMTinhTrangLamViecID = 13;
                var CategoryHRMTinhTrangLamViec = _CategoryHRMTinhTrangLamViecRepository.GetByID(model.CategoryHRMTinhTrangLamViecID.Value);
                model.CategoryHRMTinhTrangLamViecName = CategoryHRMTinhTrangLamViec.Name;
            }

            if (model.CategoryHRMTinhTrangLamViecID == 15)
            {
                model.Active = false;
            }
            if (model.NgayNghiViec != null)
            {
                model.Active = false;
            }
            model.Name = model.Name ?? GlobalHelper.InitializationString;
            if (!string.IsNullOrEmpty(model.Name))
            {
                model.Search = model.Name.Trim();
                model.Search = model.Search.Replace(" ", "");
                model.Search = model.Search.Replace(" ", "");
                model.Search = model.Search.Replace(" ", "");
                model.Search = GlobalHelper.SetName(model.Search);
            }
            //model.Display = model.Display ?? model.Name.ToUpper();
        }

        public virtual void InitializationSave20260929(Membership model)
        {
            BaseInitialization(model);
            model.CompanyID = model.CompanyID ?? GlobalHelper.CompanyID;
            model.CategoryHRMQuocGiaID = model.CategoryHRMQuocGiaID ?? 13;
            model.NguyenQuanID = model.NguyenQuanID ?? 13;
            model.CategoryHRMTinhThanhID = model.CategoryHRMTinhThanhID ?? model.NguyenQuanID;
            model.CategoryHRMTinhThanhName = model.CategoryHRMTinhThanhName ?? model.NguyenQuanName;
            if (model.Active != true)
            {
                model.CategoryHRMTinhTrangLamViecID = 15;
                model.Password = null;
            }

            switch (model.CompanyID)
            {
                case 16:
                    model.CategoryDepartmentID = model.CategoryDepartmentID ?? 23;
                    break;
                case 17:
                    model.CategoryDepartmentID = model.CategoryDepartmentID ?? 188;
                    break;
            }
            if (model.CompanyID > 0)
            {
                var Company = _CompanyRepository.GetByID(model.CompanyID.Value);
                if (Company != null)
                {
                    model.CompanyName = Company.Name;
                }
            }
            if (!string.IsNullOrEmpty(model.CategoryHRMChucDanhName))
            {
                model.CategoryHRMChucDanhName = model.CategoryHRMChucDanhName.Trim();
                if (model.CategoryHRMChucDanhName.ToLower().Contains("nhân viên")
                    || model.CategoryHRMChucDanhName.ToLower().Contains("phó phòng")
                    || model.CategoryHRMChucDanhName.ToLower().Contains("trưởng phòng")
                    || model.CategoryHRMChucDanhName.ToLower().Contains("manager")
                    || model.CategoryHRMChucDanhName.ToLower().Contains("kế toán")
                    || model.CategoryHRMChucDanhName.ToLower().Contains("spervisor")
                    || model.CategoryHRMChucDanhName.ToLower().Contains("supervisor")
                    || model.CategoryHRMChucDanhName.ToLower().Contains("assistant manager")
                    || model.CategoryHRMChucDanhName.ToLower().Contains("staff"))
                {
                    switch (model.CompanyID)
                    {
                        case 16:
                            model.CategoryDepartmentID = 14;
                            break;
                        case 17:
                            model.CategoryDepartmentID = 194;
                            break;
                    }
                }
            }
            if (model.CategoryDepartmentID > 0)
            {
                var CategoryDepartment = _CategoryDepartmentRepository.GetByID(model.CategoryDepartmentID.Value);
                if (CategoryDepartment != null)
                {
                    model.CategoryDepartmentName = CategoryDepartment.Name;
                    model.IsOffice = CategoryDepartment.IsOffice;
                }
            }
            if (!string.IsNullOrEmpty(model.CategoryHRMKhoiName))
            {
                model.CategoryHRMKhoiName = model.CategoryHRMKhoiName.Trim();
                if (model.CategoryHRMKhoiName.ToLower().Contains("gián tiếp"))
                {
                    model.IsOffice = true;
                    switch (model.CompanyID)
                    {
                        case 16:
                            model.CategoryDepartmentID = 14;
                            break;
                        case 17:
                            model.CategoryDepartmentID = 194;
                            break;
                    }
                }
                else
                {
                    if (model.CategoryHRMKhoiName.ToLower().Contains("trực tiếp"))
                    {
                        model.IsOffice = false;
                    }
                }
            }

            if (model.CategoryPositionID > 0)
            {
                var CategoryPosition = _CategoryPositionRepository.GetByID(model.CategoryPositionID.Value);
                if (CategoryPosition != null)
                {
                    model.CategoryPositionName = CategoryPosition.Name;
                }
            }

            if (!string.IsNullOrEmpty(model.CategoryHRMKhoiName))
            {
                var CategoryHRMKhoi = _CategoryHRMKhoiRepository.GetByName(model.CategoryHRMKhoiName);
                if (CategoryHRMKhoi.ID == 0)
                {
                    CategoryHRMKhoi.Active = true;
                    CategoryHRMKhoi.Name = model.CategoryHRMKhoiName;
                    _CategoryHRMKhoiRepository.Add(CategoryHRMKhoi);
                }
                model.CategoryHRMKhoiID = CategoryHRMKhoi.ID;
            }

            if (model.CategoryHRMKhoiID > 0)
            {
                var CategoryHRMKhoi = _CategoryHRMKhoiRepository.GetByID(model.CategoryHRMKhoiID.Value);
                model.CategoryHRMKhoiName = CategoryHRMKhoi.Name;
            }
            else
            {
                if (!string.IsNullOrEmpty(model.CategoryHRMKhoiName))
                {
                    var CategoryHRMKhoi = _CategoryHRMKhoiRepository.GetByName(model.CategoryHRMKhoiName);
                    if (CategoryHRMKhoi.ID == 0)
                    {
                        CategoryHRMKhoi.Active = true;
                        CategoryHRMKhoi.Name = model.CategoryHRMKhoiName;
                        _CategoryHRMKhoiRepository.Add(CategoryHRMKhoi);
                    }
                    model.CategoryHRMKhoiID = CategoryHRMKhoi.ID;
                }
            }

            if (model.CategoryHRMDanTocID > 0)
            {
                var CategoryHRMDanToc = _CategoryHRMDanTocRepository.GetByID(model.CategoryHRMDanTocID.Value);
                model.CategoryHRMDanTocName = CategoryHRMDanToc.Name;
            }
            else
            {
                if (!string.IsNullOrEmpty(model.CategoryHRMDanTocName))
                {
                    var CategoryHRMDanToc = _CategoryHRMDanTocRepository.GetByName(model.CategoryHRMDanTocName);
                    if (CategoryHRMDanToc.ID == 0)
                    {
                        CategoryHRMDanToc.Active = true;
                        CategoryHRMDanToc.Name = model.CategoryHRMDanTocName;
                        _CategoryHRMDanTocRepository.Add(CategoryHRMDanToc);
                    }
                    model.CategoryHRMDanTocID = CategoryHRMDanToc.ID;
                }
            }
            if (model.CategoryHRMGioiTinhID > 0)
            {
                var CategoryHRMGioiTinh = _CategoryHRMGioiTinhRepository.GetByID(model.CategoryHRMGioiTinhID.Value);
                model.CategoryHRMGioiTinhName = CategoryHRMGioiTinh.Name;
            }
            else
            {
                if (!string.IsNullOrEmpty(model.CategoryHRMGioiTinhName))
                {
                    var CategoryHRMGioiTinh = _CategoryHRMGioiTinhRepository.GetByName(model.CategoryHRMGioiTinhName);
                    if (CategoryHRMGioiTinh.ID == 0)
                    {
                        CategoryHRMGioiTinh.Active = true;
                        CategoryHRMGioiTinh.Name = model.CategoryHRMGioiTinhName;
                        _CategoryHRMGioiTinhRepository.Add(CategoryHRMGioiTinh);
                    }
                    model.CategoryHRMGioiTinhID = CategoryHRMGioiTinh.ID;
                }
            }
            if (model.CategoryHRMHonNhanID > 0)
            {
                var CategoryHRMHonNhan = _CategoryHRMHonNhanRepository.GetByID(model.CategoryHRMHonNhanID.Value);
                model.CategoryHRMHonNhanName = CategoryHRMHonNhan.Name;
            }
            else
            {
                if (!string.IsNullOrEmpty(model.CategoryHRMHonNhanName))
                {
                    var CategoryHRMHonNhan = _CategoryHRMHonNhanRepository.GetByName(model.CategoryHRMHonNhanName);
                    if (CategoryHRMHonNhan.ID == 0)
                    {
                        CategoryHRMHonNhan.Active = true;
                        CategoryHRMHonNhan.Name = model.CategoryHRMHonNhanName;
                        _CategoryHRMHonNhanRepository.Add(CategoryHRMHonNhan);
                    }
                    model.CategoryHRMHonNhanID = CategoryHRMHonNhan.ID;
                }
            }
            if (model.CategoryHRMTrinhDoID > 0)
            {
                var CategoryHRMTrinhDo = _CategoryHRMTrinhDoRepository.GetByID(model.CategoryHRMTrinhDoID.Value);
                model.CategoryHRMTrinhDoName = CategoryHRMTrinhDo.Name;
            }
            else
            {
                if (!string.IsNullOrEmpty(model.CategoryHRMTrinhDoName))
                {
                    var CategoryHRMTrinhDo = _CategoryHRMTrinhDoRepository.GetByName(model.CategoryHRMTrinhDoName);
                    if (CategoryHRMTrinhDo.ID == 0)
                    {
                        CategoryHRMTrinhDo.Active = true;
                        CategoryHRMTrinhDo.Name = model.CategoryHRMTrinhDoName;
                        _CategoryHRMTrinhDoRepository.Add(CategoryHRMTrinhDo);
                    }
                    model.CategoryHRMTrinhDoID = CategoryHRMTrinhDo.ID;
                }
            }

            if (model.NguyenQuanID > 0)
            {
                var CategoryHRMTinhThanh = _CategoryHRMTinhThanhRepository.GetByID(model.NguyenQuanID.Value);
                model.NguyenQuanName = CategoryHRMTinhThanh.Name;
                model.NguyenQuanCode = CategoryHRMTinhThanh.Code;
            }
            else
            {
                if (!string.IsNullOrEmpty(model.NguyenQuanCode))
                {
                    var CategoryHRMTinhThanh = _CategoryHRMTinhThanhRepository.GetByCode(model.NguyenQuanCode);
                    if (CategoryHRMTinhThanh.ID == 0)
                    {
                        CategoryHRMTinhThanh.Active = true;
                        CategoryHRMTinhThanh.Name = model.NguyenQuanName;
                        CategoryHRMTinhThanh.Code = model.NguyenQuanCode;
                        _CategoryHRMTinhThanhRepository.Add(CategoryHRMTinhThanh);
                    }
                    model.NguyenQuanID = CategoryHRMTinhThanh.ID;
                }
            }
            if (model.CategoryHRMTinhThanhID > 0)
            {
                var CategoryHRMTinhThanh = _CategoryHRMTinhThanhRepository.GetByID(model.CategoryHRMTinhThanhID.Value);
                model.CategoryHRMTinhThanhName = CategoryHRMTinhThanh.Name;
            }
            else
            {
                if (!string.IsNullOrEmpty(model.CategoryHRMTinhThanhName))
                {
                    var CategoryHRMTinhThanh = _CategoryHRMTinhThanhRepository.GetByName(model.CategoryHRMTinhThanhName);
                    if (CategoryHRMTinhThanh.ID == 0)
                    {
                        CategoryHRMTinhThanh.Active = true;
                        CategoryHRMTinhThanh.Name = model.CategoryHRMTinhThanhName;
                        _CategoryHRMTinhThanhRepository.Add(CategoryHRMTinhThanh);
                    }
                    model.CategoryHRMTinhThanhID = CategoryHRMTinhThanh.ID;
                }
            }
            if (model.CategoryHRMQuanHuyenID > 0)
            {
                var CategoryHRMQuanHuyen = _CategoryHRMQuanHuyenRepository.GetByID(model.CategoryHRMQuanHuyenID.Value);
                model.CategoryHRMQuanHuyenName = CategoryHRMQuanHuyen.Name;
            }
            else
            {
                if (!string.IsNullOrEmpty(model.CategoryHRMQuanHuyenName))
                {
                    var CategoryHRMQuanHuyen = _CategoryHRMQuanHuyenRepository.GetByName(model.CategoryHRMQuanHuyenName);
                    if (CategoryHRMQuanHuyen.ID == 0)
                    {
                        CategoryHRMQuanHuyen.Active = true;
                        CategoryHRMQuanHuyen.Name = model.CategoryHRMQuanHuyenName;
                        _CategoryHRMQuanHuyenRepository.Add(CategoryHRMQuanHuyen);
                    }
                    model.CategoryHRMQuanHuyenID = CategoryHRMQuanHuyen.ID;
                }
            }
            if (model.CategoryHRMXaPhuongID > 0)
            {
                var CategoryHRMXaPhuong = _CategoryHRMXaPhuongRepository.GetByID(model.CategoryHRMXaPhuongID.Value);
                model.CategoryHRMXaPhuongName = CategoryHRMXaPhuong.Name;
            }
            else
            {
                if (!string.IsNullOrEmpty(model.CategoryHRMXaPhuongName))
                {
                    var CategoryHRMXaPhuong = _CategoryHRMXaPhuongRepository.GetByName(model.CategoryHRMXaPhuongName);
                    if (CategoryHRMXaPhuong.ID == 0)
                    {
                        CategoryHRMXaPhuong.Active = true;
                        CategoryHRMXaPhuong.Name = model.CategoryHRMXaPhuongName;
                        _CategoryHRMXaPhuongRepository.Add(CategoryHRMXaPhuong);
                    }
                    model.CategoryHRMXaPhuongID = CategoryHRMXaPhuong.ID;
                }
            }
            if (model.CategoryHRMChucDanhID > 0)
            {
                var CategoryHRMChucDanh = _CategoryHRMChucDanhRepository.GetByID(model.CategoryHRMChucDanhID.Value);
                model.CategoryHRMChucDanhName = CategoryHRMChucDanh.Name;
            }
            else
            {
                if (!string.IsNullOrEmpty(model.CategoryHRMChucDanhName))
                {
                    var CategoryHRMChucDanh = _CategoryHRMChucDanhRepository.GetByName(model.CategoryHRMChucDanhName);
                    if (CategoryHRMChucDanh.ID == 0)
                    {
                        CategoryHRMChucDanh.Active = true;
                        CategoryHRMChucDanh.Name = model.CategoryHRMChucDanhName;
                        _CategoryHRMChucDanhRepository.Add(CategoryHRMChucDanh);
                    }
                    model.CategoryHRMChucDanhID = CategoryHRMChucDanh.ID;
                }
            }
            if (model.CategoryHRMTinhTrangLamViecID > 0)
            {
                var CategoryHRMTinhTrangLamViec = _CategoryHRMTinhTrangLamViecRepository.GetByID(model.CategoryHRMTinhTrangLamViecID.Value);
                model.CategoryHRMTinhTrangLamViecName = CategoryHRMTinhTrangLamViec.Name;
            }
            else
            {
                if (!string.IsNullOrEmpty(model.CategoryHRMTinhTrangLamViecName))
                {
                    var CategoryHRMTinhTrangLamViec = _CategoryHRMTinhTrangLamViecRepository.GetByName(model.CategoryHRMTinhTrangLamViecName);
                    if (CategoryHRMTinhTrangLamViec.ID == 0)
                    {
                        CategoryHRMTinhTrangLamViec.Active = true;
                        CategoryHRMTinhTrangLamViec.Name = model.CategoryHRMTinhTrangLamViecName;
                        _CategoryHRMTinhTrangLamViecRepository.Add(CategoryHRMTinhTrangLamViec);
                    }
                    model.CategoryHRMTinhTrangLamViecID = CategoryHRMTinhTrangLamViec.ID;
                }
            }
            if (model.CategoryHRMChuyenNganhID > 0)
            {
                var CategoryHRMChuyenNganh = _CategoryHRMChuyenNganhRepository.GetByID(model.CategoryHRMChuyenNganhID.Value);
                model.CategoryHRMChuyenNganhName = CategoryHRMChuyenNganh.Name;
            }
            else
            {
                if (!string.IsNullOrEmpty(model.CategoryHRMChuyenNganhName))
                {
                    var CategoryHRMChuyenNganh = _CategoryHRMChuyenNganhRepository.GetByName(model.CategoryHRMChuyenNganhName);
                    if (CategoryHRMChuyenNganh.ID == 0)
                    {
                        CategoryHRMChuyenNganh.Active = true;
                        CategoryHRMChuyenNganh.Name = model.CategoryHRMChuyenNganhName;
                        _CategoryHRMChuyenNganhRepository.Add(CategoryHRMChuyenNganh);
                    }
                    model.CategoryHRMChuyenNganhID = CategoryHRMChuyenNganh.ID;
                }
            }
            if (model.CategoryHRMQuocGiaID > 0)
            {
                var CategoryHRMQuocGia = _CategoryHRMQuocGiaRepository.GetByID(model.CategoryHRMQuocGiaID.Value);
                model.CategoryHRMQuocGiaName = CategoryHRMQuocGia.Name;
            }
            else
            {
                if (!string.IsNullOrEmpty(model.CategoryHRMQuocGiaName))
                {
                    var CategoryHRMQuocGia = _CategoryHRMQuocGiaRepository.GetByName(model.CategoryHRMQuocGiaName);
                    if (CategoryHRMQuocGia.ID == 0)
                    {
                        CategoryHRMQuocGia.Active = true;
                        CategoryHRMQuocGia.Name = model.CategoryHRMQuocGiaName;
                        _CategoryHRMQuocGiaRepository.Add(CategoryHRMQuocGia);
                    }
                    model.CategoryHRMQuocGiaID = CategoryHRMQuocGia.ID;
                }
            }
            if (model.CategoryHRMPhongBanID > 0)
            {
                var categoryHRMPhongBan = _CategoryHRMPhongBanRepository.GetByID(model.CategoryHRMPhongBanID.Value);
                if (categoryHRMPhongBan != null && categoryHRMPhongBan.ID > 0)
                {
                    model.CategoryHRMPhongBanName = categoryHRMPhongBan.Name;
                }
            }
            else if (!string.IsNullOrWhiteSpace(model.CategoryHRMPhongBanName))
            {
                var categoryHRMPhongBan = _CategoryHRMPhongBanRepository.GetByName(model.CategoryHRMPhongBanName.Trim());
                if (categoryHRMPhongBan != null && categoryHRMPhongBan.ID > 0)
                {
                    model.CategoryHRMPhongBanID = categoryHRMPhongBan.ID;
                    model.CategoryHRMPhongBanName = categoryHRMPhongBan.Name;
                }
            }
            if (model.CategoryHRMDieuKienHopDongID > 0)
            {
                var contractCondition = _CategoryHRMDieuKienHopDongRepository.GetByID(model.CategoryHRMDieuKienHopDongID.Value);
                if (contractCondition != null && contractCondition.ID > 0)
                {
                    model.CategoryHRMDieuKienHopDongName = contractCondition.Name;
                }
                else
                {
                    model.CategoryHRMDieuKienHopDongID = null;
                }
            }
            else if (!string.IsNullOrWhiteSpace(model.ContractCondition))
            {
                var legacyContractCondition = _CategoryHRMDieuKienHopDongRepository.GetByName(model.ContractCondition.Trim());
                if (legacyContractCondition != null && legacyContractCondition.ID > 0)
                {
                    model.CategoryHRMDieuKienHopDongID = legacyContractCondition.ID;
                    model.CategoryHRMDieuKienHopDongName = legacyContractCondition.Name;
                }
                else
                {
                    model.CategoryHRMDieuKienHopDongID = null;
                    model.CategoryHRMDieuKienHopDongName = null;
                }
            }
            model.NganHang = model.NganHang ?? "MSB";
            model.CCCDNoiCap = model.CCCDNoiCap ?? "Cục Cảnh Sát Quản Lý Hành Chính Về Trật Tự Xã Hội";
            model.CCCDNgayCap = model.CCCDNgayCap ?? GlobalHelper.InitializationDateTime;
            model.NgaySinh = model.NgaySinh ?? GlobalHelper.InitializationDateTime;
            model.NgayVaoLam = model.NgayVaoLam ?? GlobalHelper.InitializationDateTime;
            model.Tuoi = GlobalHelper.InitializationDateTime.Year - model.NgaySinh.Value.Year;
            TimeSpan difference = GlobalHelper.InitializationDateTime - model.NgayVaoLam.Value;
            model.Year = (int)(difference.TotalDays / 365);
            model.Month = (int)(difference.TotalDays % 365 / 30);
            model.Day = (int)(difference.TotalDays % 365 % 30);

            if (model.Active == true)
            {
                model.CategoryHRMTinhTrangLamViecID = 13;
                var CategoryHRMTinhTrangLamViec = _CategoryHRMTinhTrangLamViecRepository.GetByID(model.CategoryHRMTinhTrangLamViecID.Value);
                model.CategoryHRMTinhTrangLamViecName = CategoryHRMTinhTrangLamViec.Name;
            }

            if (model.CategoryHRMTinhTrangLamViecID == 15)
            {
                model.Active = false;
            }
            if (model.NgayNghiViec != null)
            {
                model.Active = false;
            }
            model.Name = model.Name ?? GlobalHelper.InitializationString;
            if (!string.IsNullOrEmpty(model.Name))
            {
                model.Search = model.Name.Trim();
                model.Search = model.Search.Replace(" ", "");
                model.Search = model.Search.Replace(" ", "");
                model.Search = model.Search.Replace(" ", "");
                model.Search = GlobalHelper.SetName(model.Search);
            }
            //model.Display = model.Display ?? model.Name.ToUpper();
        }



        public override Membership SetModelByModelCheck(Membership Model, Membership ModelCheck)
        {
            if (ModelCheck != null)
            {
                if (ModelCheck.ID > 0)
                {
                    Model.ID = ModelCheck.ID;
                    Model.CreateUserID = ModelCheck.CreateUserID;
                    Model.CreateUserName = ModelCheck.CreateUserName;
                    Model.CreateUserCode = ModelCheck.CreateUserCode;
                    Model.CreateDate = ModelCheck.CreateDate;
                    Model.Active = Model.Active ?? ModelCheck.Active;
                    Model.SortOrder = Model.SortOrder ?? ModelCheck.SortOrder;
                    Model.CompanyID = Model.CompanyID ?? ModelCheck.CompanyID;
                    Model.CategoryDepartmentID = Model.CategoryDepartmentID ?? ModelCheck.CategoryDepartmentID;
                    Model.CategoryPositionID = Model.CategoryPositionID ?? ModelCheck.CategoryPositionID;
                    Model.GUID = Model.GUID ?? ModelCheck.GUID;
                    Model.Password = Model.Password ?? ModelCheck.Password;
                    Model.USER_IDX = Model.USER_IDX ?? ModelCheck.USER_IDX;
                    Model.FileName = Model.FileName ?? ModelCheck.FileName;
                    Model.Code = Model.Code ?? ModelCheck.Code;
                }
            }
            return Model;
        }
        public virtual async Task<BaseResult<Membership>> Save2026Async(BaseParameter<Membership> BaseParameter)
        {
            var result = new BaseResult<Membership>();
            if (BaseParameter != null && BaseParameter.BaseModel != null)
            {
                bool IsCheck = true;

                if (!string.IsNullOrWhiteSpace(BaseParameter.BaseModel.CategoryHRMPhongBanName))
                {
                    var departmentName = BaseParameter.BaseModel.CategoryHRMPhongBanName.Trim();
                    var department = _CategoryHRMPhongBanRepository.GetByName(departmentName);
                    if (department == null || department.ID <= 0)
                    {
                        result.StatusCode = 400;
                        result.Message = $"Không thể lưu nhân viên '{BaseParameter.BaseModel.UserName}': phòng ban '{departmentName}' không tồn tại.";
                        return result;
                    }
                    BaseParameter.BaseModel.CategoryHRMPhongBanID = department.ID;
                    BaseParameter.BaseModel.CategoryHRMPhongBanName = department.Name;
                }

                InitializationSave2026(BaseParameter.BaseModel);
                if (string.IsNullOrEmpty(BaseParameter.BaseModel.UserName))
                {
                    IsCheck = false;
                }
                if (IsCheck == true)
                {
                    var ModelCheck = await GetByCondition(o => o.UserName == BaseParameter.BaseModel.UserName).FirstOrDefaultAsync();
                    SetModelByModelCheck(BaseParameter.BaseModel, ModelCheck);
                    if (BaseParameter.BaseModel.ID > 0)
                    {
                        result = await UpdateAsync(BaseParameter);
                    }
                    else
                    {
                        result = await AddAsync(BaseParameter);
                    }

                }
            }
            return result;
        }

        public virtual async Task<BaseResult<Membership>> Save20260928Async(BaseParameter<Membership> BaseParameter)
        {
            var result = new BaseResult<Membership>();
            if (BaseParameter != null && BaseParameter.BaseModel != null)
            {
                bool IsCheck = true;

                InitializationSave20260929(BaseParameter.BaseModel);
                if (string.IsNullOrEmpty(BaseParameter.BaseModel.UserName))
                {
                    IsCheck = false;
                }
                if (IsCheck == true)
                {
                    var ModelCheck = await GetByCondition(o => o.UserName == BaseParameter.BaseModel.UserName).FirstOrDefaultAsync();
                    SetModelByModelCheck(BaseParameter.BaseModel, ModelCheck);
                    if (BaseParameter.BaseModel.ID > 0)
                    {
                        result = await UpdateAsync(BaseParameter);
                    }
                    else
                    {
                        result = await AddAsync(BaseParameter);
                    }

                }
            }
            return result;
        }

        public virtual async Task<BaseResult<Membership>> Save20260811Async(BaseParameter<Membership> BaseParameter)
        {
            var result = new BaseResult<Membership>();
            if (BaseParameter != null && !string.IsNullOrEmpty(BaseParameter.SearchString) && !string.IsNullOrEmpty(BaseParameter.UserName) && BaseParameter.CategoryDepartmentID > 0)
            {
                BaseParameter.UserName = BaseParameter.UserName.Trim();
                BaseParameter.SearchString = BaseParameter.SearchString.Trim();
                var Membership = await GetByCondition(o => o.UserName == BaseParameter.UserName).FirstOrDefaultAsync();
                if (Membership == null)
                {
                    Membership = new Membership();
                }
                Membership.UserName = BaseParameter.UserName;
                Membership.FileName = BaseParameter.SearchString;
                Membership.CategoryDepartmentID = BaseParameter.CategoryDepartmentID;
                var CategoryDepartment = await _CategoryDepartmentRepository.GetByIDAsync(BaseParameter.CategoryDepartmentID.Value);
                if (CategoryDepartment.ID > 0)
                {
                    Membership.CategoryDepartmentName = CategoryDepartment.Name;
                }
                if (Membership.ID > 0)
                {
                    await _MembershipRepository.UpdateAsync(Membership);
                }
                else
                {
                    await _MembershipRepository.AddAsync(Membership);
                }
                result.BaseModel = Membership;
            }
            return result;
        }
        public virtual async Task<BaseResult<Membership>> Save20260818Async(BaseParameter<Membership> BaseParameter)
        {
            var result = new BaseResult<Membership>();
            if (BaseParameter != null && !string.IsNullOrEmpty(BaseParameter.SearchString) && !string.IsNullOrEmpty(BaseParameter.UserName))
            {
                BaseParameter.UserName = BaseParameter.UserName.Trim();
                BaseParameter.SearchString = BaseParameter.SearchString.Trim();
                var Membership = await GetByCondition(o => o.UserName == BaseParameter.UserName).FirstOrDefaultAsync();
                if (Membership == null)
                {
                    Membership = new Membership();
                }
                Membership.UserName = BaseParameter.UserName;
                Membership.FileName = BaseParameter.SearchString;
                if (Membership.ID > 0)
                {
                    await _MembershipRepository.UpdateAsync(Membership);
                }
                else
                {
                    await _MembershipRepository.AddAsync(Membership);
                }
                result.BaseModel = Membership;
            }
            return result;
        }
        public override async Task<BaseResult<Membership>> SaveAsync(BaseParameter<Membership> BaseParameter)
        {
            var result = new BaseResult<Membership>();
            if (BaseParameter != null && BaseParameter.BaseModel != null)
            {
                var requestedPassword = BaseParameter.BaseModel.Password;
                var hasRequestedPassword = !string.IsNullOrWhiteSpace(requestedPassword);
                bool IsCheck = true;
                InitializationSave(BaseParameter.BaseModel);
                BaseParameter.BaseModel.UserName = BaseParameter.BaseModel.UserName?.Trim();
                if (string.IsNullOrWhiteSpace(BaseParameter.BaseModel.UserName))
                {
                    result.StatusCode = 400;
                    result.Message = "Mã nhân viên (UserName) không được để trống.";
                    return result;
                }
                Membership modelExist = await GetByCondition(item => item.UserName == BaseParameter.BaseModel.UserName).FirstOrDefaultAsync();
                if (modelExist != null)
                {
                    if (modelExist.ID != BaseParameter.BaseModel.ID)
                    {
                        result.StatusCode = 409;
                        result.Message = "Mã nhân viên (UserName) đã tồn tại.";
                        return result;
                    }
                }
                if (IsCheck == true)
                {
                    var isNewMembership = BaseParameter.BaseModel.ID <= 0 && modelExist == null;
                    var isExistingMembership = BaseParameter.BaseModel.ID > 0 && modelExist != null;
                    if (isExistingMembership && modelExist.ID == BaseParameter.BaseModel.ID)
                    {
                        if (BaseParameter.IsComplete == true)
                        {
                            BaseParameter.BaseModel.Password = GlobalHelper.Password;
                        }
                        else if (hasRequestedPassword)
                        {
                            BaseParameter.BaseModel.Password = requestedPassword;
                        }
                        else
                        {
                            BaseParameter.BaseModel.Password = modelExist.Password;
                        }
                    }

                    var shouldSyncTemporaryPassword = isNewMembership
                        || (isExistingMembership
                            && (BaseParameter.IsComplete == true
                                || (hasRequestedPassword && requestedPassword != modelExist.Password)));
                    var temporaryPassword = hasRequestedPassword
                        ? requestedPassword ?? string.Empty
                        : GlobalHelper.Password;
                    if (isExistingMembership && BaseParameter.IsComplete == true)
                    {
                        temporaryPassword = GlobalHelper.Password;
                    }

                    long? oldMembershipMenuGroupID = null;
                    if (BaseParameter.BaseModel.ID > 0)
                    {
                        var currentMemberInDb = (modelExist != null && modelExist.ID == BaseParameter.BaseModel.ID)
                            ? modelExist
                            : await GetByCondition(item => item.ID == BaseParameter.BaseModel.ID).AsNoTracking().FirstOrDefaultAsync();
                        oldMembershipMenuGroupID = currentMemberInDb?.MembershipMenuGroupID;
                    }

                    bool hasGroupChanged = (BaseParameter.BaseModel.ID <= 0)
                        ? (BaseParameter.BaseModel.MembershipMenuGroupID.HasValue && BaseParameter.BaseModel.MembershipMenuGroupID.Value > 0)
                        : (oldMembershipMenuGroupID != BaseParameter.BaseModel.MembershipMenuGroupID);

                    if (hasGroupChanged)
                    {
                        result = await _MembershipRepository
                            .CreateExecutionStrategy()
                            .ExecuteAsync(() => SaveMembershipWithGroupInTransactionAsync(BaseParameter, modelExist, IsCheck, hasGroupChanged));
                    }
                    else
                    {
                        result = await SaveMembershipCoreAsync(BaseParameter, modelExist, IsCheck);
                    }

                    if (shouldSyncTemporaryPassword
                        && result.StatusCode == 200
                        && result.Count > 0
                        && !string.IsNullOrWhiteSpace(temporaryPassword))
                    {
                        Console.WriteLine("[PasswordFlow] Admin set password. UserName=" + BaseParameter.BaseModel.UserName
                            + ", IsReset=" + (BaseParameter.IsComplete == true)
                            + ", IsNewUser=" + isNewMembership);

                        await SyncPasswordToLegacySystemsAsync(
                            BaseParameter.BaseModel.UserName,
                            temporaryPassword,
                            true,
                            "Unknown");
                    }
                }
            }
            return result;
        }

        private async Task<BaseResult<Membership>> SaveMembershipCoreAsync(
            BaseParameter<Membership> BaseParameter,
            Membership? modelExist,
            bool IsCheck)
        {
            var result = new BaseResult<Membership>();
            if (BaseParameter.BaseModel.ID > 0)
            {
                //BaseParameter.BaseModel.Password = SecurityHelper.Encrypt(BaseParameter.BaseModel.GUID, BaseParameter.BaseModel.Password);
                if (BaseParameter.IsComplete == true)
                {
                    BaseParameter.BaseModel.Password = GlobalHelper.Password;
                }
                if (modelExist != null && BaseParameter.BaseModel.Password != modelExist.Password)
                {
                    BaseParameter.BaseModel.Password = SecurityHelper.Encrypt(BaseParameter.BaseModel.GUID, BaseParameter.BaseModel.Password);
                }
                if (BaseParameter.BaseModel.Active == null && modelExist != null)
                {
                    BaseParameter.BaseModel.Active = modelExist.Active;
                }
                if (IsCheck == true)
                {
                    result = await UpdateAsync(BaseParameter);
                }
            }
            else
            {
                if (IsCheck == true)
                {
                    BaseParameter.BaseModel.Password = SecurityHelper.Encrypt(BaseParameter.BaseModel.GUID, BaseParameter.BaseModel.Password);
                    result = await AddAsync(BaseParameter);
                }
            }
            if (BaseParameter.BaseModel.ID > 0)
            {
                await SyncAsync(BaseParameter);
            }
            return result;
        }

        private async Task<BaseResult<Membership>> SaveMembershipWithGroupInTransactionAsync(
            BaseParameter<Membership> BaseParameter,
            Membership? modelExist,
            bool IsCheck,
            bool hasGroupChanged)
        {
            var result = new BaseResult<Membership>();
            await using var transaction = await _MembershipRepository.BeginTransactionAsync();
            try
            {
                result = await SaveMembershipCoreAsync(BaseParameter, modelExist, IsCheck);

                // Chỉ áp dụng quyền khi user được gán một Group hợp lệ; bỏ Group thì giữ nguyên quyền hiện có.
                if (result.BaseModel != null
                    && result.BaseModel.ID > 0
                    && hasGroupChanged
                    && result.BaseModel.MembershipMenuGroupID.HasValue
                    && result.BaseModel.MembershipMenuGroupID.Value > 0)
                {
                    var syncPermissionResult = await _MembershipMenuGroupService.SyncPermissionsToMembershipAsync(
                        result.BaseModel.ID,
                        result.BaseModel.MembershipMenuGroupID,
                        BaseParameter.UpdateUserID ?? BaseParameter.CreateUserID,
                        BaseParameter.UpdateUserCode ?? BaseParameter.CreateUserCode,
                        BaseParameter.UpdateUserName ?? BaseParameter.CreateUserName,
                        result.BaseModel);

                    if (syncPermissionResult.StatusCode != 200)
                    {
                        await transaction.RollbackAsync();
                        result.StatusCode = syncPermissionResult.StatusCode;
                        result.Message = syncPermissionResult.Message;
                        return result;
                    }
                }

                await transaction.CommitAsync();
                if (hasGroupChanged && result.BaseModel != null)
                {
                    await _MembershipMenuGroupService.SyncExternalRolePermissionsToMembershipAsync(
                        result.BaseModel.ID,
                        result.BaseModel.MembershipMenuGroupID,
                        BaseParameter.UpdateUserCode ?? BaseParameter.CreateUserCode,
                        result.BaseModel);
                }

                return result;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                result.StatusCode = 500;
                result.Message = ex.Message;
                return result;
            }
        }
        public virtual async Task<BaseResult<Membership>> SyncAsync(BaseParameter<Membership> BaseParameter)
        {
            var result = new BaseResult<Membership>();
            await SyncHRMChamCongNhatKyAsync(BaseParameter);
            return result;
        }
        public virtual async Task<BaseResult<Membership>> SyncHRMChamCongNhatKyAsync(BaseParameter<Membership> BaseParameter)
        {
            var result = new BaseResult<Membership>();
            if (BaseParameter.BaseModel != null)
            {
                if (BaseParameter.BaseModel.ID > 0)
                {
                    string sql = "UPDATE HRMChamCongNhatKy SET MembershipCode=" + BaseParameter.BaseModel.UserName + ", MembershipName=" + BaseParameter.BaseModel.Name + ", MembershipFileName=" + BaseParameter.BaseModel.FileName + " WHERE MembershipID=" + BaseParameter.BaseModel.ID;
                    await MySQLHelper.ExecuteNonQueryAsync(GlobalHelper.ERP_MariaDBConectionString, sql);
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<Membership>> AuthenticationAsync(BaseParameter<Membership> BaseParameter)
        {
            var result = new BaseResult<Membership>();
            if (!string.IsNullOrEmpty(BaseParameter.UserName) && !string.IsNullOrEmpty(BaseParameter.Password))
            {
                BaseParameter.UserName = BaseParameter.UserName.Trim();
                BaseParameter.Password = BaseParameter.Password.Trim();
                result.BaseModel = await GetByCondition(o => o.Active == true && o.UserName == BaseParameter.UserName).FirstOrDefaultAsync();
                bool IsCheck = false;
                if (result.BaseModel != null)
                {
                    try
                    {
                        if (IsCheck == false)
                        {
                            string passwordDecrypt = SecurityHelper.Decrypt(result.BaseModel.GUID, result.BaseModel.Password);
                            IsCheck = passwordDecrypt.Equals(BaseParameter.Password);
                        }
                    }
                    catch (Exception ex)
                    {
                        string Message = ex.Message;
                    }

                    /* --- Thien: Tạm đóng fallback mật khẩu RAD và MES, chỉ dùng duy nhất ERP.Membership
                    try
                    {
                        if (IsCheck == false)
                        {
                            var ListContactPerson = new List<RADData.ContactPerson>();
                            string sql = @"select * from ContactPerson WHERE EmployeeCode='" + BaseParameter.UserName + "';";
                            DataSet ds = await MySQLHelper.FillDataSetBySQLAsync(GlobalHelper.RD_MariaDBConectionString, sql);
                            for (int i = 0; i < ds.Tables.Count; i++)
                            {
                                DataTable dt = ds.Tables[i];
                                ListContactPerson.AddRange(SQLHelper.ToList<RADData.ContactPerson>(dt));
                            }
                            if (ListContactPerson.Count > 0)
                            {
                                var ContactPerson = ListContactPerson[0];
                                if (ContactPerson != null && ContactPerson.Id > 0)
                                {
                                    IsCheck = SecurityHelper.VerifyPassword(BaseParameter.Password, ContactPerson.Password);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        string Message = ex.Message;
                    }

                    try
                    {
                        if (IsCheck == false)
                        {
                            var Listtsuser = new List<tsuser>();
                            string sql = @"select * from tsuser WHERE USER_ID='" + BaseParameter.UserName + "';";
                            DataSet ds = await MySQLHelper.FillDataSetBySQLAsync(GlobalHelper.MariaDBConectionString, sql);
                            for (int i = 0; i < ds.Tables.Count; i++)
                            {
                                DataTable dt = ds.Tables[i];
                                Listtsuser.AddRange(SQLHelper.ToList<tsuser>(dt));
                            }
                            if (Listtsuser.Count > 0)
                            {
                                var tsuser = Listtsuser[0];
                                if (tsuser != null && tsuser.USER_IDX > 0)
                                {
                                    if (!string.IsNullOrEmpty(tsuser.PW))
                                    {                                        
                                        tsuser.PW = tsuser.PW.Trim();
                                        IsCheck = SecurityHelper.VerifyPassword(BaseParameter.Password, tsuser.PW);
                                        if (IsCheck == false)
                                        {
                                            if (BaseParameter.Password == tsuser.PW)
                                            {
                                                IsCheck = true;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        string Message = ex.Message;
                    }

                    try
                    {
                        if (IsCheck == false)
                        {
                            var Listtsuser = new List<tsuser>();
                            string sql = @"select * from tsuser WHERE USER_ID='" + BaseParameter.UserName + "';";
                            DataSet ds = await MySQLHelper.FillDataSetBySQLAsync(GlobalHelper.MariaDBConectionStringDJM, sql);
                            for (int i = 0; i < ds.Tables.Count; i++)
                            {
                                DataTable dt = ds.Tables[i];
                                Listtsuser.AddRange(SQLHelper.ToList<tsuser>(dt));
                            }
                            if (Listtsuser.Count > 0)
                            {
                                var tsuser = Listtsuser[0];
                                if (tsuser != null && tsuser.USER_IDX > 0)
                                {
                                    if (!string.IsNullOrEmpty(tsuser.PW))
                                    {                                        
                                        tsuser.PW = tsuser.PW.Trim();
                                        IsCheck = SecurityHelper.VerifyPassword(BaseParameter.Password, tsuser.PW);
                                        if (IsCheck == false)
                                        {
                                            if (BaseParameter.Password == tsuser.PW)
                                            {
                                                IsCheck = true;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        string Message = ex.Message;
                    }
                    */

                    if (IsCheck == true)
                    {
                        var claims = new[] {
                            new Claim(JwtRegisteredClaimNames.Sub, GlobalHelper.Subject),
                            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                            new Claim(
                                JwtRegisteredClaimNames.Iat,
                                DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(),
                                ClaimValueTypes.Integer64),
                            new Claim("ID", result.BaseModel.ID.ToString())
                        };

                        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(GlobalHelper.Key));
                        var signIn = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
                        var token = new JwtSecurityToken(
                            GlobalHelper.Issuer,
                            GlobalHelper.Audience,
                            claims,
                            expires: DateTime.UtcNow.AddDays(GlobalHelper.TokenExpired.Value),
                            signingCredentials: signIn
                        );

                        var MembershipToken = new MembershipToken();
                        MembershipToken.Token = new JwtSecurityTokenHandler().WriteToken(token);
                        MembershipToken.Active = true;
                        MembershipToken.ParentID = result.BaseModel.ID;
                        MembershipToken.DateBegin = GlobalHelper.InitializationDateTime;
                        MembershipToken.DateEnd = MembershipToken.DateBegin.Value.AddDays(GlobalHelper.TokenExpired.Value);
                        await _MembershipTokenRepository.AddAsync(MembershipToken);
                        result.BaseModel.Code = MembershipToken.Token;

                    }
                }
                if (result.BaseModel == null)
                {
                    result.BaseModel = new Membership();
                }
                if (string.IsNullOrEmpty(result.BaseModel.Code))
                {
                    result.BaseModel = new Membership();
                }
                result.BaseModel.Active = IsCheck;
                result.BaseModel.GUID = string.Empty;
                result.BaseModel.Password = string.Empty;
                result.BaseModel.Note = GlobalHelper.ERPSite;
            }
            return result;
        }
        public virtual async Task<BaseResult<Membership>> CreateAutoAsync(BaseParameter<Membership> BaseParameter)
        {
            var result = new BaseResult<Membership>();

            //result.List = await _MembershipRepository.GetAllToListAsync();
            //for (int i = 0; i < result.List.Count; i++)
            //{
            //    if (!string.IsNullOrEmpty(result.List[i].Name))
            //    {
            //        result.List[i].Code = result.List[i].Name.Trim();
            //        result.List[i].Code = result.List[i].Code.Replace(" ", "");
            //        result.List[i].Code = result.List[i].Code.Replace(" ", "");
            //        result.List[i].Code = result.List[i].Code.Replace(" ", "");
            //        result.List[i].Code = GlobalHelper.SetName(result.List[i].Code);
            //    }
            //}
            //await _MembershipRepository.UpdateRangeAsync(result.List);

            //string sqlUpdate = @"update Membership set CompanyID=16 where CompanyID is null";
            //await MySQLHelper.ExecuteNonQueryAsync(GlobalHelper.ERP_MariaDBConectionString, sqlUpdate);

            //var ListMembership = await _MembershipRepository.GetAllToListAsync();
            //var ListMembershipAdd = new List<Membership>();
            //var ListMembershipUpdate = new List<Membership>();

            //var Listtsuser = new List<tsuser>();
            //string sql = @"select * from tsuser order by USER_ID asc";
            //DataSet ds = await MySQLHelper.FillDataSetBySQLAsync(GlobalHelper.MariaDBConectionString, sql);
            //for (int i = 0; i < ds.Tables.Count; i++)
            //{
            //    DataTable dt = ds.Tables[i];
            //    Listtsuser.AddRange(SQLHelper.ToList<tsuser>(dt));
            //}
            //ds = await MySQLHelper.FillDataSetBySQLAsync(GlobalHelper.MariaDBConectionStringDJM, sql);
            //for (int i = 0; i < ds.Tables.Count; i++)
            //{
            //    DataTable dt = ds.Tables[i];
            //    Listtsuser.AddRange(SQLHelper.ToList<tsuser>(dt));
            //}
            //if (Listtsuser.Count > 0)
            //{
            //    foreach (var tsuser in Listtsuser)
            //    {
            //        var Membership = ListMembership.Where(o => o.UserName == tsuser.USER_ID).FirstOrDefault();
            //        if (Membership == null)
            //        {
            //            Membership = new Membership();
            //        }
            //        Membership.Name = tsuser.USER_ID;
            //        Membership.CompanyID = Membership.CompanyID ?? GlobalHelper.CompanyID;
            //        Membership.UserName = tsuser.USER_ID;
            //        Membership.Name = tsuser.USER_NM;
            //        Membership.GUID = Membership.GUID ?? GlobalHelper.InitializationGUICode;
            //        tsuser.PW = tsuser.PW ?? GlobalHelper.Password;
            //        Membership.Password = SecurityHelper.Encrypt(Membership.GUID, tsuser.PW);
            //        try
            //        {
            //            int Code = int.Parse(tsuser.USER_ID);
            //            Membership.CompanyID = 16;
            //            Membership.CompanyName = "DJG";
            //            Membership.CategoryDepartmentID = 23;
            //        }
            //        catch
            //        {
            //            Membership.CompanyID = 17;
            //            Membership.CompanyName = "DJM";
            //            Membership.CategoryDepartmentID = 188;
            //        }
            //        Membership.Active = false;
            //        if (tsuser.DESC_YN == "Y")
            //        {
            //            Membership.Active = true;
            //        }
            //        if (Membership.ID > 0)
            //        {
            //            ListMembershipUpdate.Add(Membership);
            //        }
            //        else
            //        {
            //            ListMembershipAdd.Add(Membership);
            //        }
            //    }
            //}

            //var ListContactPerson = new List<ContactPerson>();
            //sql = @"select * from ContactPerson order by EmployeeCode asc";
            //ds = await MySQLHelper.FillDataSetBySQLAsync(GlobalHelper.RD_MariaDBConectionString, sql);
            //for (int i = 0; i < ds.Tables.Count; i++)
            //{
            //    DataTable dt = ds.Tables[i];
            //    ListContactPerson.AddRange(SQLHelper.ToList<ContactPerson>(dt));
            //}
            //if (ListContactPerson.Count > 0)
            //{
            //    foreach (var ContactPerson in ListContactPerson)
            //    {
            //        var Membership = ListMembership.Where(o => o.UserName == ContactPerson.EmployeeCode).FirstOrDefault();
            //        if (Membership == null)
            //        {
            //            Membership = new Membership();
            //        }
            //        Membership.Active = true;
            //        Membership.CompanyID = Membership.CompanyID ?? GlobalHelper.CompanyID;
            //        switch (Membership.CompanyID)
            //        {
            //            case 16:
            //                Membership.CategoryDepartmentID = 14;
            //                break;
            //            case 17:
            //                Membership.CategoryDepartmentID = 194;
            //                break;
            //        }
            //        Membership.CompanyName = "DJG";
            //        Membership.UserName = ContactPerson.EmployeeCode;
            //        Membership.Name = ContactPerson.FullName;
            //        Membership.Email = ContactPerson.Email;
            //        Membership.Phone = ContactPerson.Phone;
            //        Membership.FileName = "http://rad.dongjin-global.com:83" + ContactPerson.Picture;
            //        Membership.GUID = Membership.GUID ?? GlobalHelper.InitializationGUICode;
            //        Membership.Password = Membership.Password ?? SecurityHelper.Encrypt(Membership.GUID, GlobalHelper.Password);
            //        if (Membership.ID > 0)
            //        {
            //            ListMembershipUpdate.Add(Membership);
            //        }
            //        else
            //        {
            //            ListMembershipAdd.Add(Membership);
            //        }
            //    }
            //}

            //await _MembershipRepository.AddRangeAsync(ListMembershipAdd);
            //await _MembershipRepository.UpdateRangeAsync(ListMembershipUpdate);

            //var ListApplication = await _ApplicationRepository.GetAllToListAsync();
            //var ListMembershipApplicationAll = await _MembershipApplicationRepository.GetAllToListAsync();
            //var ListMembershipApplicationAdd = new List<MembershipApplication>();
            //var ListMembershipApplicationUpdate = new List<MembershipApplication>();
            //foreach (var Membership in ListMembership)
            //{
            //    foreach (var Application in ListApplication)
            //    {
            //        var MembershipApplication = ListMembershipApplicationAll.Where(o => o.ParentID == Membership.ID && o.ApplicationID == Application.ID).FirstOrDefault();
            //        if (MembershipApplication == null)
            //        {
            //            MembershipApplication = new MembershipApplication();
            //        }
            //        MembershipApplication.ParentID = Membership.ID;
            //        MembershipApplication.ApplicationID = Application.ID;
            //        MembershipApplication.ApplicationName = Application.Name;
            //        MembershipApplication.Name = Application.Name;
            //        MembershipApplication.Code = Application.Code;
            //        MembershipApplication.Description = Application.Description;
            //        MembershipApplication.FileName = Application.FileName;
            //        MembershipApplication.SortOrder = Application.SortOrder;
            //        MembershipApplication.Active = false;
            //        switch (MembershipApplication.ApplicationID)
            //        {
            //            case 14:
            //                if (Membership.CompanyID == 16)
            //                {
            //                    MembershipApplication.Active = true;
            //                }
            //                break;
            //            case 18:
            //                if (Membership.CompanyID == 17)
            //                {
            //                    MembershipApplication.Active = true;
            //                }
            //                break;
            //            case 21:
            //            case 22:
            //                MembershipApplication.Active = true;
            //                break;
            //        }
            //        if (MembershipApplication.ID > 0)
            //        {
            //            ListMembershipApplicationUpdate.Add(MembershipApplication);
            //        }
            //        else
            //        {
            //            ListMembershipApplicationAdd.Add(MembershipApplication);
            //        }
            //    }
            //}
            //await _MembershipApplicationRepository.AddRangeAsync(ListMembershipApplicationAdd);
            //await _MembershipApplicationRepository.UpdateRangeAsync(ListMembershipApplicationUpdate);

            return result;
        }
        public virtual async Task<BaseResult<Membership>> CreateAuto2026Async(BaseParameter<Membership> BaseParameter)
        {
            var result = new BaseResult<Membership>();
            result.List = BaseParameter.List;
            if (result.List != null && result.List.Count > 0)
            {
                var ListMembershipApplicationAll = await _MembershipApplicationRepository.GetAllToListAsync();
                var ListMembershipApplicationUpdate = new List<MembershipApplication>();
                for (int j = 0; j < result.List.Count; j++)
                {
                    result.List[j].Active = true;
                    var ListMembershipApplicationSub = ListMembershipApplicationAll.Where(o => o.ParentID == result.List[j].ID).ToList();
                    for (int i = 0; i < ListMembershipApplicationSub.Count; i++)
                    {
                        switch (ListMembershipApplicationSub[i].ApplicationID)
                        {
                            case 15:
                            case 16:
                                ListMembershipApplicationSub[i].Active = true;
                                break;
                        }
                    }
                    ListMembershipApplicationUpdate.AddRange(ListMembershipApplicationSub);
                }
                await _MembershipApplicationRepository.UpdateRangeAsync(ListMembershipApplicationUpdate);
                await _MembershipRepository.UpdateRangeAsync(result.List);
            }
            return result;
        }
        public virtual async Task<BaseResult<Membership>> GetByCategoryDepartmentID_ActiveToListAsync(BaseParameter<Membership> BaseParameter)
        {
            var result = new BaseResult<Membership>();
            result.List = await GetByCondition(o => o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID && o.Active == BaseParameter.Active).ToListAsync();
            return result;
        }
        public virtual async Task<BaseResult<Membership>> GetByCategoryDepartmentID_CategoryPositionID_ActiveToListAsync(BaseParameter<Membership> BaseParameter)
        {
            var result = new BaseResult<Membership>();
            result.List = await GetByCondition(o => o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID && o.CategoryPositionID == BaseParameter.CategoryPositionID && o.Active == BaseParameter.Active).ToListAsync();
            return result;
        }
        public virtual async Task<BaseResult<Membership>> GetByMembershipID_CategoryPositionID_ActiveToListAsync(BaseParameter<Membership> BaseParameter)
        {
            var result = new BaseResult<Membership>();
            if (BaseParameter.MembershipID > 0)
            {
                var ListMembershipDepartment = await _MembershipDepartmentRepository.GetByParentIDAndActiveToListAsync(BaseParameter.MembershipID.Value, true);
                if (ListMembershipDepartment.Count > 0)
                {
                    var ListMembershipDepartmentID = ListMembershipDepartment.Select(o => o.CategoryDepartmentID).ToList();
                    var ListDepartment = await _CategoryDepartmentRepository.GetByCondition(o => ListMembershipDepartmentID.Contains(o.ID) && o.Active == true && o.IsSync == true).ToListAsync();
                    var ListDepartmentID = ListDepartment.Select(o => o.ID).ToList();
                    result.List = await GetByCondition(o => ListDepartmentID.Contains(o.CategoryDepartmentID ?? 0) && o.CategoryPositionID == BaseParameter.CategoryPositionID && o.Active == BaseParameter.Active).ToListAsync();
                }
            }

            return result;
        }
        public virtual async Task<BaseResult<Membership>> IsPasswordValidWithRegex(BaseParameter<Membership> BaseParameter)
        {
            var result = new BaseResult<Membership>();
            result.Count = 0;
            var IsCheck = false;
            Membership modelExist = await GetByCondition(item => item.UserName == BaseParameter.BaseModel.UserName).FirstOrDefaultAsync();
            if (modelExist != null)
            {
                if (BaseParameter.BaseModel.Password == modelExist.Password)
                {
                    IsCheck = true;
                }
                else
                {
                    IsCheck = GlobalHelper.IsPasswordValidWithRegex(BaseParameter.BaseModel.Password);
                }
            }
            else
            {
                IsCheck = true;
            }
            if (IsCheck == true)
            {
                result.Count = 1;
            }
            return result;
        }
        public virtual async Task<BaseResult<Membership>> ReadNghiViecExcelToListAsync(BaseParameter<Membership> BaseParameter)
        {
            var result = new BaseResult<Membership>();
            result.List = new List<Membership>();
            var seenUserNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (BaseParameter?.List == null)
            {
                return result;
            }

            foreach (var importRow in BaseParameter.List)
            {
                var userName = importRow.UserName?.Trim();
                if (string.IsNullOrWhiteSpace(userName) || !seenUserNames.Add(userName))
                {
                    continue;
                }

                importRow.UserName = userName;
                importRow.Name = importRow.Name?.Trim();
                importRow.LyDoNghiViec = importRow.LyDoNghiViec?.Trim();
                var membership = await GetByCondition(o => o.UserName == userName).FirstOrDefaultAsync();
                if (membership == null)
                {
                    membership = new Membership
                    {
                        ID = 0,
                        UserName = userName,
                        Name = importRow.Name,
                        CompanyID = BaseParameter.CompanyID,
                    };
                }
                membership.UserName = userName;
                membership.Name = string.IsNullOrWhiteSpace(membership.Name) ? importRow.Name : membership.Name.Trim();
                membership.NgayNghiViec = importRow.NgayNghiViec;
                membership.LyDoNghiViec = importRow.LyDoNghiViec;
                membership.Active = false;
                result.List.Add(membership);
            }
            return result;
        }
        public virtual async Task<BaseResult<Membership>> SaveNghiViecListAsync(BaseParameter<Membership> BaseParameter)
        {
            var result = new BaseResult<Membership>();
            if (BaseParameter?.List == null || BaseParameter.List.Count == 0 || BaseParameter.CompanyID.GetValueOrDefault() <= 0)
            {
                return result;
            }

            var seenUserNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var importRow in BaseParameter.List)
            {
                var userName = importRow.UserName?.Trim();
                var name = importRow.Name?.Trim();
                if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(name) || !seenUserNames.Add(userName))
                {
                    continue;
                }

                var membership = await GetByCondition(o => o.UserName == userName && o.CompanyID == BaseParameter.CompanyID)
                    .OrderByDescending(o => o.Active == true)
                    .ThenBy(o => o.ID)
                    .FirstOrDefaultAsync();
                if (membership == null)
                {
                    membership = new Membership
                    {
                        UserName = userName,
                        Name = name,
                        CompanyID = BaseParameter.CompanyID,
                        NgayNghiViec = importRow.NgayNghiViec,
                        LyDoNghiViec = importRow.LyDoNghiViec?.Trim(),
                        Active = false,
                    };
                    InitializationSave(membership);
                    membership.Password = SecurityHelper.Encrypt(membership.GUID, membership.Password);
                    result.Count += await _MembershipRepository.AddAsync(membership);
                }
                else
                {
                    membership.UserName = userName;
                    membership.NgayNghiViec = importRow.NgayNghiViec;
                    membership.LyDoNghiViec = importRow.LyDoNghiViec?.Trim();
                    membership.Active = false;
                    result.Count += await _MembershipRepository.UpdateAsync(membership);
                }
                result.List ??= new List<Membership>();
                result.List.Add(membership);
            }

            return result;
        }
        public virtual async Task<BaseResult<Membership>> GetByUserNameAsync(BaseParameter<Membership> BaseParameter)
        {
            var result = new BaseResult<Membership>();
            result.BaseModel = new Membership();
            if (!string.IsNullOrEmpty(BaseParameter.UserName))
            {
                BaseParameter.UserName = BaseParameter.UserName.Trim();
                result.BaseModel = await GetByCondition(o => o.UserName == BaseParameter.UserName).FirstOrDefaultAsync();
            }

            return result;
        }

        public virtual async Task<BaseResult<Membership>> GetByCategoryHRMPhongBanIdAsync(BaseParameter<Membership> BaseParameter)
        {
            var result = new BaseResult<Membership>();
            result.List = new List<Membership>();
            if (BaseParameter != null && BaseParameter.CategoryHRMPhongBanID > 0)
            {
                var CategoryHRMPhongBanID = BaseParameter.CategoryHRMPhongBanID.Value;
                result.List = await GetByCondition(o => o.CategoryHRMPhongBanID == CategoryHRMPhongBanID && o.Active == true).ToListAsync();
            }
            return result;
        }

        public virtual async Task<BaseResult<Membership>> PrintAsync(BaseParameter<Membership> BaseParameter)
        {
            var result = new BaseResult<Membership>();
            string SheetName = this.GetType().Name;
            if (BaseParameter != null)
            {
                if (BaseParameter.BaseModel != null)
                {
                    if (!string.IsNullOrEmpty(BaseParameter.BaseModel.UserName))
                    {
                        string HTMLContent = GlobalHelper.InitializationString;
                        string physicalPathOpen = Path.Combine(_WebHostEnvironment.WebRootPath, GlobalHelper.HTML, "Membership.html");
                        using (FileStream fs = new FileStream(physicalPathOpen, FileMode.Open))
                        {
                            using (StreamReader r = new StreamReader(fs, Encoding.UTF8))
                            {
                                HTMLContent = r.ReadToEnd();
                            }
                        }
                        BaseParameter.BaseModel.FileName = QRCodeHelper.CreateQRCodeViaString(BaseParameter.BaseModel.UserName);
                        HTMLContent = HTMLContent.Replace(@"[FileName]", BaseParameter.BaseModel.FileName);
                        HTMLContent = HTMLContent.Replace(@"[UserName]", BaseParameter.BaseModel.UserName);
                        HTMLContent = HTMLContent.Replace(@"[Name]", BaseParameter.BaseModel.Name);

                        string fileName = BaseParameter.BaseModel.UserName + ".html";
                        string physicalPathCreate = Path.Combine(_WebHostEnvironment.WebRootPath, GlobalHelper.Download, SheetName);
                        Directory.CreateDirectory(physicalPathCreate);
                        GlobalHelper.DeleteFilesByPath(physicalPathCreate);
                        string filePath = Path.Combine(physicalPathCreate, fileName);
                        using (FileStream fs = new FileStream(filePath, FileMode.Create))
                        {
                            using (StreamWriter w = new StreamWriter(fs, Encoding.UTF8))
                            {
                                await w.WriteLineAsync(HTMLContent);
                            }
                        }
                        result.Message = GlobalHelper.URLSite + "/" + GlobalHelper.Download + "/" + SheetName + "/" + fileName;
                    }
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<Membership>> PrintByListAsync(BaseParameter<Membership> BaseParameter)
        {
            var result = new BaseResult<Membership>();
            string SheetName = this.GetType().Name;
            if (BaseParameter != null)
            {
                if (BaseParameter.List != null && BaseParameter.List.Count > 0)
                {
                    BaseParameter.List = BaseParameter.List.OrderBy(o => o.CategoryHRMPhongBanName).ThenBy(o => o.Name).ToList();
                    string HRMTheNhanVien = GlobalHelper.InitializationString;
                    string physicalPathOpen = Path.Combine(_WebHostEnvironment.WebRootPath, GlobalHelper.HTML, "HRMTheNhanVien20260807.html");
                    using (FileStream fs = new FileStream(physicalPathOpen, FileMode.Open))
                    {
                        using (StreamReader r = new StreamReader(fs, Encoding.UTF8))
                        {
                            HRMTheNhanVien = r.ReadToEnd();
                        }
                    }
                    StringBuilder HTMLContent = new StringBuilder();
                    for (int i = 0; i < BaseParameter.List.Count; i++)
                    {
                        BaseParameter.List[i].URL = GlobalHelper.TraceabilitySite + "EmployeeInfo/" + BaseParameter.List[i].UserName;
                        string Image = QRCodeHelper.CreateQRCodeViaString(BaseParameter.List[i].URL);
                        var HRMTheNhanVienSub = HRMTheNhanVien;
                        HRMTheNhanVienSub = HRMTheNhanVienSub.Replace(@"[FileName]", BaseParameter.List[i].FileName);
                        HRMTheNhanVienSub = HRMTheNhanVienSub.Replace(@"[CategoryHRMPhongBanName]", BaseParameter.List[i].CategoryHRMPhongBanName);
                        HRMTheNhanVienSub = HRMTheNhanVienSub.Replace(@"[Name]", BaseParameter.List[i].Name);
                        HRMTheNhanVienSub = HRMTheNhanVienSub.Replace(@"[Image]", Image);
                        HRMTheNhanVienSub = HRMTheNhanVienSub.Replace(@"[URL]", BaseParameter.List[i].URL);

                        if (i % 3 == 0)
                        {
                            HTMLContent.AppendLine(@"<div style=""width: 1080px; height: 1570px; border: 1px solid black;"">");
                        }
                        HTMLContent.AppendLine(HRMTheNhanVienSub);
                        if (i % 3 == 2)
                        {
                            HTMLContent.AppendLine("</div>");
                        }
                    }

                    string HTMLEmpty = GlobalHelper.InitializationString;
                    physicalPathOpen = Path.Combine(_WebHostEnvironment.WebRootPath, GlobalHelper.HTML, "HRMTheNhanVienEmpty.html");
                    using (FileStream fs = new FileStream(physicalPathOpen, FileMode.Open))
                    {
                        using (StreamReader r = new StreamReader(fs, Encoding.UTF8))
                        {
                            HTMLEmpty = r.ReadToEnd();
                        }
                    }
                    HTMLEmpty = HTMLEmpty.Replace(@"[Content]", HTMLContent.ToString());

                    string fileName = "TheNhanVien" + GlobalHelper.InitializationDateTimeCode + ".html";
                    string physicalPathCreate = Path.Combine(_WebHostEnvironment.WebRootPath, GlobalHelper.Download, SheetName);
                    Directory.CreateDirectory(physicalPathCreate);
                    GlobalHelper.DeleteFilesByPath(physicalPathCreate);
                    string filePath = Path.Combine(physicalPathCreate, fileName);
                    using (FileStream fs = new FileStream(filePath, FileMode.Create))
                    {
                        using (StreamWriter w = new StreamWriter(fs, Encoding.UTF8))
                        {
                            await w.WriteLineAsync(HTMLEmpty);
                        }
                    }
                    result.Message = GlobalHelper.URLSite + "/" + GlobalHelper.Download + "/" + SheetName + "/" + fileName;
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<Membership>> GetByCompanyID_SearchStringToListAsync(BaseParameter<Membership> BaseParameter)
        {
            var result = new BaseResult<Membership>();

            if (!string.IsNullOrEmpty(BaseParameter.SearchString))
            {
                BaseParameter.SearchString = BaseParameter.SearchString.Trim();
                result.List = await GetByCondition(o => !string.IsNullOrEmpty(o.UserName) && o.UserName.Contains(BaseParameter.SearchString)).ToListAsync();
                if (result.List.Count == 0)
                {
                    result.List = await GetByCondition(o => !string.IsNullOrEmpty(o.Phone) && o.Phone.Contains(BaseParameter.SearchString)).ToListAsync();
                }
                if (result.List.Count == 0)
                {
                    result.List = await GetByCondition(o => !string.IsNullOrEmpty(o.CCCD) && o.CCCD.Contains(BaseParameter.SearchString)).ToListAsync();
                }
                if (result.List.Count == 0)
                {
                    result.List = await GetByCondition(o => !string.IsNullOrEmpty(o.Name) && o.Name.Contains(BaseParameter.SearchString)).ToListAsync();
                }
            }
            else
            {
                result.List = await GetByCondition(o => o.Active == true && o.CompanyID == BaseParameter.CompanyID).ToListAsync();
            }
            return result;
        }
        public virtual async Task<BaseResult<Membership>> GetByCompanyID_SearchString_DateToListAsync(BaseParameter<Membership> BaseParameter)
        {
            var result = new BaseResult<Membership>();
            BaseParameter.CompanyID = BaseParameter.CompanyID ?? GlobalHelper.CompanyID;
            if (BaseParameter.CompanyID < 1)
            {
                BaseParameter.CompanyID = GlobalHelper.CompanyID;
            }
            BaseParameter.Date = BaseParameter.Date ?? GlobalHelper.InitializationDateTime;

            var ListCategoryHRMKyNang = await _CategoryHRMKyNangRepository.GetByCondition(o => o.Active == true).OrderByDescending(o => o.Month).ToListAsync();
            var ListCategoryProcess = await _CategoryProcessRepository.GetByCondition(o => o.Active == true).OrderBy(o => o.SortOrder).ToListAsync();

            var ListMembership = await GetByCondition(o => o.Active == true && o.CompanyID == BaseParameter.CompanyID).ToListAsync();
            for (var i = 0; i < ListMembership.Count; i++)
            {
                ListMembership[i].NgaySinh = ListMembership[i].NgaySinh ?? GlobalHelper.InitializationDateTime;
                ListMembership[i].NgayVaoLam = ListMembership[i].NgayVaoLam ?? GlobalHelper.InitializationDateTime;
                ListMembership[i].Tuoi = GlobalHelper.InitializationDateTime.Year - ListMembership[i].NgaySinh.Value.Year;
                TimeSpan difference = GlobalHelper.InitializationDateTime - ListMembership[i].NgayVaoLam.Value;
                ListMembership[i].Year = (int)(difference.TotalDays / 365);
                ListMembership[i].Month = (int)(difference.TotalDays % 365 / 30);
                ListMembership[i].Day = (int)(difference.TotalDays % 365 % 30);
                ListMembership[i].CategoryHRMKyNangID = ListMembership[i].CategoryHRMKyNangID ?? 16;
                var Month = (int)(difference.TotalDays / 30);
                var CategoryHRMKyNang = ListCategoryHRMKyNang.Where(o => o.Month <= Month).OrderByDescending(o => o.Month).FirstOrDefault();
                if (CategoryHRMKyNang != null && CategoryHRMKyNang.ID > 0)
                {
                    ListMembership[i].CategoryHRMKyNangID = CategoryHRMKyNang.ID;
                }
                if (ListMembership[i].CategoryHRMKyNangID > 0)
                {
                    CategoryHRMKyNang = ListCategoryHRMKyNang.Where(o => o.ID == ListMembership[i].CategoryHRMKyNangID).FirstOrDefault();
                    if (CategoryHRMKyNang != null)
                    {
                        ListMembership[i].CategoryHRMKyNangName = CategoryHRMKyNang.Code;
                    }
                }
            }
            await _MembershipRepository.UpdateRangeAsync(ListMembership);
            if (!string.IsNullOrEmpty(BaseParameter.SearchString))
            {
                BaseParameter.SearchString = BaseParameter.SearchString.Trim();
                result.List = await GetByCondition(o => o.Active == true && !string.IsNullOrEmpty(o.UserName) && o.UserName.Contains(BaseParameter.SearchString)).ToListAsync();
                if (result.List.Count == 0)
                {
                    result.List = await GetByCondition(o => o.Active == true && !string.IsNullOrEmpty(o.CategoryDepartmentName) && o.CategoryDepartmentName.Contains(BaseParameter.SearchString)).ToListAsync();
                }
                if (result.List.Count == 0)
                {
                    result.List = await GetByCondition(o => o.Active == true && !string.IsNullOrEmpty(o.CategoryHRMKyNangName) && o.CategoryHRMKyNangName.Contains(BaseParameter.SearchString)).ToListAsync();
                }
                if (result.List.Count == 0)
                {
                    result.List = await GetByCondition(o => o.Active == true && !string.IsNullOrEmpty(o.CategoryProcessName) && o.CategoryProcessName.Contains(BaseParameter.SearchString)).ToListAsync();
                }
                if (result.List.Count == 0)
                {
                    result.List = await GetByCondition(o => o.Active == true && !string.IsNullOrEmpty(o.CategoryHRMCaLamViecName) && o.CategoryHRMCaLamViecName.Contains(BaseParameter.SearchString)).ToListAsync();
                }
            }
            else
            {
                if (BaseParameter.Active == true)
                {
                    var ListCategoryDepartment = await _CategoryDepartmentRepository.GetByCondition(o => o.Active == true && o.CompanyID == BaseParameter.CompanyID && (o.ParentID == 26 || o.ParentID == 196)).ToListAsync();
                    var ListCategoryDepartmentID = ListCategoryDepartment.Select(o => o.ID).ToList();
                    result.List = await GetByCondition(o => o.Active == true && o.CompanyID == BaseParameter.CompanyID && ListCategoryDepartmentID.Contains(o.CategoryDepartmentID ?? 0)).ToListAsync();
                }
                else
                {
                    result.List = await GetByCondition(o => o.Active == true && o.CompanyID == BaseParameter.CompanyID).ToListAsync();
                }
            }
            var ListHRMChamCongNhatKy = await _HRMChamCongNhatKyRepository.GetByCondition(o => o.DateBegin != null && o.DateBegin.Value.Date == BaseParameter.Date.Value.Date).ToListAsync();
            var ListHRMChamCongNhatKyMembershipID = ListHRMChamCongNhatKy.Select(o => o.MembershipID).Distinct().ToList();
            var ListMembershipSave = new List<Membership>();
            for (var i = 0; i < ListHRMChamCongNhatKyMembershipID.Count; i++)
            {
                var Membership = result.List.Where(o => o.ID == ListHRMChamCongNhatKyMembershipID[i]).FirstOrDefault();
                if (Membership != null && Membership.ID > 0)
                {
                    Membership.IsOnline = true;
                    //Membership.CategoryDepartmentID = 250;
                    //Membership.CategoryDepartmentName = "Huyndai";
                    //if (Membership.CategoryProcessID < 1)
                    //{
                    //    var SoDu = i % 15;
                    //    var CategoryProcess = new CategoryProcess();
                    //    try
                    //    {
                    //        CategoryProcess = ListCategoryProcess[SoDu];
                    //        if (CategoryProcess != null && CategoryProcess.ID > 0)
                    //        {
                    //            Membership.CategoryProcessID = CategoryProcess.ID;
                    //            Membership.CategoryProcessName = CategoryProcess.Name;
                    //        }
                    //    }
                    //    catch (Exception ex)
                    //    {
                    //        var mess = ex.Message;
                    //    }
                    //}
                    //await _MembershipRepository.UpdateAsync(Membership);

                    //var ListHRMChamCongNhatKyMembership = ListHRMChamCongNhatKy.Where(o => o.MembershipID == Membership.ID).ToList();
                    //for (var j = 0; j < ListHRMChamCongNhatKyMembership.Count; j++)
                    //{
                    //    ListHRMChamCongNhatKyMembership[j].CategoryDepartmentIDBegin = Membership.CategoryDepartmentID;
                    //    ListHRMChamCongNhatKyMembership[j].CategoryDepartmentNameBegin = Membership.CategoryDepartmentName;
                    //    ListHRMChamCongNhatKyMembership[j].CategoryProcessID = Membership.CategoryProcessID;
                    //    ListHRMChamCongNhatKyMembership[j].CategoryProcessName = Membership.CategoryProcessName;
                    //}
                    //await _HRMChamCongNhatKyRepository.UpdateRangeAsync(ListHRMChamCongNhatKyMembership);
                }
            }
            result.List = result.List.OrderByDescending(o => o.IsOnline).ThenByDescending(o => o.CategoryDepartmentID).ToList();
            return result;
        }
        public override async Task<BaseResult<Membership>> GetByCompanyIDToListAsync(BaseParameter<Membership> BaseParameter)
        {
            var result = new BaseResult<Membership>();
            if (BaseParameter.CompanyID > 0)
            {
                result.List = await GetByCondition(o => o.Active == true && o.CompanyID == BaseParameter.CompanyID).ToListAsync();
                result.Count = result.List.Where(o => o.Active == true && o.IsOffice == true).ToList().Count;
                result.Sum = result.List.Where(o => o.Active == true && o.IsOffice != true).ToList().Count;
                switch (BaseParameter.Action)
                {
                    case 1:
                        result.List = result.List.Where(o => o.IsOffice == true).ToList();
                        break;
                    case 2:
                        result.List = result.List.Where(o => o.IsOffice != true).ToList();
                        break;
                }
            }
            return result;
        }
        public async Task<BaseResult<Membership>> GetByListUserNameToListAsync(BaseParameter<Membership> BaseParameter)
        {
            var result = new BaseResult<Membership>();
            if (!string.IsNullOrEmpty(BaseParameter.SearchString))
            {
                var ListUserName = BaseParameter.SearchString.Split(',').ToList();
                result.List = await GetByCondition(o => o.Active == true && !string.IsNullOrEmpty(o.UserName) && ListUserName.Contains(o.UserName)).ToListAsync();
            }
            return result;
        }
        public async Task<BaseResult<Membership>> GetByCompanyIDToList20260915Async(BaseParameter<Membership> BaseParameter)
        {
            var result = new BaseResult<Membership>();
            if (BaseParameter.CompanyID > 0)
            {
                result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID).ToListAsync();
                result.Count = result.List.Where(o => o.IsOffice == true).ToList().Count;
                result.Sum = result.List.Where(o => o.IsOffice == true).ToList().Count;
                switch (BaseParameter.Action)
                {
                    case 0:
                        result.List = result.List.ToList();
                        if (BaseParameter.Active001.HasValue)
                        {
                            result.List = BaseParameter.Active001.Value
                                ? result.List.Where(o => o.Active == true).ToList()
                                : result.List.Where(o => o.Active != true).ToList();
                        }
                        if (BaseParameter.Active003.HasValue)
                        {
                            result.List = BaseParameter.Active003.Value
                                ? result.List.Where(o => o.IsOffice == true).ToList()
                                : result.List.Where(o => o.IsOffice != true).ToList();
                        }
                        break;
                    case 1:
                        result.List = result.List.Where(o => o.IsOffice == true).ToList();
                        break;
                    case 2:
                        result.List = result.List.Where(o => o.IsOffice != true).ToList();
                        break;
                }
            }

            return result;
        }

        public virtual async Task<BaseResult<Membership>> GetByParentIDCategoryPhongBanIDAsync(BaseParameter<Membership> BaseParameter)
        {
            var result = new BaseResult<Membership>();
            result.List = new List<Membership>();
            if (BaseParameter == null || string.IsNullOrWhiteSpace(BaseParameter.UserName))
            {
                return result;
            }

            string UserName = BaseParameter.UserName.Trim();
            var MembershipCurrent = await _MembershipRepository
                .GetByCondition(o => o.UserName == UserName)
                .FirstOrDefaultAsync();
            if (MembershipCurrent?.CategoryHRMPhongBanID is not > 0)
            {
                return result;
            }

            var CategoryHRMPhongBan = _CategoryHRMPhongBanRepository
                .GetByID(MembershipCurrent.CategoryHRMPhongBanID.Value);
            if (CategoryHRMPhongBan?.ParentID is not > 0)
            {
                return result;
            }
            Membership Manager;
            if (CategoryHRMPhongBan.ParentID == 125) //Kho
            {
                Manager = await _MembershipRepository
                    .GetByCondition(m =>
                        m.CategoryHRMPhongBanID == CategoryHRMPhongBan.ParentID
                        && m.UserName == "25031001"
                        && m.Active == true)
                    .OrderBy(o => o.Name)
                    .FirstOrDefaultAsync();
            }
            else if (CategoryHRMPhongBan.ParentID == 127) //QC
            {
                Manager = await _MembershipRepository
                    .GetByCondition(m =>
                        m.CategoryHRMPhongBanID == CategoryHRMPhongBan.ParentID
                        && m.CategoryPositionID == 14
                        && m.Active == true)
                    .OrderBy(o => o.Name)
                    .FirstOrDefaultAsync();
            }
            else
            {
                Manager = await _MembershipRepository
                    .GetByCondition(m =>
                        m.CategoryHRMPhongBanID == CategoryHRMPhongBan.ParentID
                        && m.CategoryPositionID == 18
                        && m.Active == true)
                    .OrderBy(o => o.Name)
                    .FirstOrDefaultAsync();
            }

            if (Manager != null && (BaseParameter.CompanyID <= 0 || Manager.CompanyID == BaseParameter.CompanyID))
            {
                result.BaseModel = Manager;
            }

            return result;
        }

        public virtual async Task<BaseResult<Membership>> GetByCompanyIDToExcelAsync(BaseParameter<Membership> BaseParameter)
        {
            var result = new BaseResult<Membership>();
            if (BaseParameter.CompanyID > 0)
            {
                result.List = await GetByCondition(o => o.Active == true && o.CompanyID == BaseParameter.CompanyID).ToListAsync();
                string fileName = this.GetType().Name + "-" + GlobalHelper.InitializationDateTimeCode0001 + ".xlsx";
                var streamExport = new MemoryStream();
                InitializationExcel(result.List, streamExport);
                var physicalPathCreate = Path.Combine(_WebHostEnvironment.WebRootPath, GlobalHelper.Download, fileName);
                using (var stream = new FileStream(physicalPathCreate, FileMode.Create))
                {
                    streamExport.CopyTo(stream);
                }
                result.Message = GlobalHelper.URLSite + "/" + GlobalHelper.Download + "/" + fileName;
            }
            return result;
        }
        private void InitializationExcel(List<Membership> list, MemoryStream streamExport)
        {
            var Company = "DJG";
            if (list.Count > 0)
            {
                Company = list[0].CompanyName;
            }
            using (var package = new ExcelPackage(streamExport))
            {
                var workSheet = package.Workbook.Worksheets.Add(Company);
                int row = 1;
                int column = 1;
                workSheet.Cells[row, column].Value = "Tình trạng";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Phòng ban";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Chức danh";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Mã nhân viên";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Nhân viên";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Giới tính";
                column = column + 1;
                workSheet.Cells[row, column].Value = "CCCD";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Điện thoại";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Email";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Địa chỉ";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Ngày sinh";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Ngày vào làm";

                for (int i = 1; i <= column; i++)
                {
                    workSheet.Cells[1, i].Style.Font.Bold = true;
                    workSheet.Cells[1, i].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    workSheet.Cells[1, i].Style.Font.Name = "Times New Roman";
                    workSheet.Cells[1, i].Style.Font.Size = 12;
                    workSheet.Cells[1, i].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    workSheet.Cells[1, i].Style.Border.Left.Style = ExcelBorderStyle.Thin;
                    workSheet.Cells[1, i].Style.Border.Right.Style = ExcelBorderStyle.Thin;
                    workSheet.Cells[1, i].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                }
                row = row + 1;
                int no = 1;

                list = list.OrderBy(o => o.UserName).ThenBy(o => o.Name).ToList();

                foreach (var item in list)
                {
                    workSheet.Cells[row, 1].Value = item.CategoryHRMTinhTrangLamViecName;
                    workSheet.Cells[row, 2].Value = item.CategoryHRMPhongBanName;
                    workSheet.Cells[row, 3].Value = item.CategoryHRMChucDanhName;
                    workSheet.Cells[row, 4].Value = item.UserName;
                    workSheet.Cells[row, 5].Value = item.Name;
                    workSheet.Cells[row, 6].Value = item.CategoryHRMGioiTinhName;
                    workSheet.Cells[row, 7].Value = item.CCCD;
                    workSheet.Cells[row, 8].Value = item.Phone;
                    workSheet.Cells[row, 9].Value = item.Email;
                    try
                    {
                        workSheet.Cells[row, 10].Value = item.NgaySinh.Value.ToString("dd/MM/yyyy");
                    }
                    catch
                    {
                    }
                    try
                    {
                        workSheet.Cells[row, 11].Value = item.NgayVaoLam.Value.ToString("dd/MM/yyyy");
                    }
                    catch
                    {
                    }

                    for (int i = 1; i <= column; i++)
                    {
                        workSheet.Cells[row, i].Style.Font.Name = "Times New Roman";
                        workSheet.Cells[row, i].Style.Font.Size = 12;
                        workSheet.Cells[row, i].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                        workSheet.Cells[row, i].Style.Border.Left.Style = ExcelBorderStyle.Thin;
                        workSheet.Cells[row, i].Style.Border.Right.Style = ExcelBorderStyle.Thin;
                        workSheet.Cells[row, i].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                    }

                    row = row + 1;
                    no = no + 1;
                }
                for (int i = 1; i <= column; i++)
                {
                    workSheet.Column(i).AutoFit();
                }
                package.Save();
            }
            streamExport.Position = 0;

        }
        public virtual async Task<BaseResult<Membership>> GetByCompanyIDToExcel20260905Async(BaseParameter<Membership> BaseParameter)
        {
            var result = new BaseResult<Membership>();
            if (BaseParameter.CompanyID > 0)
            {
                result = await GetByCompanyIDToList20260915Async(BaseParameter);

                var ListCategoryHRMPhongBan = await _CategoryHRMPhongBanRepository.GetAllToListAsync();
                var ListCategoryPosition = await _CategoryPositionRepository.GetAllToListAsync();

                string fileName = this.GetType().Name + "-" + GlobalHelper.InitializationDateTimeCode0001 + ".xlsx";
                var streamExport = new MemoryStream();
                await InitializationExcel20260905(result.List, streamExport, ListCategoryHRMPhongBan, ListCategoryPosition);
                var physicalPathCreate = Path.Combine(_WebHostEnvironment.WebRootPath, GlobalHelper.Download, fileName);
                using (var stream = new FileStream(physicalPathCreate, FileMode.Create))
                {
                    streamExport.CopyTo(stream);
                }
                result.Message = GlobalHelper.URLSite + "/" + GlobalHelper.Download + "/" + fileName;
            }
            return result;
        }
        private async Task InitializationExcel20260905(List<Membership> list, MemoryStream streamExport
            , List<CategoryHRMPhongBan> ListCategoryHRMPhongBan, List<CategoryPosition> ListCategoryPosition)
        {
            var Company = "DJG";
            if (list.Count > 0)
            {
                Company = list[0].CompanyName;
            }
            using (var package = new ExcelPackage(streamExport))
            {
                var workSheet = package.Workbook.Worksheets.Add(Company);
                int row = 1;
                int column = 1;
                workSheet.Cells[row, column].Value = "No";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Mã";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Họ tên";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Tiếng Hàn";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Khối";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Phòng ban (Tiếng Hàn)";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Phòng ban (Tiếng Anh)";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Chức vụ (Tiếng Hàn)";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Chức vụ (Tiếng Anh)";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Cấp bậc";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Cấp bậc (Tiếng Hàn)";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Ngày vào";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Giới tính";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Trình độ";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Chuyên ngành";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Thời vụ qua công ty";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Nơi sinh";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Ngày sinh";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Nguyên quán";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Quốc tịch";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Dân tộc";
                column = column + 1;
                workSheet.Cells[row, column].Value = "CCCD";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Ngày cấp";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Ngày hết hạn";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Nơi cấp";
                column = column + 1;
                workSheet.Cells[row, column].Value = "ĐỊA CHỈ CCCD";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Địa chỉ tạm trú";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Điện thoại";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Email";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Tình trạng";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Nghỉ việc";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Lý do nghỉ việc";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Chứng chỉ";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Kinh nghiệm làm việc ở nước ngoài";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Trình độ ngoại ngữ";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Điều kiện hợp đồng";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Khen thưởng / Kỷ luật";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Lịch sử thăng chức";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Lịch sử đào tạo";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Kinh nghiệm làm việc";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Khác";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Ghi chú";

                for (int i = 1; i <= column; i++)
                {
                    workSheet.Cells[1, i].Style.Font.Bold = true;
                    workSheet.Cells[1, i].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    workSheet.Cells[1, i].Style.Font.Name = "Times New Roman";
                    workSheet.Cells[1, i].Style.Font.Size = 12;
                    workSheet.Cells[1, i].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    workSheet.Cells[1, i].Style.Border.Left.Style = ExcelBorderStyle.Thin;
                    workSheet.Cells[1, i].Style.Border.Right.Style = ExcelBorderStyle.Thin;
                    workSheet.Cells[1, i].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                }

                row = row + 1;
                int no = 1;

                list = list.OrderBy(o => o.UserName).ThenBy(o => o.Name).ToList();

                foreach (var item in list)
                {
                    workSheet.Cells[row, 1].Value = no;
                    workSheet.Cells[row, 2].Value = item.UserName;
                    workSheet.Cells[row, 3].Value = item.Name;
                    workSheet.Cells[row, 4].Value = item.Display;
                    workSheet.Cells[row, 5].Value = item.CategoryHRMKhoiName;


                    var CategoryHRMPhongBan = ListCategoryHRMPhongBan.Find(o => o.ID == item.CategoryHRMPhongBanID);
                    workSheet.Cells[row, 6].Value = CategoryHRMPhongBan != null ? CategoryHRMPhongBan.Display : item.DepartmentKorean;

                    workSheet.Cells[row, 7].Value = item.CategoryHRMPhongBanName;


                    workSheet.Cells[row, 8].Value = null;

                    workSheet.Cells[row, 9].Value = item.CategoryHRMChucDanhName;
                    workSheet.Cells[row, 10].Value = item.Rank;


                    var CategoryPosition = ListCategoryPosition.Find(o => o.ID == item.CategoryPositionID);
                    workSheet.Cells[row, 11].Value = CategoryPosition != null ? CategoryPosition.Display : item.RankKorean;
                    workSheet.Cells[row, 12].Value = item?.NgayVaoLam?.ToString("dd/MM/yyyy");
                    workSheet.Cells[row, 13].Value = item.CategoryHRMGioiTinhName;
                    workSheet.Cells[row, 14].Value = item.CategoryHRMTrinhDoName;
                    workSheet.Cells[row, 15].Value = item.CategoryHRMChuyenNganhName;
                    workSheet.Cells[row, 16].Value = item.EmploymentType;
                    workSheet.Cells[row, 17].Value = item.CCCDNoiSinh;
                    workSheet.Cells[row, 18].Value = item?.NgaySinh?.ToString("dd/MM/yyyy");
                    workSheet.Cells[row, 19].Value = item.NguyenQuanName;
                    workSheet.Cells[row, 20].Value = item.CategoryHRMQuocGiaName;
                    workSheet.Cells[row, 21].Value = item.CategoryHRMDanTocName;
                    workSheet.Cells[row, 22].Value = item.CCCD;
                    workSheet.Cells[row, 23].Value = item?.CCCDNgayCap?.ToString("dd/MM/yyyy");
                    workSheet.Cells[row, 24].Value = item?.CCCDNgayHetHan?.ToString("dd/MM/yyyy");
                    workSheet.Cells[row, 25].Value = item.CCCDNoiCap;
                    workSheet.Cells[row, 26].Value = item.CCCDiaChi;
                    workSheet.Cells[row, 27].Value = item.DiaChi;
                    workSheet.Cells[row, 28].Value = item.Phone;
                    workSheet.Cells[row, 29].Value = item.Email;
                    workSheet.Cells[row, 30].Value = item.CategoryHRMTinhTrangLamViecName;
                    workSheet.Cells[row, 31].Value = item?.NgayNghiViec?.ToString("dd/MM/yyyy");
                    workSheet.Cells[row, 32].Value = item.LyDoNghiViec;
                    workSheet.Cells[row, 33].Value = item.Certificate;
                    workSheet.Cells[row, 34].Value = item.OverseasExperience;
                    workSheet.Cells[row, 35].Value = item.ForeignLanguageLevel;
                    workSheet.Cells[row, 36].Value = item.ContractCondition;
                    workSheet.Cells[row, 37].Value = item.RewardsDiscipline;
                    workSheet.Cells[row, 38].Value = item.PromotionHistory;
                    workSheet.Cells[row, 39].Value = item?.TrainingDate?.ToString("dd/MM/yyyy");
                    workSheet.Cells[row, 40].Value = item.WorkExperience;
                    workSheet.Cells[row, 41].Value = item.Other;
                    workSheet.Cells[row, 42].Value = item.Note;

                    for (int i = 1; i <= column; i++)
                    {
                        workSheet.Cells[row, i].Style.Font.Name = "Times New Roman";
                        workSheet.Cells[row, i].Style.Font.Size = 12;
                        workSheet.Cells[row, i].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                        workSheet.Cells[row, i].Style.Border.Left.Style = ExcelBorderStyle.Thin;
                        workSheet.Cells[row, i].Style.Border.Right.Style = ExcelBorderStyle.Thin;
                        workSheet.Cells[row, i].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                    }

                    row = row + 1;
                    no = no + 1;
                }


                for (int i = 1; i <= column; i++)
                {
                    workSheet.Column(i).AutoFit();
                }
                package.Save();
            }
            streamExport.Position = 0;
        }
        public virtual async Task<BaseResult<Membership>> TranslateKoreanAsync(BaseParameter<Membership> BaseParameter)
        {
            var result = new BaseResult<Membership>();
            try
            {
                if (BaseParameter.CompanyID > 0)
                {

                    await TranslateKoreanCategoryPositionAsync();
                    await TranslateKoreanCategoryHRMChucDanhAsync();
                    await TranslateKoreanCategoryHRMPhongBanAsync();

                    result = await GetByCompanyIDToList20260915Async(BaseParameter);
                    if (result.List != null && result.List.Count > 0)
                    {
                        await TranslateKoreanMembershipBatchAsync(result.List);
                        await _MembershipRepository.UpdateRangeAsync(result.List);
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


        public virtual async Task TranslateKoreanMembershipBatchAsync(List<Membership> List)
        {
            if (List == null || List.Count == 0)
            {
                return;
            }


            var DistictNames = List.Where(o => !string.IsNullOrEmpty(o.Name))
                .Select(o => o.Name).Distinct().ToList();
            var DistictDepartments = List.Where(o => !string.IsNullOrEmpty(o.CategoryDepartmentName))
                .Select(o => o.CategoryDepartmentName).Distinct().ToList();
            var DistictPositions = List.Where(o => !string.IsNullOrEmpty(o.CategoryPositionName))
                .Select(o => o.CategoryPositionName).Distinct().ToList();
            var DistictChucDanh = List.Where(o => !string.IsNullOrEmpty(o.CategoryHRMChucDanhName))
                .Select(o => o.CategoryHRMChucDanhName).Distinct().ToList();

            var AllTexts = new List<string>();
            AllTexts.AddRange(DistictNames);
            AllTexts.AddRange(DistictDepartments);
            AllTexts.AddRange(DistictPositions);
            AllTexts.AddRange(DistictChucDanh);

            var TranslatedTexts = await DeepLHelper.TranslateKoreanListAsync(AllTexts);

            var DictionaryName = new Dictionary<string, string>();
            var DictionaryDepartmentName = new Dictionary<string, string>();
            var DictionaryPositionName = new Dictionary<string, string>();
            var DictionaryChucDanh = new Dictionary<string, string>();
            for (int i = 0; i < DistictNames.Count; i++)
            {
                DictionaryName[DistictNames[i]] = TranslatedTexts[i];
            }
            for (int i = 0; i < DistictDepartments.Count; i++)
            {
                DictionaryDepartmentName[DistictDepartments[i]] = TranslatedTexts[DistictNames.Count + i];
            }
            for (int i = 0; i < DistictPositions.Count; i++)
            {
                DictionaryPositionName[DistictPositions[i]] = TranslatedTexts[DistictNames.Count + DistictDepartments.Count + i];
            }
            for (int i = 0; i < DistictChucDanh.Count; i++)
            {
                DictionaryChucDanh[DistictChucDanh[i]] = TranslatedTexts[DistictNames.Count + DistictDepartments.Count + DistictPositions.Count + i];
            }

            foreach (var item in List)
            {
                if (!string.IsNullOrEmpty(item.Name) && DictionaryName.ContainsKey(item.Name))
                {
                    item.Display = DictionaryName[item.Name];
                    item.NameKorean = DictionaryName[item.Name];
                }
                if (!string.IsNullOrEmpty(item.CategoryDepartmentName) && DictionaryDepartmentName.ContainsKey(item.CategoryDepartmentName))
                {
                    item.DepartmentKorean = DictionaryDepartmentName[item.CategoryDepartmentName];
                }
                if (!string.IsNullOrEmpty(item.CategoryPositionName) && DictionaryPositionName.ContainsKey(item.CategoryPositionName))
                {
                    item.RankKorean = DictionaryPositionName[item.CategoryPositionName];
                }
                if (!string.IsNullOrEmpty(item.CategoryHRMChucDanhName) && DictionaryChucDanh.ContainsKey(item.CategoryHRMChucDanhName))
                {
                    item.PositionKorean = DictionaryChucDanh[item.CategoryHRMChucDanhName];
                }
            }
        }


        public virtual async Task<BaseResult<Membership>> SyncFileName(BaseParameter<Membership> baseParameter)
        {
            var result = new BaseResult<Membership>();
            try
            {
                var listMembership = await _MembershipRepository.GetAllToListAsync();
                if (listMembership == null)
                {
                    listMembership = new List<Membership>();
                }

                var listNeedSync = listMembership
                    .Where(o => !string.IsNullOrWhiteSpace(o.FileName)
                        && o.FileName.StartsWith("http://rad.dongjin-global.com:83"))
                    .ToList();

                if (listNeedSync.Count == 0)
                {
                    result.StatusCode = 200;
                    result.Message = "Không có FileName cần đồng bộ.";
                    return result;
                }

                string folderPath = Path.Combine(_WebHostEnvironment.WebRootPath, GlobalHelper.Upload, "Membership");
                Directory.CreateDirectory(folderPath);

                int successCount = 0;
                int errorCount = 0;
                using var client = new HttpClient();
                foreach (var item in listNeedSync)
                {
                    try
                    {
                        var imageBytes = await client.GetByteArrayAsync(item.FileName);
                        var safeName = Helper.FileNameHelper.GetSafeFileName($"{item.ID}-{item.UserName}-{item.Search}", ".jpg");
                        var physicalPath = Path.Combine(folderPath, safeName);
                        await System.IO.File.WriteAllBytesAsync(physicalPath, imageBytes);

                        item.FileName = $"http://192.168.103.221:230/{GlobalHelper.Upload}/Membership/{safeName}";
                        await _MembershipRepository.UpdateAsync(item);
                        successCount++;
                    }
                    catch
                    {
                        errorCount++;
                    }
                }

                result.StatusCode = 200;
                result.Message = $"Đồng bộ FileName thành công {successCount} bản ghi" +
                    (errorCount > 0 ? $", lỗi {errorCount} bản ghi." : ".");
                result.List = listNeedSync;
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }

            return result;
        }

        public virtual async Task<BaseResult<CategoryHRMChucDanh>> TranslateKoreanCategoryHRMChucDanhAsync()
        {
            var result = new BaseResult<CategoryHRMChucDanh>();

            var List = await _CategoryHRMChucDanhRepository
                .GetAllToListAsync();

            var DistictNames = List.Where(o => !string.IsNullOrEmpty(o.Name))
                .Select(o => o.Name).Distinct().ToList();
            var TranslatedTexts = await DeepLHelper.TranslateKoreanListAsync(DistictNames);
            var TranslationBy = new Dictionary<string, string>();
            for (int i = 0; i < DistictNames.Count; i++)
            {
                TranslationBy[DistictNames[i]] = TranslatedTexts[i];
            }

            foreach (var item in List)
            {
                if (!string.IsNullOrEmpty(item.Name) && TranslationBy.ContainsKey(item.Name))
                {
                    item.Display = TranslationBy[item.Name];
                }
            }

            await _CategoryHRMChucDanhRepository.UpdateRangeAsync(List);

            result.List = List;
            return result;
        }


        public virtual async Task<BaseResult<CategoryPosition>> TranslateKoreanCategoryPositionAsync()
        {
            var result = new BaseResult<CategoryPosition>();

            var List = await _CategoryPositionRepository
                .GetAllToListAsync();

            var DistictNames = List.Where(o => !string.IsNullOrEmpty(o.Name))
                .Select(o => o.Name).Distinct().ToList();
            var TranslatedTexts = await DeepLHelper.TranslateKoreanListAsync(DistictNames);
            var TranslationBy = new Dictionary<string, string>();
            for (int i = 0; i < DistictNames.Count; i++)
            {
                TranslationBy[DistictNames[i]] = TranslatedTexts[i];
            }

            foreach (var item in List)
            {
                if (!string.IsNullOrEmpty(item.Name) && TranslationBy.ContainsKey(item.Name))
                {
                    item.Display = TranslationBy[item.Name];
                }
            }

            await _CategoryPositionRepository.UpdateRangeAsync(List);

            result.List = List;
            return result;
        }
        public virtual async Task<BaseResult<CategoryHRMPhongBan>> TranslateKoreanCategoryHRMPhongBanAsync()
        {
            var result = new BaseResult<CategoryHRMPhongBan>();

            var List = await _CategoryHRMPhongBanRepository
                .GetAllToListAsync();

            var DistictNames = List.Where(o => !string.IsNullOrEmpty(o.Name))
                .Select(o => o.Name).Distinct().ToList();
            var TranslatedTexts = await DeepLHelper.TranslateKoreanListAsync(DistictNames);
            var TranslationBy = new Dictionary<string, string>();
            for (int i = 0; i < DistictNames.Count; i++)
            {
                TranslationBy[DistictNames[i]] = TranslatedTexts[i];
            }

            foreach (var item in List)
            {
                if (!string.IsNullOrEmpty(item.Name) && TranslationBy.ContainsKey(item.Name))
                {
                    item.Display = TranslationBy[item.Name];
                }
            }

            await _CategoryHRMPhongBanRepository.UpdateRangeAsync(List);

            result.List = List;
            return result;
        }

        public virtual async Task<BaseResult<Membership>> ChangePasswordAsync(long membershipID, MembershipChangePasswordModel model)
        {
            var result = new BaseResult<Membership>();
            result.BaseModel = new Membership();

            if (membershipID <= 0)
            {
                result.StatusCode = 401;
                result.Message = "Phiên đăng nhập không hợp lệ.\n로그인 세션이 유효하지 않습니다.";
                return result;
            }

            if (model == null
                || string.IsNullOrWhiteSpace(model.OldPassword)
                || string.IsNullOrWhiteSpace(model.NewPassword)
                || string.IsNullOrWhiteSpace(model.ConfirmPassword))
            {
                result.StatusCode = 400;
                result.Message = "Vui lòng nhập đầy đủ thông tin mật khẩu.\n비밀번호 정보를 모두 입력해 주세요.";
                return result;
            }

            var oldPassword = model.OldPassword.Trim();
            var newPassword = model.NewPassword.Trim();
            var confirmPassword = model.ConfirmPassword.Trim();

            if (newPassword != confirmPassword)
            {
                result.StatusCode = 400;
                result.Message = "Mật khẩu mới và xác nhận mật khẩu không khớp.\n새 비밀번호와 확인 비밀번호가 일치하지 않습니다.";
                return result;
            }

            if (newPassword.Length < 8
                || !newPassword.Any(char.IsUpper)
                || !newPassword.Any(char.IsLower)
                || !newPassword.Any(char.IsDigit))
            {
                result.StatusCode = 400;
                result.Message = "Mật khẩu phải từ 8 ký tự trở lên, bao gồm chữ hoa, chữ thường và chữ số.\n비밀번호는 8자 이상이며 대문자, 소문자 및 숫자를 포함해야 합니다.";
                return result;
            }

            if (newPassword == oldPassword)
            {
                result.StatusCode = 400;
                result.Message = "Mật khẩu mới không được trùng với mật khẩu hiện tại.\n새 비밀번호는 현재 비밀번호와 달라야 합니다.";
                return result;
            }

            var membership = await GetByCondition(o => o.ID == membershipID && o.Active == true).FirstOrDefaultAsync();
            if (membership == null)
            {
                result.StatusCode = 404;
                result.Message = "Không tìm thấy thông tin tài khoản.\n계정 정보를 찾을 수 없습니다.";
                return result;
            }

            bool isOldPasswordCorrect = false;
            try
            {
                string currentPasswordDecrypted = SecurityHelper.Decrypt(membership.GUID, membership.Password);
                isOldPasswordCorrect = currentPasswordDecrypted.Equals(oldPassword);
            }
            catch (Exception ex)
            {
                string message = ex.Message;
            }

            if (!isOldPasswordCorrect)
            {
                result.StatusCode = 400;
                result.Message = "Mật khẩu hiện tại không chính xác.\n현재 비밀번호가 올바르지 않습니다.";
                return result;
            }

            Console.WriteLine("[PasswordFlow] ChangePassword start. UserName=" + membership.UserName);

            membership.Password = SecurityHelper.Encrypt(membership.GUID, newPassword);
            membership.UpdateDate = DateTime.Now;
            membership.UpdateUserID = membership.ID;
            membership.UpdateUserCode = membership.UserName;
            membership.UpdateUserName = membership.Name;

            await _MembershipRepository.UpdateAsync(membership);
            Console.WriteLine("[PasswordFlow] ChangePassword saved to ERP. UserName=" + membership.UserName);

            await SyncPasswordToLegacySystemsAsync(
                membership.UserName,
                newPassword,
                false,
                model.IPAddress ?? "Unknown");

            result.StatusCode = 200;
            result.Message = "Đổi mật khẩu thành công.";
            return result;
        }
    }
}

