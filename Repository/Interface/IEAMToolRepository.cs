namespace Repository.Interface
{
    public interface IEAMToolRepository : IBaseRepository<EAMTool>
    {
        /// <summary>Lấy danh sách tool theo khoá nguồn MES (SourceToolIdx, SourceToolMasterIdx).</summary>
        Task<List<EAMTool>> GetBySourceKeysAsync(IEnumerable<(int? ToolIdx, int? ToolMasterIdx)> keys);

        /// <summary>Upsert hàng loạt tool từ MES vào ERP. Trả về số bản ghi insert + update.</summary>
        Task<(int Inserted, int Updated)> UpsertFromMesAsync(List<EAMTool> tools);

        /// <summary>Cập nhật các master đã tồn tại; không tạo tool mới từ MES.</summary>
        Task<(int Inserted, int Updated)> UpdateExistingFromMesAsync(List<EAMTool> tools);
    }
}
