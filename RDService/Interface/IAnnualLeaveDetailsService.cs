namespace RDService.Interface
{
    public interface IAnnualLeaveDetailsService : IBaseService<AnnualLeaveDetails>
    {
        Task<BaseResult<AnnualLeaveDetails>> GetByParentIDToListAsync(BaseParameter<AnnualLeaveDetails> BaseParameter);
    }
}

