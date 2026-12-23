namespace Service.Implement
{
    public class HRMChamCongNhatKyService : BaseService<HRMChamCongNhatKy, IHRMChamCongNhatKyRepository>
    , IHRMChamCongNhatKyService
    {
        private readonly IHRMChamCongNhatKyRepository _HRMChamCongNhatKyRepository;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        private readonly IMembershipRepository _MembershipRepository;
        private readonly IHRMChamCongBarcodeRepository _HRMChamCongBarcodeRepository;
        private readonly ICategoryHRMSuatAnRepository _CategoryHRMSuatAnRepository;
        private readonly ICategoryDepartmentRepository _CategoryDepartmentRepository;
        private readonly ICategoryProcessRepository _CategoryProcessRepository;
        private readonly ICategoryHRMCaLamViecRepository _CategoryHRMCaLamViecRepository;
        public HRMChamCongNhatKyService(IHRMChamCongNhatKyRepository HRMChamCongNhatKyRepository
            , IWebHostEnvironment webHostEnvironment
            , IMembershipRepository membershipRepository
            , IHRMChamCongBarcodeRepository HRMChamCongBarcodeRepository
            , ICategoryHRMSuatAnRepository CategoryHRMSuatAnRepository
            , ICategoryDepartmentRepository categoryDepartmentRepository
            , ICategoryProcessRepository categoryProcessRepository
            , ICategoryHRMCaLamViecRepository categoryHRMCaLamViecRepository

            ) : base(HRMChamCongNhatKyRepository)
        {
            _HRMChamCongNhatKyRepository = HRMChamCongNhatKyRepository;
            _WebHostEnvironment = webHostEnvironment;
            _MembershipRepository = membershipRepository;
            _HRMChamCongBarcodeRepository = HRMChamCongBarcodeRepository;
            _CategoryHRMSuatAnRepository = CategoryHRMSuatAnRepository;
            _CategoryDepartmentRepository = categoryDepartmentRepository;
            _CategoryProcessRepository = categoryProcessRepository;
            _CategoryHRMCaLamViecRepository = categoryHRMCaLamViecRepository;
        }
        public virtual void InitializationCategoryHRMCaLamViec(HRMChamCongNhatKy model)
        {

            if (model.CategoryDepartmentIDBegin == 14 || model.CategoryDepartmentIDBegin == 194)
            {
                model.CategoryHRMCaLamViecID = 15;
            }
            else
            {
                model.CategoryHRMCaLamViecID = model.CategoryHRMCaLamViecID ?? 16;
            }
            if (model.CategoryHRMCaLamViecID > 0)
            {
                var CategoryHRMCaLamViec = _CategoryHRMCaLamViecRepository.GetByID(model.CategoryHRMCaLamViecID.Value);
                model.CategoryHRMCaLamViecName = CategoryHRMCaLamViec.Name;
                model.IsSync = CategoryHRMCaLamViec.IsSync;
            }
        }
        public override void InitializationSave(HRMChamCongNhatKy model)
        {
            model.DateBegin = model.DateBegin ?? GlobalHelper.InitializationDateTime;
            model.FileNameEnd = GlobalHelper.InitializationString;
            model.FileNameBegin = GlobalHelper.InitializationString;
            if (model.ID > 0)
            {
                model.DateEnd = model.DateEnd ?? GlobalHelper.InitializationDateTime;
                model.FileNameEnd = model.FileName;
            }
            else
            {
                model.FileNameBegin = model.FileName;
            }
            if (model.CategoryDepartmentIDBegin > 0)
            {
                var CategoryDepartment = _CategoryDepartmentRepository.GetByID(model.CategoryDepartmentIDBegin.Value);
                model.CategoryDepartmentNameBegin = CategoryDepartment.Name;
                model.CompanyID = model.CompanyID ?? CategoryDepartment.CompanyID;
            }
            if (model.CategoryDepartmentIDEnd > 0)
            {
                var CategoryDepartment = _CategoryDepartmentRepository.GetByID(model.CategoryDepartmentIDEnd.Value);
                model.CategoryDepartmentNameEnd = CategoryDepartment.Name;
            }
            if (string.IsNullOrEmpty(model.MembershipCode))
            {
                var Code = GlobalHelper.InitializationDateTime.ToString("yyMMdd");
                var Membership = _MembershipRepository.GetByCondition(o => o.CompanyID == model.CompanyID && !string.IsNullOrEmpty(o.UserName) && o.UserName.Contains(Code)).OrderByDescending(o => o.UserName).FirstOrDefault();
                if (Membership == null)
                {
                    Code = Code + "01";
                }
                else
                {
                    if (!string.IsNullOrEmpty(Membership.UserName))
                    {
                        Membership.UserName = Membership.UserName.Trim();
                        Membership.UserName = Membership.UserName.Replace("M", GlobalHelper.InitializationString);
                        try
                        {
                            int Number = int.Parse(Membership.UserName) + 1;
                            Code = Number.ToString();
                        }
                        catch (Exception ex)
                        {
                            string msg = ex.Message;
                        }
                    }
                }
                if (model.CompanyID == 17)
                {
                    Code = "M" + Code;
                }
                model.MembershipCode = Code;
            }
            if (!string.IsNullOrEmpty(model.MembershipCode))
            {
                var Membership = _MembershipRepository.GetByCondition(o => o.UserName == model.MembershipCode).FirstOrDefault();
                if (Membership == null)
                {
                    Membership = _MembershipRepository.GetByCondition(o => o.CCCD == model.MembershipCCCD).FirstOrDefault();
                }
                if (Membership == null)
                {
                    Membership = _MembershipRepository.GetByCondition(o => o.Phone == model.MembershipCode).FirstOrDefault();
                }
                if (Membership == null)
                {
                    Membership = new Membership();
                    Membership.CompanyID = model.CompanyID;
                    Membership.UserName = model.MembershipCode;
                    Membership.Name = model.MembershipName;
                    Membership.Phone = model.MembershipPhone;
                    Membership.CCCD = model.MembershipCCCD;
                    Membership.Active = true;
                    _MembershipRepository.Add(Membership);
                }
                if (Membership.ID > 0)
                {
                    if (!string.IsNullOrEmpty(model.FileName))
                    {
                        Membership.FileName = Membership.FileName ?? model.FileName;
                        _MembershipRepository.Update(Membership);
                    }
                }
                model.MembershipID = Membership.ID;
                model.MembershipName = Membership.Name;
                model.MembershipFileName = Membership.FileName;
            }

        }
        public override void Initialization(HRMChamCongNhatKy model)
        {
            model.CategoryHRMSuatAnID = model.CategoryHRMSuatAnID ?? 25;
            var CategoryHRMSuatAn = _CategoryHRMSuatAnRepository.GetByID(model.CategoryHRMSuatAnID.Value);
            model.CategoryHRMSuatAnName = CategoryHRMSuatAn.Name;

            long? CategoryProcessID = 0;
            model.CategoryDepartmentIDBegin = model.CategoryDepartmentIDBegin ?? 14;
            var CategoryDepartmentBegin = _CategoryDepartmentRepository.GetByID(model.CategoryDepartmentIDBegin.Value);
            if (CategoryDepartmentBegin.ParentID == 26 || CategoryDepartmentBegin.ParentID == 196)
            {
                model.IsFA = true;
                CategoryProcessID = 14;
            }

            model.CategoryProcessID = model.CategoryProcessID ?? CategoryProcessID;
            if (model.CategoryProcessID > 0)
            {
                var CategoryProcess = _CategoryProcessRepository.GetByID(model.CategoryProcessID.Value);
                model.CategoryProcessName = CategoryProcess.Name;
            }
        }
        public override HRMChamCongNhatKy SetModelByModelCheck(HRMChamCongNhatKy Model, HRMChamCongNhatKy ModelCheck)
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
                    Model.CategoryDepartmentIDBegin = Model.CategoryDepartmentIDBegin ?? ModelCheck.CategoryDepartmentIDBegin;
                    Model.CategoryDepartmentNameBegin = Model.CategoryDepartmentNameBegin ?? ModelCheck.CategoryDepartmentNameBegin;
                    Model.CategoryDepartmentIDEnd = Model.CategoryDepartmentIDEnd ?? ModelCheck.CategoryDepartmentIDEnd;
                    Model.CategoryDepartmentNameEnd = Model.CategoryDepartmentNameEnd ?? ModelCheck.CategoryDepartmentNameEnd;
                    Model.DateBegin = Model.DateBegin ?? ModelCheck.DateBegin;
                    Model.DateEnd = Model.DateEnd ?? ModelCheck.DateEnd;
                    Model.FileName = Model.FileName ?? ModelCheck.FileName;
                    Model.FileNameBegin = Model.FileNameBegin ?? ModelCheck.FileNameBegin;
                    Model.FileNameEnd = Model.FileNameEnd ?? ModelCheck.FileNameEnd;
                    Model.MembershipID = Model.MembershipID ?? ModelCheck.MembershipID;
                    Model.MembershipCode = Model.MembershipCode ?? ModelCheck.MembershipCode;
                    Model.MembershipName = Model.MembershipName ?? ModelCheck.MembershipName;
                    Model.MembershipPhone = Model.MembershipPhone ?? ModelCheck.MembershipPhone;
                    Model.MembershipCCCD = Model.MembershipCCCD ?? ModelCheck.MembershipCCCD;
                    Model.CategoryHRMSuatAnID = Model.CategoryHRMSuatAnID ?? ModelCheck.CategoryHRMSuatAnID;
                    Model.CategoryProcessID = Model.CategoryProcessID ?? ModelCheck.CategoryProcessID;
                    Model.CategoryHRMCaLamViecID = Model.CategoryHRMCaLamViecID ?? ModelCheck.CategoryHRMCaLamViecID;
                    Model.IsFA = Model.IsFA ?? ModelCheck.IsFA;
                }
            }
            return Model;
        }
        public virtual async Task<BaseResult<HRMChamCongNhatKy>> Save202605Async(BaseParameter<HRMChamCongNhatKy> BaseParameter)
        {
            var result = new BaseResult<HRMChamCongNhatKy>();
            result.IsCheck = false;
            if (BaseParameter != null && BaseParameter.BaseModel != null && !string.IsNullOrEmpty(BaseParameter.BaseModel.MembershipCode))
            {
                BaseParameter.BaseModel.MembershipCode = BaseParameter.BaseModel.MembershipCode.Trim();
                if (BaseParameter.BaseModel.MembershipCode.Length > 8)
                {
                    BaseParameter.BaseModel.MembershipCode = BaseParameter.BaseModel.MembershipCode.Substring(0, 8);
                }
                var ModelCheck = await GetByCondition(o => o.Active == true && o.MembershipCode == BaseParameter.BaseModel.MembershipCode && o.DateBegin != null && BaseParameter.BaseModel.DateBegin != null && o.DateBegin.Value.Date == BaseParameter.BaseModel.DateBegin.Value.Date && o.DateEnd == null).OrderByDescending(o => o.ID).FirstOrDefaultAsync();
                SetModelByModelCheck(BaseParameter.BaseModel, ModelCheck);
                if (BaseParameter.BaseModel.ID > 0)
                {
                    BaseParameter.BaseModel.CategoryDepartmentIDEnd = BaseParameter.CategoryDepartmentID;
                }
                if (BaseParameter.BaseModel.CategoryDepartmentIDBegin == null)
                {
                    BaseParameter.BaseModel.CategoryDepartmentIDBegin = BaseParameter.CategoryDepartmentID;
                }
                InitializationSave(BaseParameter.BaseModel);
                if (BaseParameter.BaseModel.DateBegin != null && BaseParameter.BaseModel.DateEnd != null)
                {
                    TimeSpan difference = BaseParameter.BaseModel.DateEnd.Value - BaseParameter.BaseModel.DateBegin.Value;
                    BaseParameter.BaseModel.Hour = (int)difference.TotalHours;
                    BaseParameter.BaseModel.Minute = difference.Minutes;
                    BaseParameter.BaseModel.Second = difference.Seconds;
                }
                InitializationCategoryHRMCaLamViec(BaseParameter.BaseModel);
                if (BaseParameter.BaseModel.ID > 0)
                {
                    result = await UpdateAsync(BaseParameter);
                }
                else
                {
                    result = await AddAsync(BaseParameter);
                }
                if (BaseParameter.BaseModel.ID > 0)
                {
                    result.IsCheck = true;
                    await SyncAsync(BaseParameter);
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<HRMChamCongNhatKy>> Save2026Async(BaseParameter<HRMChamCongNhatKy> BaseParameter)
        {
            var result = new BaseResult<HRMChamCongNhatKy>();
            InitializationSave(BaseParameter.BaseModel);
            //var ModelCheck = await GetByCondition(o => o.Active == true && o.MembershipCode == BaseParameter.BaseModel.MembershipCode && o.DateBegin != null && BaseParameter.BaseModel.DateBegin != null && o.DateBegin.Value.Date == BaseParameter.BaseModel.DateBegin.Value.Date).OrderByDescending(o => o.ID).FirstOrDefaultAsync();
            //SetModelByModelCheck(BaseParameter.BaseModel, ModelCheck);
            var Date = GlobalHelper.InitializationString;
            var Time = GlobalHelper.InitializationString;
            if (!string.IsNullOrEmpty(BaseParameter.BaseModel.LongitudeBegin))
            {
                try
                {
                    Date = BaseParameter.BaseModel.LongitudeBegin.Split(' ')[0];
                    Time = BaseParameter.BaseModel.LongitudeBegin.Split(' ')[1];
                    if (Date.Contains(":"))
                    {
                        Date = BaseParameter.BaseModel.LongitudeBegin.Split(' ')[1];
                        Time = BaseParameter.BaseModel.LongitudeBegin.Split(' ')[0];
                    }

                    BaseParameter.BaseModel.DateBegin = GlobalHelper.CovertStringToDateTime(Date);
                    BaseParameter.BaseModel.LongitudeBegin = BaseParameter.BaseModel.DateBegin.Value.ToString("MM/dd/yyyy") + " " + Time;
                    BaseParameter.BaseModel.DateBegin = DateTime.Parse(BaseParameter.BaseModel.LongitudeBegin);
                    BaseParameter.BaseModel.LongitudeBegin = GlobalHelper.InitializationString;
                }
                catch (Exception ex)
                {
                    string msg = ex.Message;
                }

            }
            if (!string.IsNullOrEmpty(BaseParameter.BaseModel.LatitudeBegin))
            {
                try
                {
                    Date = BaseParameter.BaseModel.LatitudeBegin.Split(' ')[0];
                    Time = BaseParameter.BaseModel.LatitudeBegin.Split(' ')[1];
                    if (Date.Contains(":"))
                    {
                        Date = BaseParameter.BaseModel.LatitudeBegin.Split(' ')[1];
                        Time = BaseParameter.BaseModel.LatitudeBegin.Split(' ')[0];
                    }

                    BaseParameter.BaseModel.DateEnd = GlobalHelper.CovertStringToDateTime(Date);
                    BaseParameter.BaseModel.LatitudeBegin = BaseParameter.BaseModel.DateEnd.Value.ToString("MM/dd/yyyy") + " " + Time;
                    BaseParameter.BaseModel.DateEnd = DateTime.Parse(BaseParameter.BaseModel.LatitudeBegin);
                    BaseParameter.BaseModel.LatitudeBegin = GlobalHelper.InitializationString;
                }
                catch (Exception ex)
                {
                    string msg = ex.Message;
                }
            }
            if (BaseParameter.BaseModel.DateBegin != null && BaseParameter.BaseModel.DateEnd != null)
            {
                TimeSpan difference = BaseParameter.BaseModel.DateEnd.Value - BaseParameter.BaseModel.DateBegin.Value;
                BaseParameter.BaseModel.Hour = (int)difference.TotalHours;
                BaseParameter.BaseModel.Minute = difference.Minutes;
                BaseParameter.BaseModel.Second = difference.Seconds;
            }
            InitializationCategoryHRMCaLamViec(BaseParameter.BaseModel);
            if (BaseParameter.BaseModel.ID > 0)
            {
                result = await UpdateAsync(BaseParameter);
            }
            else
            {
                result = await AddAsync(BaseParameter);
            }
            if (BaseParameter.BaseModel.ID > 0)
            {
                await SyncAsync(BaseParameter);
            }
            return result;
        }
        public override async Task<BaseResult<HRMChamCongNhatKy>> SaveAsync(BaseParameter<HRMChamCongNhatKy> BaseParameter)
        {
            var result = new BaseResult<HRMChamCongNhatKy>();
            BaseParameter.BaseModel = new HRMChamCongNhatKy();
            long? CompanyID = 16;
            var HRMChamCongBarcode = new HRMChamCongBarcode();
            //if (!string.IsNullOrEmpty(BaseParameter.SearchString))
            //{
            //    BaseParameter.SearchString = BaseParameter.SearchString.Trim();
            //    HRMChamCongBarcode = await _HRMChamCongBarcodeRepository.GetByCondition(o => o.Active == true && o.Code == BaseParameter.SearchString).FirstOrDefaultAsync();
            //    if (HRMChamCongBarcode != null && HRMChamCongBarcode.ID > 0)
            //    {
            //        CompanyID = HRMChamCongBarcode.CompanyID;
            //    }
            //}
            if (string.IsNullOrEmpty(BaseParameter.UserName))
            {
                if (!string.IsNullOrEmpty(BaseParameter.CCCD))
                {
                    var Membership = await _MembershipRepository.GetByCondition(o => o.CCCD == BaseParameter.CCCD).FirstOrDefaultAsync();
                    if (Membership != null && Membership.ID > 0)
                    {
                        BaseParameter.UserName = Membership.UserName;
                    }
                }
            }
            if (string.IsNullOrEmpty(BaseParameter.UserName))
            {
                if (!string.IsNullOrEmpty(BaseParameter.Phone))
                {
                    var Membership = await _MembershipRepository.GetByCondition(o => o.Phone == BaseParameter.Phone).FirstOrDefaultAsync();
                    if (Membership != null && Membership.ID > 0)
                    {
                        BaseParameter.UserName = Membership.UserName;
                    }
                }
            }
            if (string.IsNullOrEmpty(BaseParameter.UserName))
            {
                var Code = GlobalHelper.InitializationDateTime.ToString("yyMMdd");
                var Membership = await _MembershipRepository.GetByCondition(o => o.CompanyID == CompanyID && !string.IsNullOrEmpty(o.UserName) && o.UserName.Contains(Code)).OrderByDescending(o => o.UserName).FirstOrDefaultAsync();
                if (Membership == null)
                {
                    Code = Code + "01";
                }
                else
                {
                    if (!string.IsNullOrEmpty(Membership.UserName))
                    {
                        Membership.UserName = Membership.UserName.Trim();
                        Membership.UserName = Membership.UserName.Replace("M", GlobalHelper.InitializationString);
                        try
                        {
                            int Number = int.Parse(Membership.UserName) + 1;
                            Code = Number.ToString();
                        }
                        catch (Exception ex)
                        {
                            string msg = ex.Message;
                        }
                    }
                }
                if (CompanyID == 17)
                {
                    Code = "M" + Code;
                }
                BaseParameter.UserName = Code;
            }
            if (!string.IsNullOrEmpty(BaseParameter.UserName) && !string.IsNullOrEmpty(BaseParameter.SearchString))
            {
                BaseParameter.UserName = BaseParameter.UserName.Trim();
                BaseParameter.SearchString = BaseParameter.SearchString.Trim();
                var Now = GlobalHelper.InitializationDateTime;
                result.IsCheck = true;
                var Membership = await _MembershipRepository.GetByCondition(o => o.UserName == BaseParameter.UserName).FirstOrDefaultAsync();
                if (Membership == null)
                {
                    if (!string.IsNullOrEmpty(BaseParameter.CCCD))
                    {
                        Membership = await _MembershipRepository.GetByCondition(o => o.CCCD == BaseParameter.CCCD).FirstOrDefaultAsync();
                    }
                }
                if (Membership == null)
                {
                    if (!string.IsNullOrEmpty(BaseParameter.Phone))
                    {
                        Membership = await _MembershipRepository.GetByCondition(o => o.Phone == BaseParameter.Phone).FirstOrDefaultAsync();
                    }
                }
                if (Membership == null)
                {
                    Membership = new Membership();
                    Membership.CompanyID = CompanyID;
                    Membership.UserName = BaseParameter.UserName;
                    Membership.CCCD = BaseParameter.CCCD;
                    Membership.Phone = BaseParameter.Phone;
                    Membership.Name = BaseParameter.Name;
                    Membership.Active = true;
                    await _MembershipRepository.AddAsync(Membership);
                }

                //var ModelCheck = await GetByCondition(o => o.Description == BaseParameter.SearchString || o.Display == BaseParameter.SearchString).FirstOrDefaultAsync();
                //if (ModelCheck != null && ModelCheck.ID > 0)
                //{
                //    result.IsCheck = false;
                //    result.Message = "Mã quét đã được sử dụng";
                //}
                //if (result.IsCheck == true)
                //{
                //    BaseParameter.BaseModel = await GetByCondition(o => o.Active == true && o.Name == BaseParameter.UserName && o.UpdateDate != null && o.UpdateDate.Value.Date == Now.Date).OrderByDescending(o => o.ID).FirstOrDefaultAsync();
                //    if (BaseParameter.BaseModel != null && BaseParameter.BaseModel.ID > 0)
                //    {
                //        if (BaseParameter.BaseModel.UpdateDate != null)
                //        {
                //            var DateEnd = GlobalHelper.InitializationDateTime;
                //            TimeSpan difference = DateEnd - BaseParameter.BaseModel.UpdateDate.Value;
                //            int Hour = (int)difference.TotalHours;
                //            int Minute = difference.Minutes;
                //            int Second = difference.Seconds;
                //            if (Hour == 0 && Minute < 30)
                //            {
                //                result.IsCheck = false;
                //                result.Message = "Chấm công dưới 30 phút";
                //            }
                //        }
                //    }
                //}
                if (result.IsCheck == true)
                {
                    BaseParameter.BaseModel = await GetByCondition(o => o.Active == true && o.Name == BaseParameter.UserName && o.DateBegin != null && o.DateBegin.Value.Date == Now.Date && o.DateEnd == null).FirstOrDefaultAsync();
                    if (BaseParameter.BaseModel == null)
                    {
                        BaseParameter.BaseModel = await GetByCondition(o => o.Active == true && o.Name == BaseParameter.UserName && o.DateBegin != null && o.DateBegin.Value.Date == Now.AddDays(-1).Date && o.DateEnd == null).FirstOrDefaultAsync();
                    }
                    if (BaseParameter.BaseModel == null)
                    {
                        BaseParameter.BaseModel = new HRMChamCongNhatKy();
                    }
                    BaseParameter.BaseModel.CompanyID = CompanyID;
                    BaseParameter.BaseModel.Active = BaseParameter.BaseModel.Active ?? true;
                    BaseParameter.BaseModel.Code = BaseParameter.BaseModel.Code ?? BaseParameter.Code;
                    BaseParameter.BaseModel.Name = BaseParameter.UserName;
                    BaseParameter.BaseModel.MembershipID = Membership.ID;
                    BaseParameter.BaseModel.MembershipCode = Membership.UserName;
                    BaseParameter.BaseModel.MembershipName = Membership.Name;

                    if (string.IsNullOrEmpty(Membership.FileName))
                    {
                        if (!string.IsNullOrEmpty(BaseParameter.SearchStringFilter))
                        {
                            Membership.FileName = BaseParameter.SearchStringFilter;
                            await _MembershipRepository.UpdateAsync(Membership);
                        }
                    }
                    InitializationCategoryHRMCaLamViec(BaseParameter.BaseModel);
                    if (BaseParameter.BaseModel.ID > 0)
                    {
                        var DateEnd = GlobalHelper.InitializationDateTime;
                        if (BaseParameter.BaseModel.DateBegin == null)
                        {
                            BaseParameter.BaseModel.DateBegin = DateEnd;
                        }
                        TimeSpan difference = DateEnd - BaseParameter.BaseModel.DateBegin.Value;
                        int Hour = (int)difference.TotalHours;
                        int Minute = difference.Minutes;
                        int Second = difference.Seconds;
                        if (Hour == 0 && Minute < 30)
                        {
                            result.IsCheck = false;
                            result.Message = "Chấm công dưới 30 phút";
                        }
                        if (result.IsCheck == true)
                        {
                            BaseParameter.BaseModel.DateEnd = GlobalHelper.InitializationDateTime;
                            if (BaseParameter.BaseModel.DateBegin == null)
                            {
                                BaseParameter.BaseModel.DateBegin = BaseParameter.BaseModel.DateEnd;
                            }
                            difference = BaseParameter.BaseModel.DateEnd.Value - BaseParameter.BaseModel.DateBegin.Value;
                            BaseParameter.BaseModel.Hour = (int)difference.TotalHours;
                            BaseParameter.BaseModel.Minute = difference.Minutes;
                            BaseParameter.BaseModel.Second = difference.Seconds;
                            BaseParameter.BaseModel.FileNameEnd = BaseParameter.SearchStringFilter;
                            BaseParameter.BaseModel.Display = BaseParameter.SearchString;
                            BaseParameter.BaseModel.LongitudeEnd = BaseParameter.Longitude;
                            BaseParameter.BaseModel.LatitudeEnd = BaseParameter.Latitude;

                            if (HRMChamCongBarcode != null && HRMChamCongBarcode.ID > 0)
                            {
                                BaseParameter.BaseModel.CategoryDepartmentIDEnd = HRMChamCongBarcode.CategoryDepartmentID;
                                BaseParameter.BaseModel.CategoryDepartmentNameEnd = HRMChamCongBarcode.CategoryDepartmentName;
                            }
                            result = await UpdateAsync(BaseParameter);
                            result.IsCheck = true;
                        }
                    }
                    else
                    {
                        BaseParameter.BaseModel.FileNameBegin = BaseParameter.SearchStringFilter;
                        BaseParameter.BaseModel.MembershipFileName = Membership.FileName;
                        BaseParameter.BaseModel.DateBegin = GlobalHelper.InitializationDateTime;
                        BaseParameter.BaseModel.Description = BaseParameter.SearchString;
                        BaseParameter.BaseModel.LongitudeBegin = BaseParameter.Longitude;
                        BaseParameter.BaseModel.LatitudeBegin = BaseParameter.Latitude;
                        if (HRMChamCongBarcode != null && HRMChamCongBarcode.ID > 0)
                        {
                            BaseParameter.BaseModel.CategoryDepartmentIDBegin = HRMChamCongBarcode.CategoryDepartmentID;
                            BaseParameter.BaseModel.CategoryDepartmentNameBegin = HRMChamCongBarcode.CategoryDepartmentName;
                        }
                        result = await AddAsync(BaseParameter);
                        result.IsCheck = true;
                    }
                    if (BaseParameter.BaseModel.ID > 0)
                    {
                        await SyncAsync(BaseParameter);
                    }
                }
            }
            return result;
        }       
        public virtual async Task<BaseResult<HRMChamCongNhatKy>> SyncAsync(BaseParameter<HRMChamCongNhatKy> BaseParameter)
        {
            var result = new BaseResult<HRMChamCongNhatKy>();
            await SyncFileNameAsync(BaseParameter);
            await SyncMembershipAsync(BaseParameter);
            return result;
        }
        public virtual async Task<BaseResult<HRMChamCongNhatKy>> SyncMembershipAsync(BaseParameter<HRMChamCongNhatKy> BaseParameter)
        {
            var result = new BaseResult<HRMChamCongNhatKy>();
            if (BaseParameter.BaseModel != null)
            {
                if (BaseParameter.BaseModel.ID > 0)
                {
                    if (BaseParameter.BaseModel.MembershipID > 0)
                    {
                        var Membership = await _MembershipRepository.GetByIDAsync(BaseParameter.BaseModel.MembershipID.Value);
                        if (Membership != null && Membership.ID > 0)
                        {
                            if (Membership.CategoryDepartmentID == 191 || Membership.CategoryDepartmentID == 198)
                            {
                            }
                            else
                            {
                                Membership.CategoryDepartmentID = BaseParameter.BaseModel.CategoryDepartmentIDBegin;
                                Membership.CategoryDepartmentName = BaseParameter.BaseModel.CategoryDepartmentNameBegin;
                                Membership.CategoryHRMCaLamViecID = BaseParameter.BaseModel.CategoryHRMCaLamViecID;
                                Membership.CategoryHRMCaLamViecName = BaseParameter.BaseModel.CategoryHRMCaLamViecName;
                                Membership.CategoryProcessID = BaseParameter.BaseModel.CategoryProcessID;
                                Membership.CategoryProcessName = BaseParameter.BaseModel.CategoryProcessName;
                                Membership.FileName = Membership.FileName ?? BaseParameter.BaseModel.FileName;
                                await _MembershipRepository.UpdateAsync(Membership);
                            }
                        }
                    }
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<HRMChamCongNhatKy>> SyncFileNameAsync(BaseParameter<HRMChamCongNhatKy> BaseParameter)
        {
            var result = new BaseResult<HRMChamCongNhatKy>();
            if (BaseParameter.BaseModel != null)
            {
                if (BaseParameter.BaseModel.ID > 0)
                {
                    if (!string.IsNullOrEmpty(BaseParameter.BaseModel.MembershipFileName) && !string.IsNullOrEmpty(BaseParameter.BaseModel.FileNameBegin))
                    {
                        BaseParameter.BaseModel.IsSyncBegin = true;
                        BaseParameter.BaseModel.SimilarityBegin = ImageHelper.GetImageDifferencePercentage(BaseParameter.BaseModel.MembershipFileName, BaseParameter.BaseModel.FileNameBegin);

                        BaseParameter.BaseModel.NoteBegin = $"Giống nhau Giờ vào: {BaseParameter.BaseModel.SimilarityBegin:F2}";
                        BaseParameter.BaseModel.IsCompleteBegin = false;
                        if (BaseParameter.BaseModel.SimilarityBegin > 0.01)
                        {
                            BaseParameter.BaseModel.IsCompleteBegin = true;
                        }
                        await _HRMChamCongNhatKyRepository.UpdateAsync(BaseParameter.BaseModel);
                    }

                    if (!string.IsNullOrEmpty(BaseParameter.BaseModel.MembershipFileName) && !string.IsNullOrEmpty(BaseParameter.BaseModel.FileNameEnd))
                    {
                        BaseParameter.BaseModel.IsSyncEnd = true;
                        BaseParameter.BaseModel.SimilarityEnd = ImageHelper.GetImageDifferencePercentage(BaseParameter.BaseModel.MembershipFileName, BaseParameter.BaseModel.FileNameEnd);

                        BaseParameter.BaseModel.NoteEnd = $"Giống nhau Giờ ra: {BaseParameter.BaseModel.SimilarityEnd:F2}";
                        BaseParameter.BaseModel.IsCompleteEnd = false;
                        if (BaseParameter.BaseModel.SimilarityEnd > 0.01)
                        {
                            BaseParameter.BaseModel.IsCompleteEnd = true;
                        }
                        await _HRMChamCongNhatKyRepository.UpdateAsync(BaseParameter.BaseModel);
                    }
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<HRMChamCongNhatKy>> GetByCompanyID_DateBegin_DateEndToListAsync(BaseParameter<HRMChamCongNhatKy> BaseParameter)
        {
            var result = new BaseResult<HRMChamCongNhatKy>();
            result.List = new List<HRMChamCongNhatKy>();
            if (BaseParameter.CompanyID > 0 && BaseParameter.DateBegin != null && BaseParameter.DateEnd != null)
            {
                result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.DateBegin != null && o.DateBegin.Value.Date >= BaseParameter.DateBegin.Value.Date && o.DateBegin.Value.Date <= BaseParameter.DateEnd.Value.Date).ToListAsync();
            }
            result.List = result.List.OrderByDescending(o => o.DateBegin).ThenBy(o => o.Name).ToList();
            return result;
        }
        public virtual async Task<BaseResult<HRMChamCongNhatKy>> GetByCompanyID_CategoryDepartmentID_DateBegin_DateEndToListAsync(BaseParameter<HRMChamCongNhatKy> BaseParameter)
        {
            var result = new BaseResult<HRMChamCongNhatKy>();
            result.List = new List<HRMChamCongNhatKy>();
            if (BaseParameter.CompanyID > 0 && BaseParameter.DateBegin != null && BaseParameter.DateEnd != null)
            {
                if (BaseParameter.CategoryDepartmentID > 0)
                {
                    result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && (o.CategoryDepartmentIDBegin == BaseParameter.CategoryDepartmentID) && o.DateBegin != null && o.DateBegin.Value.Date >= BaseParameter.DateBegin.Value.Date && o.DateBegin.Value.Date <= BaseParameter.DateEnd.Value.Date).ToListAsync();
                }
                else
                {
                    result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.DateBegin != null && o.DateBegin.Value.Date >= BaseParameter.DateBegin.Value.Date && o.DateBegin.Value.Date <= BaseParameter.DateEnd.Value.Date).ToListAsync();
                }
            }
            result.List = result.List.OrderByDescending(o => o.DateBegin).ThenBy(o => o.Name).ToList();
            return result;
        }
        public virtual async Task<BaseResult<HRMChamCongNhatKy>> GetByCompanyID_CategoryDepartmentID_DateBegin_DateEnd_SearchStringToListAsync(BaseParameter<HRMChamCongNhatKy> BaseParameter)
        {
            var result = new BaseResult<HRMChamCongNhatKy>();
            result.List = new List<HRMChamCongNhatKy>();
            if (BaseParameter.CompanyID > 0 && BaseParameter.DateBegin != null && BaseParameter.DateEnd != null)
            {
                if (!string.IsNullOrEmpty(BaseParameter.SearchString))
                {
                    BaseParameter.SearchString = BaseParameter.SearchString.Trim();
                    result.List = await GetByCondition(o => o.MembershipCode == BaseParameter.SearchString && o.DateBegin != null && o.DateBegin.Value.Date >= BaseParameter.DateBegin.Value.Date && o.DateBegin.Value.Date <= BaseParameter.DateEnd.Value.Date).ToListAsync();
                }
                else
                {
                    if (BaseParameter.CategoryDepartmentID > 0)
                    {
                        result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && (o.CategoryDepartmentIDBegin == BaseParameter.CategoryDepartmentID) && o.DateBegin != null && o.DateBegin.Value.Date >= BaseParameter.DateBegin.Value.Date && o.DateBegin.Value.Date <= BaseParameter.DateEnd.Value.Date).ToListAsync();
                    }
                    else
                    {
                        result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.DateBegin != null && o.DateBegin.Value.Date >= BaseParameter.DateBegin.Value.Date && o.DateBegin.Value.Date <= BaseParameter.DateEnd.Value.Date).ToListAsync();
                    }
                }
            }
            result.List = result.List.OrderByDescending(o => o.DateBegin).ThenBy(o => o.Name).ToList();
            return result;
        }
        public virtual async Task<BaseResult<HRMChamCongNhatKy>> GetByMembershipID_DateBegin_DateEndToListAsync(BaseParameter<HRMChamCongNhatKy> BaseParameter)
        {
            var result = new BaseResult<HRMChamCongNhatKy>();
            result.List = new List<HRMChamCongNhatKy>();
            if (BaseParameter.DateBegin == null)
            {
                BaseParameter.DateBegin = GlobalHelper.InitializationDateTime;
            }
            if (BaseParameter.DateEnd == null)
            {
                BaseParameter.DateEnd = GlobalHelper.InitializationDateTime;
            }
            BaseParameter.DateBegin = new DateTime(BaseParameter.DateBegin.Value.Year, BaseParameter.DateBegin.Value.Month, BaseParameter.DateBegin.Value.Day, 0, 0, 0);
            BaseParameter.DateEnd = new DateTime(BaseParameter.DateEnd.Value.Year, BaseParameter.DateEnd.Value.Month, BaseParameter.DateEnd.Value.Day, 23, 59, 59);
            if (BaseParameter.MembershipID > 0 && BaseParameter.DateBegin != null && BaseParameter.DateEnd != null)
            {
                result.List = await GetByCondition(o => o.MembershipID == BaseParameter.MembershipID && o.DateBegin != null && o.DateBegin.Value.Date >= BaseParameter.DateBegin.Value.Date && o.DateBegin.Value.Date <= BaseParameter.DateEnd.Value.Date).ToListAsync();
            }
            result.List = result.List.OrderByDescending(o => o.DateBegin).ThenBy(o => o.Name).ToList();
            return result;
        }
        public virtual async Task<BaseResult<HRMChamCongNhatKy>> GetByCompanyID_DateBegin_DateEndToExcelAsync(BaseParameter<HRMChamCongNhatKy> BaseParameter)
        {
            var result = new BaseResult<HRMChamCongNhatKy>();
            BaseParameter.SearchString = BaseParameter.SearchStringFilter;
            result = await GetByCompanyID_DateBegin_DateEndToListAsync(BaseParameter);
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
        public virtual async Task<BaseResult<HRMChamCongNhatKy>> GetByCompanyID_CategoryDepartmentID_DateBegin_DateEndToExcelAsync(BaseParameter<HRMChamCongNhatKy> BaseParameter)
        {
            var result = new BaseResult<HRMChamCongNhatKy>();
            BaseParameter.SearchString = BaseParameter.SearchStringFilter;
            result = await GetByCompanyID_CategoryDepartmentID_DateBegin_DateEndToListAsync(BaseParameter);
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
        public virtual async Task<BaseResult<HRMChamCongNhatKy>> GetByCompanyID_CategoryDepartmentID_DateBegin_DateEnd_SearchStringToExcelAsync(BaseParameter<HRMChamCongNhatKy> BaseParameter)
        {
            var result = new BaseResult<HRMChamCongNhatKy>();
            result = await GetByCompanyID_CategoryDepartmentID_DateBegin_DateEnd_SearchStringToListAsync(BaseParameter);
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
        private void InitializationExcel(List<HRMChamCongNhatKy> list, MemoryStream streamExport)
        {
            var Company = "";
            if (list.Count > 0)
            {
                Company = list[0].CompanyName;
            }
            using (var package = new ExcelPackage(streamExport))
            {
                var workSheet = package.Workbook.Worksheets.Add(Company);
                int row = 1;
                int column = 1;
                workSheet.Cells[row, column].Value = "Mã nhân viên";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Nhân viên";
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
                var ListHRMChamCongNhatKy = new List<HRMChamCongNhatKy>();
                foreach (var MembershipCode in ListMembershipCode)
                {
                    var ListHRMChamCongNhatKyMembershipCode = list.Where(o => o.MembershipCode == MembershipCode).OrderBy(o => o.ID).ToList();
                    if (ListHRMChamCongNhatKyMembershipCode.Count > 0)
                    {
                        var ListDateBegin = ListHRMChamCongNhatKyMembershipCode.Select(o => o.DateBegin.Value.Date).Distinct().ToList();
                        foreach (var DateBegin in ListDateBegin)
                        {
                            var ListHRMChamCongNhatKyDateBegin = list.Where(o => o.MembershipCode == MembershipCode && o.DateBegin.Value.Date == DateBegin.Date).OrderBy(o => o.DateBegin).ToList();
                            if (ListHRMChamCongNhatKyDateBegin.Count > 0)
                            {
                                var HRMChamCongNhatKy = new HRMChamCongNhatKy();
                                HRMChamCongNhatKy = ListHRMChamCongNhatKyDateBegin[0];
                                ListHRMChamCongNhatKy.Add(HRMChamCongNhatKy);
                            }
                        }
                    }
                }
                foreach (HRMChamCongNhatKy item in ListHRMChamCongNhatKy)
                {
                    workSheet.Cells[row, 1].Value = item.MembershipCode;
                    workSheet.Cells[row, 2].Value = item.MembershipName;
                    workSheet.Cells[row, 3].Value = item.CategoryDepartmentNameBegin;
                    workSheet.Cells[row, 4].Value = GlobalHelper.InitializationString;
                    try
                    {
                        workSheet.Cells[row, 5].Value = item.DateBegin.Value.ToString("dd/MM/yyyy");
                    }
                    catch (Exception ex)
                    {
                        workSheet.Cells[row, 5].Value = GlobalHelper.InitializationDateTime.ToString("dd/MM/yyyy");
                    }
                    workSheet.Cells[row, 6].Value = GlobalHelper.InitializationString;
                    try
                    {
                        workSheet.Cells[row, 7].Value = item.DateBegin.Value.ToString("HH:mm");
                    }
                    catch (Exception ex)
                    {
                        string error = ex.Message;
                    }
                    try
                    {
                        workSheet.Cells[row, 8].Value = item.DateEnd.Value.ToString("HH:mm");
                    }
                    catch (Exception ex)
                    {
                        string error = ex.Message;
                    }
                    var ListHRMChamCongNhatKySub = list.Where(o => o.ID != item.ID && o.MembershipCode == item.MembershipCode && o.DateBegin.Value.Date == item.DateBegin.Value.Date).OrderBy(o => o.DateBegin).ToList();
                    if (ListHRMChamCongNhatKySub.Count == 0)
                    {
                        workSheet.Cells[row, 9].Value = GlobalHelper.InitializationString;
                        workSheet.Cells[row, 10].Value = GlobalHelper.InitializationString;
                        workSheet.Cells[row, 11].Value = GlobalHelper.InitializationString;
                        workSheet.Cells[row, 12].Value = GlobalHelper.InitializationString;
                    }
                    else
                    {
                        if (ListHRMChamCongNhatKySub.Count > 0)
                        {
                            try
                            {
                                workSheet.Cells[row, 9].Value = ListHRMChamCongNhatKySub[0].DateBegin.Value.ToString("HH:mm");
                            }
                            catch (Exception ex)
                            {
                                workSheet.Cells[row, 9].Value = GlobalHelper.InitializationString;
                            }
                            try
                            {
                                workSheet.Cells[row, 10].Value = ListHRMChamCongNhatKySub[0].DateEnd.Value.ToString("HH:mm");
                            }
                            catch (Exception ex)
                            {
                                workSheet.Cells[row, 10].Value = GlobalHelper.InitializationString;
                            }
                        }
                        if (ListHRMChamCongNhatKySub.Count > 1)
                        {
                            try
                            {
                                workSheet.Cells[row, 11].Value = ListHRMChamCongNhatKySub[1].DateBegin.Value.ToString("HH:mm");
                            }
                            catch (Exception ex)
                            {
                                workSheet.Cells[row, 11].Value = GlobalHelper.InitializationString;
                            }
                            try
                            {
                                workSheet.Cells[row, 12].Value = ListHRMChamCongNhatKySub[1].DateEnd.Value.ToString("HH:mm");
                            }
                            catch (Exception ex)
                            {
                                workSheet.Cells[row, 12].Value = GlobalHelper.InitializationString;
                            }
                        }
                    }
                    workSheet.Cells[row, 13].Value = item.Hour / 8;
                    workSheet.Cells[row, 14].Value = item.Hour;
                    workSheet.Cells[row, 15].Value = 0;
                    workSheet.Cells[row, 16].Value = 0;
                    workSheet.Cells[row, 17].Value = 0;
                    workSheet.Cells[row, 18].Value = 0;
                    workSheet.Cells[row, 19].Value = 0;
                    workSheet.Cells[row, 20].Value = 0;
                    workSheet.Cells[row, 21].Value = item.Hour;
                    workSheet.Cells[row, 22].Value = "Ca 01";
                    if (item.Hour > 0)
                    {
                        workSheet.Cells[row, 23].Value = "X";
                    }
                    else
                    {
                        workSheet.Cells[row, 23].Value = "V";
                    }
                    workSheet.Cells[row, 24].Value = 0;
                    workSheet.Cells[row, 25].Value = 0;
                    workSheet.Cells[row, 26].Value = item.CategoryHRMSuatAnName;
                    workSheet.Cells[row, 27].Value = item.CategoryDepartmentNameEnd;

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
    }
}

