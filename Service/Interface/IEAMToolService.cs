namespace Service.Interface
{
    public interface IEAMToolService : IBaseService<EAMTool>
    {
        Task<BaseResult<EAMTool>> GetBySearchStringToListAsync(BaseParameter<EAMTool> BaseParameter);
        Task<BaseResult<EAMTool>> GetByCompanyID_SearchStringToListAsync(BaseParameter<EAMTool> BaseParameter);

        /// <summary>Lọc nâng cao theo bộ filter Tools (Applicator/Status/Supplier/Risk/Device/Date).</summary>
        Task<BaseResult<EAMTool>> GetFilteredToListAsync(BaseParameter<EAMTool> BaseParameter);

        /// <summary>Danh sách nhà cung cấp (TSCODE.CDGR_IDX=2) đọc từ MES — dùng cho dropdown filter.</summary>
        Task<List<string>> GetSupplierListAsync();

        /// <summary>Đồng bộ tool từ MES legacy (TTOOLMASTER + ttoolmaster2) vào bảng ERP.EAMTool.</summary>
        Task<BaseResult<EAMTool>> SyncFromMesAsync();

        /// <summary>Đồng bộ một tool EAM sang MES TTOOLMASTER/ttoolmaster2 theo Applicator + SEQ.</summary>
        Task<BaseResult<EAMTool>> SyncToMesAsync(EAMTool model);

        /// <summary>Physically delete a MES-backed tool using its stable TTOOLMASTER key.</summary>
        Task<BaseResult<EAMTool>> DeletePhysicalFromMesAsync(long eamToolId, int? sourceToolIdx, long? companyId);

        /// <summary>Lịch sử kiểm tra/bảo trì khuôn từ MES TTOOLCHECK.</summary>
        Task<BaseResult<EAMToolCheckHistory>> GetMaintenanceHistoryAsync(string applicator, string seq, int? sourceToolIdx, int? sourceToolMasterIdx);
        /// <summary>Chi tiết một phiếu kiểm tra TTOOLCHECK.</summary>
        Task<BaseResult<EAMToolCheckDetail>> GetMaintenanceDetailAsync(long checkId);

    }
}
