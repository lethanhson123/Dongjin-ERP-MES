namespace Service.Implement
{
    public class HRMChamCongLichSuService : BaseService<HRMChamCongLichSu, IHRMChamCongLichSuRepository>
    , IHRMChamCongLichSuService
    {
        private readonly IHRMChamCongLichSuRepository _HRMChamCongLichSuRepository;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        private readonly IMembershipRepository _MembershipRepository;
        private readonly ICategoryHRMSuatAnRepository _CategoryHRMSuatAnRepository;
        private readonly ICategoryHRMPhongBanRepository _CategoryHRMPhongBanRepository;
        private readonly ICategoryProcessRepository _CategoryProcessRepository;
        private readonly ICategoryHRMCaLamViecRepository _CategoryHRMCaLamViecRepository;
        private readonly IHRMChamCongNhatKyRepository _HRMChamCongNhatKyRepository;
        public HRMChamCongLichSuService(IHRMChamCongLichSuRepository HRMChamCongLichSuRepository
            , IWebHostEnvironment webHostEnvironment
            , IMembershipRepository MembershipRepository
            , ICategoryHRMSuatAnRepository CategoryHRMSuatAnRepository
            , ICategoryHRMPhongBanRepository CategoryHRMPhongBanRepository
            , ICategoryProcessRepository CategoryProcessRepository
            , ICategoryHRMCaLamViecRepository CategoryHRMCaLamViecRepository
            , IHRMChamCongNhatKyRepository HRMChamCongNhatKyRepository

            ) : base(HRMChamCongLichSuRepository)
        {
            _HRMChamCongLichSuRepository = HRMChamCongLichSuRepository;
            _WebHostEnvironment = webHostEnvironment;
            _MembershipRepository = MembershipRepository;
            _CategoryHRMSuatAnRepository = CategoryHRMSuatAnRepository;
            _CategoryHRMPhongBanRepository = CategoryHRMPhongBanRepository;
            _CategoryProcessRepository = CategoryProcessRepository;
            _CategoryHRMCaLamViecRepository = CategoryHRMCaLamViecRepository;
            _HRMChamCongNhatKyRepository = HRMChamCongNhatKyRepository;
        }
        public override void InitializationSave(HRMChamCongLichSu model)
        {
            model.Active = model.Active ?? true;
            model.Date = model.Date ?? GlobalHelper.InitializationDateTime;
            model.CompanyID = model.CompanyID ?? GlobalHelper.CompanyID;
            if (model.CategoryProcessID > 0)
            {
                var CategoryProcess = _CategoryProcessRepository.GetByID(model.CategoryProcessID.Value);
                model.CategoryProcessName = CategoryProcess.Name;
            }
            model.CategoryHRMCaLamViecID = model.CategoryHRMCaLamViecID;
            if (model.CategoryHRMCaLamViecID > 0)
            {
                var CategoryHRMCaLamViec = _CategoryHRMCaLamViecRepository.GetByID(model.CategoryHRMCaLamViecID.Value);
                model.CategoryHRMCaLamViecName = CategoryHRMCaLamViec.Name + " (From " + CategoryHRMCaLamViec.Quantity01 + ":" + CategoryHRMCaLamViec.Quantity02 + " to " + CategoryHRMCaLamViec.Quantity03 + ":" + CategoryHRMCaLamViec.Quantity04 + ")";
                model.IsCaDem = CategoryHRMCaLamViec.IsCaDem;
                model.IsTangCa = CategoryHRMCaLamViec.IsTangCa;
            }
            if (model.CategoryHRMSuatAnID > 0)
            {
                var CategoryHRMSuatAn = _CategoryHRMSuatAnRepository.GetByID(model.CategoryHRMSuatAnID.Value);
                model.CategoryHRMSuatAnName = CategoryHRMSuatAn.Name;
            }

            var Membership = new Membership();
            if (model.ParentID > 0)
            {
                Membership = _MembershipRepository.GetByID(model.ParentID.Value);

            }
            else
            {
                if (!string.IsNullOrEmpty(model.MembershipCode))
                {
                    model.MembershipCode = model.MembershipCode.Trim();
                    Membership = _MembershipRepository.GetByCondition(o => o.UserName == model.MembershipCode).FirstOrDefault();

                }
            }
            if (Membership != null && Membership.ID > 0)
            {
                model.ParentName = Membership.UserName;
                model.MembershipCode = Membership.UserName;
                model.MembershipName = Membership.Name;
                model.MembershipFileName = Membership.FileName;
                model.MembershipPhone = Membership.Phone;
                model.MembershipCCCD = Membership.CCCD;
                model.CompanyID = model.CompanyID ?? Membership.CompanyID;
                model.CategoryHRMPhongBanID = model.CategoryHRMPhongBanID ?? Membership.CategoryHRMPhongBanID;
                model.CategoryHRMPhongBanName = model.CategoryHRMPhongBanName ?? Membership.CategoryHRMPhongBanName;

                if (model.CategoryHRMPhongBanID > 0)
                {
                    var CategoryHRMPhongBan = _CategoryHRMPhongBanRepository.GetByID(model.CategoryHRMPhongBanID.Value);
                    if (CategoryHRMPhongBan != null && CategoryHRMPhongBan.ID > 0)
                    {
                        model.CategoryHRMPhongBanName = CategoryHRMPhongBan.Name;
                    }
                    Membership.CategoryHRMPhongBanID = model.CategoryHRMPhongBanID;
                    Membership.CategoryHRMPhongBanName = model.CategoryHRMPhongBanName;
                    _MembershipRepository.Update(Membership);
                }
            }

            if (model.CategoryHRMPhongBanID > 0)
            {
                var CategoryHRMPhongBan = _CategoryHRMPhongBanRepository.GetByID(model.CategoryHRMPhongBanID.Value);
                if (CategoryHRMPhongBan != null && CategoryHRMPhongBan.ID > 0)
                {
                    model.CategoryHRMPhongBanName = CategoryHRMPhongBan.Name;
                }
            }

            //var ListHRMChamCongLichSu = _HRMChamCongLichSuRepository.GetByCondition(o => o.ParentID == model.ParentID).ToList();
            //model.RowVersion = ListHRMChamCongLichSu.Count + 1;
        }
        public override async Task<BaseResult<HRMChamCongLichSu>> SaveAsync(BaseParameter<HRMChamCongLichSu> BaseParameter)
        {
            var result = new BaseResult<HRMChamCongLichSu>();
            if (!string.IsNullOrEmpty(BaseParameter.BaseModel.Display))
            {
                try
                {
                    var Date = BaseParameter.BaseModel.Display.Split(' ')[0];
                    var Time = BaseParameter.BaseModel.Display.Split(' ')[1];
                    if (Date.Contains(":"))
                    {
                        Date = BaseParameter.BaseModel.Display.Split(' ')[1];
                        Time = BaseParameter.BaseModel.Display.Split(' ')[0];
                    }

                    BaseParameter.BaseModel.Date = GlobalHelper.CovertStringToDateTime(Date);
                    BaseParameter.BaseModel.Display = BaseParameter.BaseModel.Date.Value.ToString("MM/dd/yyyy") + " " + Time;
                    BaseParameter.BaseModel.Date = DateTime.Parse(BaseParameter.BaseModel.Display);
                    BaseParameter.BaseModel.Display = GlobalHelper.InitializationString;
                }
                catch (Exception ex)
                {
                    string msg = ex.Message;
                }
            }
            InitializationSave(BaseParameter.BaseModel);
            if (BaseParameter.BaseModel.ID > 0)
            {
                result = await UpdateAsync(BaseParameter);
            }
            else
            {
                result = await AddAsync(BaseParameter);
            }
            return result;
        }
       

        public virtual async Task<BaseResult<HRMChamCongLichSu>> SaveByBarcodeAsync(BaseParameter<HRMChamCongLichSu> BaseParameter)
        {
            var result = new BaseResult<HRMChamCongLichSu>();
            result.BaseModel = new HRMChamCongLichSu();
            result.BaseModel.Date = GlobalHelper.InitializationDateTime;
            result.BaseModel.Active = false;
            result.BaseModel.Note = "Chưa xác định";
            result.BaseModel.Description = "Unknown";
            result.BaseModel.MembershipCode = BaseParameter.UserName;

            if (!string.IsNullOrEmpty(BaseParameter.Barcode))
            {
                BaseParameter.Barcode = BaseParameter.Barcode.Trim();
                var HRMChamCongLichSuCheck = await _HRMChamCongLichSuRepository.GetByCondition(o => o.Barcode == BaseParameter.Barcode).FirstOrDefaultAsync();
                if (HRMChamCongLichSuCheck != null && HRMChamCongLichSuCheck.ID > 0)
                {
                    result.BaseModel.ID = HRMChamCongLichSuCheck.ID;
                    result.BaseModel.Active = false;
                    result.BaseModel.Note = "Barcode đã sử dụng";
                    result.BaseModel.Description = "The barcode has been used";
                }
                if (HRMChamCongLichSuCheck == null)
                {
                    if (!string.IsNullOrEmpty(BaseParameter.UserName))
                    {
                        BaseParameter.UserName = BaseParameter.UserName.Trim();
                        var Membership = await _MembershipRepository.GetByCondition(o => o.UserName == BaseParameter.UserName).FirstOrDefaultAsync();
                        if (Membership == null)
                        {
                            result.BaseModel.Active = false;
                            result.BaseModel.Note = "Mã nhân viên không tồn tại";
                            result.BaseModel.Description = "The employee code does not exist";
                        }
                        if (Membership != null && Membership.ID > 0)
                        {
                            result.BaseModel = new HRMChamCongLichSu();
                            result.BaseModel.Active = true;
                            result.BaseModel.Note = "Thành công";
                            result.BaseModel.Description = "Success";
                            result.BaseModel.Barcode = BaseParameter.Barcode;
                            result.BaseModel.ParentID = Membership.ID;
                            BaseParameter.BaseModel = result.BaseModel;
                            result = await SaveAsync(BaseParameter);
                        }
                    }
                }
            }

            return result;
        }
        public virtual async Task<BaseResult<HRMChamCongLichSu>> SaveByUserNameAsync(BaseParameter<HRMChamCongLichSu> BaseParameter)
        {
            var result = new BaseResult<HRMChamCongLichSu>();
            result.BaseModel = new HRMChamCongLichSu();
            result.BaseModel.Date = GlobalHelper.InitializationDateTime;
            result.BaseModel.Active = false;
            result.BaseModel.Note = "Chưa xác định";
            result.BaseModel.Description = "Unknown";
            if (!string.IsNullOrEmpty(BaseParameter.UserName))
            {
                BaseParameter.UserName = BaseParameter.UserName.Trim();
                BaseParameter.UserName = BaseParameter.UserName.Split('/')[BaseParameter.UserName.Split('/').Length - 1];
                var Membership = await _MembershipRepository.GetByCondition(o => o.UserName == BaseParameter.UserName).FirstOrDefaultAsync();
                if (Membership == null)
                {
                    result.BaseModel.Active = false;
                    result.BaseModel.Note = "Mã nhân viên không tồn tại";
                    result.BaseModel.Description = "The employee code does not exist";
                }
                if (Membership != null && Membership.ID > 0)
                {
                    result.BaseModel = new HRMChamCongLichSu();
                    result.BaseModel.Active = true;
                    result.BaseModel.Note = "Thành công";
                    result.BaseModel.Description = "Success";
                    result.BaseModel.Barcode = BaseParameter.Barcode;
                    result.BaseModel.FileName = BaseParameter.SearchString;
                    result.BaseModel.CategoryHRMPhongBanID = BaseParameter.CategoryHRMPhongBanID;
                    result.BaseModel.ParentID = Membership.ID;
                    BaseParameter.BaseModel = result.BaseModel;
                    result = await SaveAsync(BaseParameter);
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<HRMChamCongLichSu>> CreateAutoAsync(BaseParameter<HRMChamCongLichSu> BaseParameter)
        {
            var result = new BaseResult<HRMChamCongLichSu>();

            string sqlUpdate = @"update HRMChamCongLichSu set CategoryHRMCaLamViecID=15 where CategoryHRMCaLamViecID is null";
            await MySQLHelper.ExecuteNonQueryAsync(GlobalHelper.ERP_MariaDBConectionString, sqlUpdate);

            sqlUpdate = @"UPDATE HRMChamCongLichSu h
                INNER JOIN Membership m ON m.UserName = h.MembershipCode
                SET h.CategoryHRMPhongBanID = m.CategoryHRMPhongBanID
                WHERE (h.CategoryHRMPhongBanID IS NULL OR h.CategoryHRMPhongBanID = 0)
                  AND m.CategoryHRMPhongBanID IS NOT NULL
                  AND m.CategoryHRMPhongBanID > 0";
            await MySQLHelper.ExecuteNonQueryAsync(GlobalHelper.ERP_MariaDBConectionString, sqlUpdate);

            sqlUpdate = @"UPDATE HRMChamCongLichSu h
                INNER JOIN CategoryHRMPhongBan p ON h.CategoryHRMPhongBanID = p.ID
                SET h.CategoryHRMPhongBanName = p.Name
                WHERE h.CategoryHRMPhongBanID IS NOT NULL
                  AND h.CategoryHRMPhongBanID > 0";
            await MySQLHelper.ExecuteNonQueryAsync(GlobalHelper.ERP_MariaDBConectionString, sqlUpdate);

            result = await GetByCompanyID_CategoryHRMPhongBanID_DateBegin_DateEnd_SearchStringToListAsync(BaseParameter);
            var ListHRMChamCongLichSu = result.List;
            var ListCategoryHRMCaLamViec = await _CategoryHRMCaLamViecRepository.GetAllToListAsync();

            for (int i = 0; i < ListHRMChamCongLichSu.Count; i++)
            {
                var CategoryHRMCaLamViec = ListCategoryHRMCaLamViec.Where(o => o.ID == ListHRMChamCongLichSu[i].CategoryHRMCaLamViecID.Value).FirstOrDefault();
                if (CategoryHRMCaLamViec != null && CategoryHRMCaLamViec.ID > 0)
                {
                    ListHRMChamCongLichSu[i].CategoryHRMCaLamViecName = CategoryHRMCaLamViec.Name + " (From " + CategoryHRMCaLamViec.Quantity01 + ":" + CategoryHRMCaLamViec.Quantity02 + " to " + CategoryHRMCaLamViec.Quantity03 + ":" + CategoryHRMCaLamViec.Quantity04 + ")";
                    ListHRMChamCongLichSu[i].IsCaDem = CategoryHRMCaLamViec.IsCaDem;
                    ListHRMChamCongLichSu[i].IsTangCa = CategoryHRMCaLamViec.IsTangCa;
                }
            }
            await _HRMChamCongLichSuRepository.UpdateRangeAsync(ListHRMChamCongLichSu);

            return result;
        }
        public virtual async Task<BaseResult<HRMChamCongLichSu>> GetByCompanyID_CategoryHRMPhongBanID_DateBegin_DateEnd_SearchStringToListAsync(BaseParameter<HRMChamCongLichSu> BaseParameter)
        {
            var result = new BaseResult<HRMChamCongLichSu>();
            result.List = new List<HRMChamCongLichSu>();
            if (BaseParameter.CompanyID > 0 && BaseParameter.DateBegin != null && BaseParameter.DateEnd != null)
            {
                if (!string.IsNullOrWhiteSpace(BaseParameter.SearchString))
                {
                    BaseParameter.SearchString = BaseParameter.SearchString.Trim();
                    result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID &&
                        (BaseParameter.CategoryHRMPhongBanID <= 0 || o.CategoryHRMPhongBanID == BaseParameter.CategoryHRMPhongBanID) &&
                        o.MembershipCode == BaseParameter.SearchString && o.Date != null &&
                        o.Date.Value.Date >= BaseParameter.DateBegin.Value.Date &&
                        o.Date.Value.Date <= BaseParameter.DateEnd.Value.Date).ToListAsync();
                }
                else
                {
                    if (BaseParameter.CategoryHRMPhongBanID > 0)
                    {
                        result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && (o.CategoryHRMPhongBanID == BaseParameter.CategoryHRMPhongBanID) && o.Date != null && o.Date.Value.Date >= BaseParameter.DateBegin.Value.Date && o.Date.Value.Date <= BaseParameter.DateEnd.Value.Date).ToListAsync();
                    }
                    else
                    {
                        result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.Date != null && o.Date.Value.Date >= BaseParameter.DateBegin.Value.Date && o.Date.Value.Date <= BaseParameter.DateEnd.Value.Date).ToListAsync();
                    }
                }
            }
            result.List = result.List.OrderByDescending(o => o.Date).ThenBy(o => o.MembershipCode).ToList();

            result.ListFilter = new List<HRMChamCongLichSu>();

            var HRMChamCongLichSu = new HRMChamCongLichSu();
            HRMChamCongLichSu.CategoryHRMCaLamViecName = "Ca ngày / 주간 근무";
            HRMChamCongLichSu.SortOrder = result.List.Where(o => o.IsCaDem != true).ToList().Count;
            result.ListFilter.Add(HRMChamCongLichSu);

            HRMChamCongLichSu = new HRMChamCongLichSu();
            HRMChamCongLichSu.CategoryHRMCaLamViecName = "Ca đêm / 야간 근무";
            HRMChamCongLichSu.SortOrder = result.List.Where(o => o.IsCaDem == true).ToList().Count;
            result.ListFilter.Add(HRMChamCongLichSu);

            HRMChamCongLichSu = new HRMChamCongLichSu();
            HRMChamCongLichSu.CategoryHRMCaLamViecName = "Tăng ca / 시간 외에";
            HRMChamCongLichSu.SortOrder = result.List.Where(o => o.IsTangCa == true).ToList().Count;
            result.ListFilter.Add(HRMChamCongLichSu);

            HRMChamCongLichSu = new HRMChamCongLichSu();
            HRMChamCongLichSu.CategoryHRMCaLamViecName = "Không tăng ca / 초과 근무 없음";
            HRMChamCongLichSu.SortOrder = result.List.Where(o => o.IsTangCa != true).ToList().Count;
            result.ListFilter.Add(HRMChamCongLichSu);

            result.ListChild = new List<HRMChamCongLichSu>();
            var ListCategoryHRMCaLamViecName = result.List.Select(o => o.CategoryHRMCaLamViecName).Distinct().ToList();
            foreach (var CategoryHRMCaLamViecName in ListCategoryHRMCaLamViecName)
            {
                var HRMChamCongLichSuSub = new HRMChamCongLichSu();
                HRMChamCongLichSuSub.CategoryHRMCaLamViecName = CategoryHRMCaLamViecName;
                HRMChamCongLichSuSub.SortOrder = result.List.Where(o => o.CategoryHRMCaLamViecName == CategoryHRMCaLamViecName).ToList().Count;
                result.ListChild.Add(HRMChamCongLichSuSub);
            }

            result.ListParent = new List<HRMChamCongLichSu>();
            var ListCategoryHRMPhongBanName = result.List.Select(o => o.CategoryHRMPhongBanName).Distinct().ToList();
            foreach (var CategoryHRMPhongBanName in ListCategoryHRMPhongBanName)
            {
                var HRMChamCongLichSuSub = new HRMChamCongLichSu();
                HRMChamCongLichSuSub.CategoryHRMCaLamViecName = CategoryHRMPhongBanName;
                HRMChamCongLichSuSub.SortOrder = result.List.Where(o => o.CategoryHRMPhongBanName == CategoryHRMPhongBanName).ToList().Count;
                result.ListParent.Add(HRMChamCongLichSuSub);
            }
            return result;
        }

        public virtual async Task<BaseResult<HRMChamCongLichSu>> GetByCompanyID_CategoryHRMPhongBanID_DateBegin_DateEnd_SearchStringToSummaryAsync(BaseParameter<HRMChamCongLichSu> BaseParameter)
        {
            var result = await GetByCompanyID_CategoryHRMPhongBanID_DateBegin_DateEnd_SearchStringToListAsync(BaseParameter);
            result.ListSummary = CreateSummaryRows(result.List ?? new List<HRMChamCongLichSu>());
            return result;
        }

        private static List<HRMChamCongLichSuSummary> CreateSummaryRows(List<HRMChamCongLichSu> list)
        {
            var rows = new List<HRMChamCongLichSuSummary>();
            var groups = list
                .Where(o => o.Date.HasValue && !string.IsNullOrWhiteSpace(o.MembershipCode))
                .GroupBy(o => new { Code = o.MembershipCode!.Trim(), Date = o.Date!.Value.Date })
                .OrderByDescending(o => o.Key.Date)
                .ThenBy(o => o.Key.Code);

            foreach (var group in groups)
            {
                var events = group.OrderBy(o => o.Date).ToList();
                var first = events[0];
                var row = new HRMChamCongLichSuSummary
                {
                    MembershipCode = first.MembershipCode,
                    MembershipName = first.MembershipName,
                    HasFingerprint = string.IsNullOrWhiteSpace(first.Barcode),
                    CategoryHRMPhongBanName = first.CategoryHRMPhongBanName,
                    CategoryHRMPhongBanNameAtCheckout = first.CategoryHRMPhongBanName,
                    Date = first.Date?.Date,
                    DayOfWeek = first.Date?.DayOfWeek.ToString(),
                    ShiftName = first.CategoryHRMCaLamViecName,
                    Symbol = "X",
                    SymbolPlus = "0",
                    CategoryHRMSuatAnName = first.CategoryHRMSuatAnName,
                    WorkdayPlus = 0,
                    HourPlus = 0,
                    LateMinutes = 0,
                    EarlyLeaveMinutes = 0,
                    Overtime01 = "0",
                    Overtime02 = "0",
                    Overtime03 = "0"
                };

                var times = events.Select(o => o.Date!.Value).ToList();
                row.CheckIn01 = FormatTime(times, 0);
                row.CheckOut01 = FormatTime(times, 1);
                row.CheckIn02 = FormatTime(times, 2);
                row.CheckOut02 = FormatTime(times, 3);
                row.CheckIn03 = FormatTime(times, 4);
                row.CheckOut03 = FormatTime(times, 5);

                for (var i = 0; i + 1 < times.Count; i += 2)
                {
                    row.Hour += (times[i + 1] - times[i]).TotalHours;
                }
                row.Workday = row.Hour > 0 ? 1 : 0;
                row.TotalHour = row.Hour;
                rows.Add(row);
            }
            return rows;
        }

        private static string? FormatTime(List<DateTime> times, int index)
        {
            return times.Count > index ? times[index].ToString("HH:mm") : null;
        }

        public virtual async Task<BaseResult<HRMChamCongLichSu>> GetByCompanyID_CategoryHRMPhongBanID_DateBegin_DateEnd_SearchStringToExcelAsync(BaseParameter<HRMChamCongLichSu> BaseParameter)
        {
            var result = new BaseResult<HRMChamCongLichSu>();
            result = await GetByCompanyID_CategoryHRMPhongBanID_DateBegin_DateEnd_SearchStringToListAsync(BaseParameter);
            if (result.List.Count > 0)
            {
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


        public async Task<BaseResult<HRMChamCongLichSu>> GetByDateBegin_DateEnd_SearchStringToListAsync(BaseParameter<HRMChamCongLichSu> BaseParameter)
        {
            var result = new BaseResult<HRMChamCongLichSu>();
            result.List = new List<HRMChamCongLichSu>();
            if (BaseParameter.DateBegin != null && BaseParameter.DateEnd != null && !string.IsNullOrEmpty(BaseParameter.SearchString))
            {
                if (!string.IsNullOrEmpty(BaseParameter.SearchString))
                {
                    BaseParameter.SearchString = BaseParameter.SearchString.Trim();
                    result.List = await GetByCondition(o => o.MembershipCode == BaseParameter.SearchString && o.Date != null && o.Date.Value.Date >= BaseParameter.DateBegin.Value.Date && o.Date.Value.Date <= BaseParameter.DateEnd.Value.Date && o.MembershipCode == BaseParameter.SearchString).ToListAsync();
                }
                else
                {
                    result.List = await GetByCondition(o => o.Date != null && o.Date.Value.Date >= BaseParameter.DateBegin.Value.Date && o.Date.Value.Date <= BaseParameter.DateEnd.Value.Date).ToListAsync();
                }
            }
            result.List = result.List.OrderByDescending(o => o.Date).ThenBy(o => o.MembershipCode).ToList();
            return result;
        }


        private void InitializationExcel(List<HRMChamCongLichSu> list, MemoryStream streamExport)
        {
            var Company = "DJG";

            using (var package = new ExcelPackage(streamExport))
            {
                var workSheet = package.Workbook.Worksheets.Add(Company);
                int row = 1;
                int column = 1;
                workSheet.Cells[row, column].Value = "Mã nhân viên";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Nhân viên";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Vân tay";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Phòng ban";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Chức vụ";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Ngày";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Thứ";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Vào 01";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Ra 01";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Vào 02";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Ra 02";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Vào 03";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Ra 03";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Công";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Giờ";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Công+";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Giờ+";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Vào trễ";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Ra sớm";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Tăng ca 01";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Tăng ca 02";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Tăng ca 03";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Tên ca";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Ký hiệu";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Ký hiệu +";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Tổng giờ";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Suất ăn";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Phòng ban (Giờ ra)";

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
                var ListMembershipCode = list.Select(o => o.MembershipCode).Distinct().ToList();
                var ListHRMChamCongLichSu = new List<HRMChamCongLichSu>();

                foreach (var MembershipCode in ListMembershipCode)
                {
                    var ListHRMChamCongLichSuMembershipCode = list.Where(o => o.MembershipCode == MembershipCode).OrderBy(o => o.Date).ToList();
                    if (ListHRMChamCongLichSuMembershipCode.Count > 0)
                    {
                        var ListDateBegin = ListHRMChamCongLichSuMembershipCode.Select(o => o.Date.Value.Date).Distinct().ToList();
                        foreach (var DateBegin in ListDateBegin)
                        {
                            var ListHRMChamCongLichSuDateBegin = list.Where(o => o.MembershipCode == MembershipCode && o.Date.Value.Date == DateBegin.Date).OrderBy(o => o.Date).ToList();
                            if (ListHRMChamCongLichSuDateBegin.Count > 0)
                            {
                                var HRMChamCongLichSu = new HRMChamCongLichSu();
                                HRMChamCongLichSu = ListHRMChamCongLichSuDateBegin[0];
                                ListHRMChamCongLichSu.Add(HRMChamCongLichSu);
                            }
                        }
                    }
                }

                foreach (HRMChamCongLichSu item in ListHRMChamCongLichSu)
                {
                    var ListHRMChamCongLichSuSub = list.Where(o => o.ID != item.ID && o.MembershipCode == item.MembershipCode && o.Date.Value.Date == item.Date.Value.Date).OrderBy(o => o.Date).ToList();
                    workSheet.Cells[row, 1].Value = item.MembershipCode;
                    workSheet.Cells[row, 2].Value = item.MembershipName;
                    workSheet.Cells[row, 3].Value = string.IsNullOrEmpty(item.Barcode);
                    workSheet.Cells[row, 4].Value = item.CategoryHRMPhongBanName;
                    workSheet.Cells[row, 5].Value = GlobalHelper.InitializationString;
                    double Hour = 0;
                    try
                    {
                        workSheet.Cells[row, 6].Value = item.Date.Value.ToString("dd/MM/yyyy");
                    }
                    catch (Exception ex)
                    {
                        string error = ex.Message;
                    }
                    workSheet.Cells[row, 7].Value = GlobalHelper.InitializationString;
                    try
                    {
                        workSheet.Cells[row, 8].Value = item.Date.Value.ToString("HH:mm");
                    }
                    catch (Exception ex)
                    {
                        string error = ex.Message;
                    }
                    try
                    {
                        workSheet.Cells[row, 9].Value = ListHRMChamCongLichSuSub[0].Date.Value.ToString("HH:mm");
                        TimeSpan duration = ListHRMChamCongLichSuSub[0].Date.Value - item.Date.Value;
                        Hour = duration.TotalHours;
                    }
                    catch (Exception ex)
                    {
                        string error = ex.Message;
                    }
                    try
                    {
                        workSheet.Cells[row, 10].Value = ListHRMChamCongLichSuSub[1].Date.Value.ToString("HH:mm");
                        TimeSpan duration = ListHRMChamCongLichSuSub[1].Date.Value - item.Date.Value;
                        Hour = duration.TotalHours;
                    }
                    catch (Exception ex)
                    {
                        string error = ex.Message;
                    }
                    try
                    {
                        workSheet.Cells[row, 11].Value = ListHRMChamCongLichSuSub[2].Date.Value.ToString("HH:mm");
                        TimeSpan duration = ListHRMChamCongLichSuSub[2].Date.Value - item.Date.Value;
                        Hour = duration.TotalHours;
                    }
                    catch (Exception ex)
                    {
                        string error = ex.Message;
                    }
                    try
                    {
                        workSheet.Cells[row, 12].Value = ListHRMChamCongLichSuSub[3].Date.Value.ToString("HH:mm");
                        TimeSpan duration = ListHRMChamCongLichSuSub[3].Date.Value - item.Date.Value;
                        Hour = duration.TotalHours;
                    }
                    catch (Exception ex)
                    {
                        string error = ex.Message;
                    }
                    try
                    {
                        workSheet.Cells[row, 13].Value = ListHRMChamCongLichSuSub[4].Date.Value.ToString("HH:mm");
                        TimeSpan duration = ListHRMChamCongLichSuSub[4].Date.Value - item.Date.Value;
                        Hour = duration.TotalHours;
                    }
                    catch (Exception ex)
                    {
                        string error = ex.Message;
                    }

                    workSheet.Cells[row, 14].Value = Hour;
                    workSheet.Cells[row, 15].Value = Hour;
                    workSheet.Cells[row, 16].Value = 0;
                    workSheet.Cells[row, 17].Value = 0;
                    workSheet.Cells[row, 18].Value = 0;
                    workSheet.Cells[row, 19].Value = 0;
                    workSheet.Cells[row, 20].Value = 0;
                    workSheet.Cells[row, 21].Value = 0;
                    workSheet.Cells[row, 22].Value = 0;
                    workSheet.Cells[row, 23].Value = "Ca 01";
                    workSheet.Cells[row, 24].Value = "X";
                    workSheet.Cells[row, 25].Value = 0;
                    workSheet.Cells[row, 26].Value = 0;
                    workSheet.Cells[row, 27].Value = item.CategoryHRMSuatAnName;
                    workSheet.Cells[row, 28].Value = item.CategoryHRMPhongBanName;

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
        public virtual async Task<ZKTecoBatchSyncResult> SyncZKTecoLogsAsync(List<HRMChamCongLichSu> items)
        {
            var result = new ZKTecoBatchSyncResult();
            if (items == null || items.Count == 0)
                return result;

            var uniqueItems = items
                .Where(o => !string.IsNullOrWhiteSpace(o.MembershipCode) && o.Date.HasValue)
                .GroupBy(o => new
                {
                    Code = o.MembershipCode!.Trim(),
                    Date = o.Date.Value,
                    CompanyID = o.CompanyID
                })
                .Select(o => o.First())
                .ToList();

            result.Skipped = items.Count - uniqueItems.Count;
            if (uniqueItems.Count == 0)
                return result;

            // Máy DJM trả về mã chấm công (Membership.TimeKeepingCode),
            // còn máy DJG trả về mã nhân viên (Membership.UserName).
            // Chuẩn hóa log về MembershipCode = UserName trước khi lưu.
            var djmMembershipByTimeKeepingCode = await _MembershipRepository
                .GetByCondition(o => o.CompanyID == 17 && o.TimeKeepingCode.HasValue)
                .ToListAsync();
            var djmMembershipMap = djmMembershipByTimeKeepingCode
                .GroupBy(o => o.TimeKeepingCode!.Value)
                .ToDictionary(o => o.Key, o => o.First());

            foreach (var item in uniqueItems.Where(o => o.CompanyID == 17))
            {
                if (int.TryParse(item.MembershipCode?.Trim(), out var timeKeepingCode)
                    && djmMembershipMap.TryGetValue(timeKeepingCode, out var membership))
                {
                    item.MembershipCode = membership.UserName?.Trim();
                    item.MembershipName = membership.Name;
                }
            }

            uniqueItems = uniqueItems
                .Where(o => !string.IsNullOrWhiteSpace(o.MembershipCode))
                .ToList();

            var rawItems = items
                .Where(o => !string.IsNullOrWhiteSpace(o.MembershipCode) && o.Date.HasValue)
                .Select(o =>
                {
                    var code = o.MembershipCode?.Trim();
                    var name = o.Name;
                    if (o.CompanyID == 17
                        && int.TryParse(code, out var timeKeepingCode)
                        && djmMembershipMap.TryGetValue(timeKeepingCode, out var membership))
                    {
                        code = membership.UserName?.Trim();
                        name = membership.Name;
                    }

                    return new HRMChamCongLichSu
                    {
                        MembershipCode = code,
                        Date = o.Date,
                        Name = name,
                        CompanyID = o.CompanyID,
                        CompanyName = o.CompanyName
                    };
                })
                .Where(o => !string.IsNullOrWhiteSpace(o.MembershipCode))
                .ToList();
            var syncDates = rawItems
                .Select(o => o.Date!.Value.Date)
                .Distinct()
                .ToList();

            await SaveZKTecoRawDataAsync(syncDates, rawItems);

            var begin = uniqueItems.Min(o => o.Date!.Value);
            var end = uniqueItems.Max(o => o.Date!.Value);
            var codes = uniqueItems.Select(o => o.MembershipCode!.Trim()).Distinct().ToList();

            var companyIds = uniqueItems
                .Where(o => o.CompanyID.HasValue)
                .Select(o => o.CompanyID!.Value)
                .Distinct()
                .ToList();
            var existing = await GetByCondition(o => o.Date >= begin && o.Date <= end &&
                o.MembershipCode != null && codes.Contains(o.MembershipCode)
                && (!companyIds.Any() || (o.CompanyID.HasValue && companyIds.Contains(o.CompanyID.Value)))).ToListAsync();
            var existingByKey = existing
                .Where(o => o.Date.HasValue && !string.IsNullOrWhiteSpace(o.MembershipCode))
                .GroupBy(o => new
                {
                    Code = o.MembershipCode!.Trim(),
                    Date = o.Date!.Value,
                    CompanyID = o.CompanyID
                })
                .ToDictionary(o => o.Key, o => o.First());

            var toAdd = new List<HRMChamCongLichSu>();
            var toUpdate = new List<HRMChamCongLichSu>();
            foreach (var item in uniqueItems)
            {
                var key = new
                {
                    Code = item.MembershipCode!.Trim(),
                    Date = item.Date!.Value,
                    CompanyID = item.CompanyID
                };
                if (!existingByKey.TryGetValue(key, out var oldItem))
                {
                    item.MembershipCode = key.Code;
                    InitializationSave(item);
                    toAdd.Add(item);
                    continue;
                }

                var membership = await _MembershipRepository
                    .GetByCondition(o => o.UserName == key.Code
                        && (!key.CompanyID.HasValue || o.CompanyID == key.CompanyID.Value))
                    .FirstOrDefaultAsync();

                var categoryHRMPhongBanID = membership?.CategoryHRMPhongBanID;
                var categoryHRMPhongBanName = membership?.CategoryHRMPhongBanName;
                if (categoryHRMPhongBanID > 0)
                {
                    var categoryHRMPhongBan = _CategoryHRMPhongBanRepository.GetByID(categoryHRMPhongBanID.Value);
                    if (categoryHRMPhongBan != null && categoryHRMPhongBan.ID > 0)
                    {
                        categoryHRMPhongBanName = categoryHRMPhongBan.Name;
                    }
                }

                var isUpdated = false;
                if (string.IsNullOrEmpty(oldItem.Name))
                {
                    oldItem.Name = item.Name;
                    isUpdated = true;
                }
                if (oldItem.CategoryHRMPhongBanID != categoryHRMPhongBanID)
                {
                    oldItem.CategoryHRMPhongBanID = categoryHRMPhongBanID;
                    isUpdated = true;
                }
                if (oldItem.CategoryHRMPhongBanName != categoryHRMPhongBanName)
                {
                    oldItem.CategoryHRMPhongBanName = categoryHRMPhongBanName;
                    isUpdated = true;
                }

                if (isUpdated)
                {
                    toUpdate.Add(oldItem);
                }
                else
                {
                    result.Skipped++;
                }
            }

            const int batchSize = 500;
            foreach (var batch in toAdd.Chunk(batchSize))
            {
                await _HRMChamCongLichSuRepository.AddRangeAsync(batch.ToList());
                result.Inserted += batch.Length;
            }

            foreach (var batch in toUpdate.Chunk(batchSize))
            {
                await _HRMChamCongLichSuRepository.UpdateRangeAsync(batch.ToList());
                result.Updated += batch.Length;
            }

            return result;
        }

        private async Task SaveZKTecoRawDataAsync(
            List<DateTime> syncDates,
            List<HRMChamCongLichSu> rawItems)
        {
            var folderPath = Path.Combine(_WebHostEnvironment.WebRootPath, nameof(HRMChamCongLichSu));
            Directory.CreateDirectory(folderPath);

            foreach (var syncDate in syncDates)
            {
                var filePath = GetZKTecoJsonFilePath(folderPath, syncDate);
                var existingItems = await ReadZKTecoJsonFileAsync(filePath);
                var nextDate = syncDate.AddDays(1);
                var newItems = rawItems
                    .Where(o => o.Date >= syncDate && o.Date < nextDate)
                    .ToList();
                var items = existingItems
                    .Concat(newItems)
                    .GroupBy(o => new { Code = o.MembershipCode, o.Date })
                    .Select(o => o.First())
                    .ToList();
                await WriteZKTecoJsonFileAsync(filePath, items);
            }
        }


        private static string GetZKTecoJsonFilePath(string folderPath, DateTime syncDate)
        {
            return Path.Combine(
                folderPath,
                $"{nameof(HRMChamCongLichSu)}_{syncDate:yyyyMMdd}.json");
        }

        private static async Task<List<HRMChamCongLichSu>> ReadZKTecoJsonFileAsync(string filePath)
        {
            if (!File.Exists(filePath))
                return new List<HRMChamCongLichSu>();

            var json = await File.ReadAllTextAsync(filePath, Encoding.UTF8);
            return JsonConvert.DeserializeObject<List<HRMChamCongLichSu>>(json)
                ?? new List<HRMChamCongLichSu>();
        }

        private static async Task WriteZKTecoJsonFileAsync(
            string filePath,
            List<HRMChamCongLichSu> items)
        {
            var json = JsonConvert.SerializeObject(items);
            await File.WriteAllTextAsync(filePath, json, Encoding.UTF8);
        }


    }
}

