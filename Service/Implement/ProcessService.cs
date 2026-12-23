namespace Service.Implement
{
    public class ProcessService : BaseService<Process, IProcessRepository>
    , IProcessService
    {
        private readonly IProcessRepository _ProcessRepository;     
        public ProcessService(IProcessRepository ProcessRepository
            ) : base(ProcessRepository)
        {
            _ProcessRepository = ProcessRepository;
        }
        //public virtual async Task<BaseResult<Process>> GetByCompanyID_SearchString_DateToListAsync(BaseParameter<Process> BaseParameter)
        //{
        //    var result = new BaseResult<Process>();
        //    BaseParameter.CompanyID = BaseParameter.CompanyID ?? GlobalHelper.CompanyID;
        //    if (BaseParameter.CompanyID < 1)
        //    {
        //        BaseParameter.CompanyID = GlobalHelper.CompanyID;
        //    }
        //    BaseParameter.Date = BaseParameter.Date ?? GlobalHelper.InitializationDateTime;

        //    var ListCategoryDepartment = await _CategoryDepartmentRepository.GetByCondition(o => o.Active == true && o.CompanyID == BaseParameter.CompanyID && (o.ParentID == 26 || o.ParentID == 196)).ToListAsync();
        //    var ListCategoryProcess = await _CategoryProcessRepository.GetByCondition(o => o.Active == true).OrderBy(o => o.SortOrder).ToListAsync();

        //    foreach (var categoryDepartment in ListCategoryDepartment)
        //    {
        //        foreach (var categoryProcess in ListCategoryProcess)
        //        {
        //            var Process = new Process();
        //            Process.DateBegin = BaseParameter.Date;
        //            Process.CompanyID = BaseParameter.CompanyID;
        //            Process.CategoryDepartmentID = categoryDepartment.ID;
        //            Process.CategoryDepartmentName = categoryDepartment.Name;
        //            Process.ParentID = categoryDepartment.ParentID;
        //            Process.CategoryProcessID = categoryProcess.ID;
        //            Process.CategoryProcessName = categoryProcess.Name;
        //            Process.Display = categoryProcess.ParentName;
        //            Process.Quantity01 = 0;
        //            Process.Quantity02 = 0;
        //            Process.Quantity03 = 0;
        //            Process.Quantity04 = 0;
        //            var BaseParameterSave = new BaseParameter<Process>();
        //            BaseParameterSave.BaseModel = Process;
        //            await SaveAsync(BaseParameterSave);
        //        }
        //    }
        //    result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.DateBegin != null && o.DateBegin.Value.Date == BaseParameter.Date.Value.Date).ToListAsync();
        //    return result;
        //}
    }
}

