namespace RDService.Implement
{
    public class AnnualLeaveDetailsService : BaseService<AnnualLeaveDetails, IAnnualLeaveDetailsRepository>
    , IAnnualLeaveDetailsService
    {
        private readonly IAnnualLeaveDetailsRepository _AnnualLeaveDetailsRepository;
        public AnnualLeaveDetailsService(IAnnualLeaveDetailsRepository AnnualLeaveDetailsRepository) : base(AnnualLeaveDetailsRepository)
        {
            _AnnualLeaveDetailsRepository = AnnualLeaveDetailsRepository;
        }
        public virtual async Task<BaseResult<AnnualLeaveDetails>> GetByParentIDToListAsync(BaseParameter<AnnualLeaveDetails> BaseParameter)
        {
            var result = new BaseResult<AnnualLeaveDetails>();
            if (BaseParameter.ParentID > 0)
            {
                result.List = await GetByCondition(o => o.AnnualLeaveRequestId == BaseParameter.ParentID).OrderByDescending(o => o.FromDate).ToListAsync();

            }
            return result;
        }
    }
}

