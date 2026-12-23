namespace Repository.Interface
{
    public interface IEAMToolNameRepository : IBaseRepository<EAMToolName>
    {
        /// <summary>Lấy tất cả tên (đang Active) của nhiều khuôn trong MỘT query — dùng cho danh sách.</summary>
        Task<List<EAMToolName>> GetByToolIDsAsync(IEnumerable<long> toolIDs);

        /// <summary>
        /// Bỏ cờ IsPrimary của các tên cùng loại (cùng ToolID + NameType) — dùng trước khi
        /// đặt một tên khác làm tên chính để mỗi loại chỉ có đúng một tên chính.
        /// </summary>
        Task ResetPrimaryAsync(long toolID, string nameType, long exceptID);
    }
}
