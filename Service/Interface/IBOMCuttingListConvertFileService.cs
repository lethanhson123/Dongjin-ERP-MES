namespace Service.Interface
{
    public interface IBOMCuttingListConvertFileService : IBaseService<BOMCuttingListConvertFile>
    {
        Task<BaseResult<BOMCuttingListConvertFile>> GetAllWithConvertedToListAsync(BaseParameter<BOMCuttingListConvertFile> BaseParameter);
        Task<List<string>> GetDistinctDescriptionToListAsync();
        Task<BOMCuttingListConvertFile?> GetByCodeAsync(string code);
        Task<BaseResult<BOMCuttingListConvertFile>> ExportToExcelAsync(BaseParameter<BOMCuttingListConvertFile> BaseParameter);
        Task<BaseResult<BOMCuttingListCompareResult>> CompareExcelFilesAsync(Stream newFileStream, string newFileName, Stream referenceFileStream, string referenceFileName, long? carModelID = null, long? l1ID = null, string? selectedSuffix = null, long? selectedSuffixDataSourceID = null, string? selectedProject = null, string? selectedItem = null, string? selectedGroup = null);
        Task<BaseResult<BOMCuttingListConvertConvertResult>> ConvertExcelFileAsync(Stream fileStream, string fileName, long carModelID, string project, string item);
        Task<BaseResult<BOMCuttingListConvertFileSuggestionResult>> GetReferenceFileSuggestionsAsync(Stream newFileStream, string newFileName, long carModelID);
        (bool Success, string? ErrorMessage) ValidateDataSourceFile(Stream fileStream, string fileName);
    }
}
