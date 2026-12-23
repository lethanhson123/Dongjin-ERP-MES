namespace Service.Interface
{
    public interface IEAMStockMovementService : IBaseService<EAMStockMovement>
    {
        Task<BaseResult<EAMStockMovement>> GetBySearchStringToListAsync(BaseParameter<EAMStockMovement> BaseParameter);
        Task<BaseResult<EAMStockMovement>> GetByCompanyID_SearchStringToListAsync(BaseParameter<EAMStockMovement> BaseParameter);

        /// <summary>Creates a stock movement and atomically updates spare part stock within a transaction.</summary>
        Task<BaseResult<EAMStockMovement>> CreateMovementWithStockUpdateAsync(BaseParameter<EAMStockMovement> parameter);

        /// <summary>Deletes a stock movement and reverses the stock change within a transaction.</summary>
        Task<BaseResult<EAMStockMovement>> DeleteMovementWithStockReversalAsync(long movementId);

        /// <summary>Retrieves spare parts by a collection of IDs (delegates to repository).</summary>
        Task<List<EAMSparePart>> GetSparePartsByIdsAsync(IEnumerable<long> ids);
    }
}
