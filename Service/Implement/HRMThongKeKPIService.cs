namespace Service.Implement
{
    public class HRMThongKeKPIService : BaseService<HRMThongKeKPI, IHRMThongKeKPIRepository>
    , IHRMThongKeKPIService
    {
        private readonly IHRMThongKeKPIRepository _HRMThongKeKPIRepository;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        private readonly ICategoryDepartmentRepository _CategoryDepartmentRepository;
        private readonly ICategoryStatusRepository _CategoryStatusRepository;
        public HRMThongKeKPIService(IHRMThongKeKPIRepository HRMThongKeKPIRepository
            , IWebHostEnvironment webHostEnvironment
            , ICategoryDepartmentRepository CategoryDepartmentRepository
            , ICategoryStatusRepository CategoryStatusRepository
            ) : base(HRMThongKeKPIRepository)
        {
            _HRMThongKeKPIRepository = HRMThongKeKPIRepository;
            _WebHostEnvironment = webHostEnvironment;
            _CategoryDepartmentRepository = CategoryDepartmentRepository;
            _CategoryStatusRepository = CategoryStatusRepository;
        }
        public override void InitializationSave(HRMThongKeKPI model)
        {
            model.Active = model.Active ?? true;
            model.CompanyID = model.CompanyID ?? GlobalHelper.CompanyID;
            if (model.CategoryDepartmentID != null && model.CategoryDepartmentID > 0)
            {
                var CategoryDepartment = _CategoryDepartmentRepository.GetByCondition(o => o.ID == model.CategoryDepartmentID).FirstOrDefault();
                if (CategoryDepartment != null)
                {
                    model.CategoryDepartmentName = CategoryDepartment.Name;
                }
            }
            if (model.CategoryStatusID != null && model.CategoryStatusID > 0)
            {
                var CategoryStatus = _CategoryStatusRepository.GetByCondition(o => o.ID == model.CategoryStatusID).FirstOrDefault();
                if (CategoryStatus != null)
                {
                    model.CategoryStatusName = CategoryStatus.Code;
                }
            }
            if (model.Target != null && model.Target > 0 && model.CurrentResult != null)
            {
                model.RateAchievement = Math.Round(model.CurrentResult.Value / model.Target.Value * 100, 2);
            }
        }
        public override async Task<BaseResult<HRMThongKeKPI>> SaveAsync(BaseParameter<HRMThongKeKPI> BaseParameter)
        {
            var result = new BaseResult<HRMThongKeKPI>();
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
        public virtual async Task<BaseResult<HRMThongKeKPI>> GetByCompanyID_CategoryDepartmentID_SearchStringToListAsync(BaseParameter<HRMThongKeKPI> BaseParameter)
        {
            var result = new BaseResult<HRMThongKeKPI>();
            result.List = new List<HRMThongKeKPI>();
            if (!string.IsNullOrEmpty(BaseParameter.SearchString))
            {
                BaseParameter.SearchString = BaseParameter.SearchString.Trim();
                if (BaseParameter.CompanyID > 0)
                {
                    result.List = await _HRMThongKeKPIRepository.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && (o.Name.Contains(BaseParameter.SearchString) || o.CategoryDepartmentName.Contains(BaseParameter.SearchString) || o.CategoryStatusName.Contains(BaseParameter.SearchString))).ToListAsync();
                }
                else
                {
                    result.List = await _HRMThongKeKPIRepository.GetByCondition(o => o.Name.Contains(BaseParameter.SearchString) || o.CategoryDepartmentName.Contains(BaseParameter.SearchString) || o.CategoryStatusName.Contains(BaseParameter.SearchString)).ToListAsync();
                }
            }
            else
            {
                if (BaseParameter.CompanyID > 0)
                {
                    if (BaseParameter.CategoryDepartmentID > 0 && BaseParameter.CategoryStatusID > 0)
                    {
                        result.List = await _HRMThongKeKPIRepository.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID && o.CategoryStatusID == BaseParameter.CategoryStatusID).ToListAsync();
                    }
                    else if (BaseParameter.CategoryDepartmentID > 0)
                    {
                        result.List = await _HRMThongKeKPIRepository.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID).ToListAsync();
                    }
                    else if (BaseParameter.CategoryStatusID > 0)
                    {
                        result.List = await _HRMThongKeKPIRepository.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.CategoryStatusID == BaseParameter.CategoryStatusID).ToListAsync();
                    }
                    else
                    {
                        result.List = await _HRMThongKeKPIRepository.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID).ToListAsync();
                    }
                }
                else
                {
                    if (BaseParameter.CategoryDepartmentID > 0 && BaseParameter.CategoryStatusID > 0)
                    {
                        result.List = await _HRMThongKeKPIRepository.GetByCondition(o => o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID && o.CategoryStatusID == BaseParameter.CategoryStatusID).ToListAsync();
                    }
                    else if (BaseParameter.CategoryDepartmentID > 0)
                    {
                        result.List = await _HRMThongKeKPIRepository.GetByCondition(o => o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID).ToListAsync();
                    }
                    else if (BaseParameter.CategoryStatusID > 0)
                    {
                        result.List = await _HRMThongKeKPIRepository.GetByCondition(o => o.CategoryStatusID == BaseParameter.CategoryStatusID).ToListAsync();
                    }
                    else
                    {
                        result.List = await _HRMThongKeKPIRepository.GetAllToListAsync();
                    }
                }
            }
            result.List = result.List.OrderBy(o => o.CategoryDepartmentName).ThenBy(o => o.SortOrder).ToList();


            result.ListFilter = new List<HRMThongKeKPI>();
            var ListCategoryStatusName = result.List.Select(o => o.CategoryStatusName).Distinct().OrderBy(o => o).ToList();
            foreach (var statusName in ListCategoryStatusName)
            {
                var item = new HRMThongKeKPI();
                item.CategoryStatusName = statusName ?? "Chưa có";
                item.SortOrder = result.List.Where(o => o.CategoryStatusName == statusName).Count();
                result.ListFilter.Add(item);
            }


            result.ListChild = new List<HRMThongKeKPI>();
            var ListCategoryDepartmentName = result.List.Select(o => o.CategoryDepartmentName).Distinct().OrderBy(o => o).ToList();
            foreach (var deptName in ListCategoryDepartmentName)
            {
                var item = new HRMThongKeKPI();
                item.CategoryDepartmentName = deptName ?? "Chưa có";
                item.SortOrder = result.List.Where(o => o.CategoryDepartmentName == deptName).Count();
                result.ListChild.Add(item);
            }



            result.ListParent = new List<HRMThongKeKPI>();
            foreach (var deptName in ListCategoryDepartmentName)
            {
                var ListByDepartment = result.List.Where(o => o.CategoryDepartmentName == deptName && o.RateAchievement != null).ToList();
                var TotalWeight = ListByDepartment.Sum(o => o.Weight ?? 0);
                var item = new HRMThongKeKPI();
                item.CategoryDepartmentName = deptName ?? "Chưa có";
                item.SortOrder = result.List.Where(o => o.CategoryDepartmentName == deptName).Count();
                if (TotalWeight > 0)
                {
                    item.RateAchievement = Math.Round(ListByDepartment.Sum(o => (o.RateAchievement ?? 0) * (o.Weight ?? 0)) / TotalWeight, 2);
                }
                else
                {
                    item.RateAchievement = 0;
                }
                result.ListParent.Add(item);
            }
            result.ListParent = result.ListParent.OrderByDescending(o => o.RateAchievement).ToList();


      
            result.List02 = new List<HRMThongKeKPI>();
            result.List02 = result.List.Where(o => o.RateAchievement != null && o.RateAchievement < 90).OrderBy(o => o.RateAchievement).ToList();


        
            result.List03 = new List<HRMThongKeKPI>();
            var itemSummary = new HRMThongKeKPI();
            itemSummary.SortOrder = result.List.Count;
            var ListHasRate = result.List.Where(o => o.RateAchievement != null).ToList();
            var TotalWeightAll = ListHasRate.Sum(o => o.Weight ?? 0);
            if (TotalWeightAll > 0)
            {
                itemSummary.RateAchievement = Math.Round(ListHasRate.Sum(o => (o.RateAchievement ?? 0) * (o.Weight ?? 0)) / TotalWeightAll, 2);
            }
            else
            {
                itemSummary.RateAchievement = 0;
            }
            itemSummary.Target = result.List.Where(o => o.RateAchievement != null && o.RateAchievement < 90).Count();
            itemSummary.CurrentResult = result.List.Where(o => o.RateAchievement != null && o.RateAchievement >= 100).Count();
            result.List03.Add(itemSummary);

            return result;
        }
        public virtual async Task<BaseResult<HRMThongKeKPI>> GetByCompanyID_CategoryDepartmentID_SearchStringToExcelAsync(BaseParameter<HRMThongKeKPI> BaseParameter)
        {
            var result = new BaseResult<HRMThongKeKPI>();
            result = await GetByCompanyID_CategoryDepartmentID_SearchStringToListAsync(BaseParameter);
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
        private void InitializationExcel(List<HRMThongKeKPI> list, MemoryStream streamExport)
        {
            var Company = "DJG";
            if (list.Count > 0 && !string.IsNullOrEmpty(list[0].CompanyName))
            {
                Company = list[0].CompanyName;
            }
            using (var package = new ExcelPackage(streamExport))
            {
                var workSheet = package.Workbook.Worksheets.Add(Company);
                int row = 1;
                int column = 1;
                workSheet.Cells[row, column].Value = "Bộ phận";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Chỉ tiêu KPI";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Mục tiêu";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Kết quả hiện tại";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Trọng số";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Tỷ lệ đạt";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Trạng thái";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Ghi chú";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Mô tả";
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
                foreach (HRMThongKeKPI item in list)
                {
                    workSheet.Cells[row, 1].Value = item.CategoryDepartmentName;
                    workSheet.Cells[row, 2].Value = item.Name;
                    workSheet.Cells[row, 3].Value = item.Target;
                    workSheet.Cells[row, 4].Value = item.CurrentResult;
                    workSheet.Cells[row, 5].Value = item.Weight;
                    workSheet.Cells[row, 6].Value = item.RateAchievement;
                    workSheet.Cells[row, 7].Value = item.CategoryStatusName;
                    workSheet.Cells[row, 8].Value = item.Note;
                    workSheet.Cells[row, 9].Value = item.Description;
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
