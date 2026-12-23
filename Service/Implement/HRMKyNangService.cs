namespace Service.Implement
{
    public class HRMKyNangService : BaseService<HRMKyNang, IHRMKyNangRepository>
    , IHRMKyNangService
    {
        private readonly IHRMKyNangRepository _HRMKyNangRepository;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        private readonly IMembershipRepository _MembershipRepository;
        private readonly ICategoryDepartmentRepository _CategoryDepartmentRepository;
        private readonly ICategoryProcessRepository _CategoryProcessRepository;
        private readonly ICategoryHRMKyNangRepository _CategoryHRMKyNangRepository;
        public HRMKyNangService(IHRMKyNangRepository HRMKyNangRepository

            , IWebHostEnvironment webHostEnvironment
            , IMembershipRepository MembershipRepository
            , ICategoryDepartmentRepository CategoryDepartmentRepository
            , ICategoryProcessRepository CategoryProcessRepository
            , ICategoryHRMKyNangRepository CategoryHRMKyNangRepository

            ) : base(HRMKyNangRepository)
        {
            _HRMKyNangRepository = HRMKyNangRepository;
            _WebHostEnvironment = webHostEnvironment;
            _MembershipRepository = MembershipRepository;
            _CategoryDepartmentRepository = CategoryDepartmentRepository;
            _CategoryProcessRepository = CategoryProcessRepository;
            _CategoryHRMKyNangRepository = CategoryHRMKyNangRepository;
        }
        public override async Task<BaseResult<HRMKyNang>> GetByCompanyIDToListAsync(BaseParameter<HRMKyNang> BaseParameter)
        {
            var result = new BaseResult<HRMKyNang>();
            BaseParameter.CompanyID = BaseParameter.CompanyID ?? GlobalHelper.CompanyID;
            if (BaseParameter.CompanyID < 1)
            {
                BaseParameter.CompanyID = GlobalHelper.CompanyID;
            }
            if (BaseParameter.CompanyID > 0)
            {
                result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID).ToListAsync();
                await _HRMKyNangRepository.RemoveRangeAsync(result.List);

                var ListMembership = await _MembershipRepository.GetByCondition(o => o.Active == true && o.CompanyID == BaseParameter.CompanyID).ToListAsync();
                var ListCategoryDepartment = await _CategoryDepartmentRepository.GetByCondition(o => o.Active == true && o.CompanyID == BaseParameter.CompanyID && (o.ParentID == 26 || o.ParentID == 196)).ToListAsync();
                var ListCategoryProcess = await _CategoryProcessRepository.GetByCondition(o => o.Active == true).OrderBy(o => o.SortOrder).ToListAsync();
                var ListCategoryHRMKyNang = await _CategoryHRMKyNangRepository.GetByCondition(o => o.Active == true).ToListAsync();

                var ListHRMKyNang = new List<HRMKyNang>();
                foreach (var categoryDepartment in ListCategoryDepartment)
                {
                    foreach (var categoryProcess in ListCategoryProcess)
                    {
                        var HRMKyNang = new HRMKyNang();
                        HRMKyNang.Active = false;
                        HRMKyNang.CompanyID = BaseParameter.CompanyID;
                        HRMKyNang.CategoryDepartmentID = categoryDepartment.ID;
                        HRMKyNang.CategoryDepartmentName = categoryDepartment.Name;
                        HRMKyNang.ParentID = categoryDepartment.ParentID;
                        HRMKyNang.CategoryProcessID = categoryProcess.ID;
                        HRMKyNang.CategoryProcessName = categoryProcess.Name;
                        HRMKyNang.Display = categoryProcess.ParentName;
                        var ListMembershipSub = ListMembership.Where(o => o.CategoryDepartmentID == categoryDepartment.ID).ToList();
                        HRMKyNang.Quantity01 = ListMembershipSub.Count;
                        HRMKyNang.Quantity02 = 0;
                        ListMembershipSub = ListMembership.Where(o => o.CategoryDepartmentID == categoryDepartment.ID && o.CategoryProcessID == HRMKyNang.CategoryProcessID).ToList();
                        HRMKyNang.Quantity02 = ListMembershipSub.Count;

                        var ListMembershipSubCategoryHRMKyNangID = ListMembershipSub.Select(o => o.CategoryHRMKyNangID).Distinct().OrderBy(o => o).ToList();
                        foreach (var CategoryHRMKyNangID in ListMembershipSubCategoryHRMKyNangID)
                        {
                            var CategoryHRMKyNang = ListCategoryHRMKyNang.Where(o => o.ID == CategoryHRMKyNangID).FirstOrDefault();
                            if (CategoryHRMKyNang != null && CategoryHRMKyNang.ID > 0)
                            {
                                HRMKyNang.Name = CategoryHRMKyNang.Code;
                            }
                            var ListMembershipSub01 = ListMembership.Where(o => o.CategoryDepartmentID == categoryDepartment.ID && o.CategoryProcessID == HRMKyNang.CategoryProcessID && o.CategoryHRMKyNangID == CategoryHRMKyNangID).ToList();
                            if (HRMKyNang.Quantity03 == null)
                            {
                                HRMKyNang.Quantity03 = ListMembershipSub01.Count;
                            }
                            else
                            {
                                if (HRMKyNang.Quantity04 == null)
                                {
                                    HRMKyNang.Quantity04 = ListMembershipSub01.Count;
                                }
                                else
                                {
                                    if (HRMKyNang.Quantity05 == null)
                                    {
                                        HRMKyNang.Quantity05 = ListMembershipSub01.Count;
                                    }
                                    else
                                    {
                                        if (HRMKyNang.Quantity06 == null)
                                        {
                                            HRMKyNang.Quantity06 = ListMembershipSub01.Count;
                                        }
                                        else
                                        {

                                        }
                                    }
                                }
                            }
                        }
                        HRMKyNang.Quantity03 = HRMKyNang.Quantity03 ?? 0;
                        HRMKyNang.Quantity04 = HRMKyNang.Quantity04 ?? 0;
                        HRMKyNang.Quantity05 = HRMKyNang.Quantity05 ?? 0;
                        HRMKyNang.Quantity06 = HRMKyNang.Quantity06 ?? 0;
                        ListHRMKyNang.Add(HRMKyNang);
                    }
                }
                await _HRMKyNangRepository.AddRangeAsync(ListHRMKyNang);

                result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID).OrderByDescending(o => o.ParentID).ThenBy(o => o.CategoryDepartmentID).ThenBy(o => o.CategoryProcessID).ToListAsync();
            }
            return result;
        }
        public virtual async Task<BaseResult<HRMKyNang>> GetByCategoryDepartmentIDToListAsync(BaseParameter<HRMKyNang> BaseParameter)
        {
            var result = new BaseResult<HRMKyNang>();
            if (BaseParameter.CategoryDepartmentID > 0)
            {
                result.List = await GetByCondition(o => o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID).ToListAsync();
                await _HRMKyNangRepository.RemoveRangeAsync(result.List);

                var ListMembership = await _MembershipRepository.GetByCondition(o => o.Active == true && o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID).ToListAsync();
                var ListCategoryDepartment = await _CategoryDepartmentRepository.GetByCondition(o => o.ID == BaseParameter.CategoryDepartmentID).ToListAsync();
                //var ListCategoryDepartment = await _CategoryDepartmentRepository.GetByCondition(o => o.Active == true && o.ID == BaseParameter.CategoryDepartmentID && (o.ParentID == 26 || o.ParentID == 196)).ToListAsync();
                var ListCategoryProcess = await _CategoryProcessRepository.GetByCondition(o => o.Active == true).OrderBy(o => o.SortOrder).ToListAsync();
                var ListCategoryHRMKyNang = await _CategoryHRMKyNangRepository.GetByCondition(o => o.Active == true).ToListAsync();

                var ListHRMKyNang = new List<HRMKyNang>();
                foreach (var categoryDepartment in ListCategoryDepartment)
                {
                    foreach (var categoryProcess in ListCategoryProcess)
                    {
                        var HRMKyNang = new HRMKyNang();
                        HRMKyNang.Active = false;
                        HRMKyNang.CompanyID = BaseParameter.CompanyID;
                        HRMKyNang.CategoryDepartmentID = categoryDepartment.ID;
                        HRMKyNang.CategoryDepartmentName = categoryDepartment.Name;
                        HRMKyNang.ParentID = categoryDepartment.ParentID;
                        HRMKyNang.CategoryProcessID = categoryProcess.ID;
                        HRMKyNang.CategoryProcessName = categoryProcess.Name;
                        HRMKyNang.Display = categoryProcess.ParentName;
                        var ListMembershipSub = ListMembership.Where(o => o.CategoryDepartmentID == categoryDepartment.ID).ToList();
                        HRMKyNang.Quantity01 = ListMembershipSub.Count;
                        HRMKyNang.Quantity02 = 0;
                        ListMembershipSub = ListMembership.Where(o => o.CategoryDepartmentID == categoryDepartment.ID && o.CategoryProcessID == HRMKyNang.CategoryProcessID).ToList();
                        HRMKyNang.Quantity02 = ListMembershipSub.Count;

                        var ListMembershipSubCategoryHRMKyNangID = ListMembershipSub.Select(o => o.CategoryHRMKyNangID).Distinct().OrderBy(o => o).ToList();
                        foreach (var CategoryHRMKyNangID in ListMembershipSubCategoryHRMKyNangID)
                        {
                            var CategoryHRMKyNang = ListCategoryHRMKyNang.Where(o => o.ID == CategoryHRMKyNangID).FirstOrDefault();
                            if (CategoryHRMKyNang != null && CategoryHRMKyNang.ID > 0)
                            {
                                HRMKyNang.Name = CategoryHRMKyNang.Code;
                            }
                            var ListMembershipSub01 = ListMembership.Where(o => o.CategoryDepartmentID == categoryDepartment.ID && o.CategoryProcessID == HRMKyNang.CategoryProcessID && o.CategoryHRMKyNangID == CategoryHRMKyNangID).ToList();
                            if (HRMKyNang.Quantity03 == null)
                            {
                                HRMKyNang.Quantity03 = ListMembershipSub01.Count;
                            }
                            else
                            {
                                if (HRMKyNang.Quantity04 == null)
                                {
                                    HRMKyNang.Quantity04 = ListMembershipSub01.Count;
                                }
                                else
                                {
                                    if (HRMKyNang.Quantity05 == null)
                                    {
                                        HRMKyNang.Quantity05 = ListMembershipSub01.Count;
                                    }
                                    else
                                    {
                                        if (HRMKyNang.Quantity06 == null)
                                        {
                                            HRMKyNang.Quantity06 = ListMembershipSub01.Count;
                                        }
                                        else
                                        {

                                        }
                                    }
                                }
                            }
                        }
                        HRMKyNang.Quantity03 = HRMKyNang.Quantity03 ?? 0;
                        HRMKyNang.Quantity04 = HRMKyNang.Quantity04 ?? 0;
                        HRMKyNang.Quantity05 = HRMKyNang.Quantity05 ?? 0;
                        HRMKyNang.Quantity06 = HRMKyNang.Quantity06 ?? 0;
                        if (HRMKyNang.Quantity02 == 0)
                        {
                            HRMKyNang.Quantity08 = 0;
                            HRMKyNang.Note = "인원 미투입 / Chưa bố trí";
                        }
                        else
                        {
                            if (HRMKyNang.Quantity02 == HRMKyNang.Quantity03 + HRMKyNang.Quantity04)
                            {
                                HRMKyNang.Quantity08 = 1;
                                HRMKyNang.Note = "안정 / Ổn định (S + A = 100%)";
                            }
                            if (HRMKyNang.Quantity03 > 0)
                            {
                                HRMKyNang.Quantity08 = 2;
                                HRMKyNang.Note = "보통 / Bình thường (기준 충족 / Đạt cơ bản)";
                            }
                            if (HRMKyNang.Quantity03 == 0)
                            {
                                HRMKyNang.Quantity08 = 3;
                                HRMKyNang.Note = "위험 / Rủi ro (S급 없음 / Không có cấp S)";
                            }
                        }
                        ListHRMKyNang.Add(HRMKyNang);
                    }
                }
                await _HRMKyNangRepository.AddRangeAsync(ListHRMKyNang);

                result.List = await GetByCondition(o => o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID).OrderByDescending(o => o.ParentID).ThenBy(o => o.CategoryDepartmentID).ThenBy(o => o.CategoryProcessID).ToListAsync();
            }
            return result;
        }
    }
}

