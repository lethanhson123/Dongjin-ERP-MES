namespace Service.Interface
{
    public interface IEAMToolNameService : IBaseService<EAMToolName>
    {
        /// <summary>Danh sách tên do ME quản lý của một khuôn.</summary>
        Task<BaseResult<EAMToolName>> GetByToolIDToListAsync(BaseParameter<EAMToolName> BaseParameter);

        /// <summary>Danh sách tên của nhiều khuôn thuộc company hiện tại.</summary>
        Task<List<EAMToolName>> GetByToolIDsToListAsync(IEnumerable<long> toolIDs);

        /// <summary>Danh sách các loại tên hợp lệ (ME / English / Product / Customer / Other).</summary>
        List<string> GetNameTypeList();

        /// <summary>Danh sách ngôn ngữ hợp lệ (vi / en / ko).</summary>
        List<string> GetLanguageList();
    }
}
