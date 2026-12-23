namespace Service.Interface
{
    public interface IBOMCuttingListConvertCuttingService : IBaseService<BOMCuttingListConvertCutting>
    {
        Task<List<BOMCuttingListCompareSuffixOption>> GetDistinctSuffixByParentIDToListAsync(long carModelID);
        Task<int> SyncFromExcelStreamAsync(Stream stream, long fileID, long carModelID, string carModelName, long? membershipID);
        Task<(byte[] FileBytes, string FileName)> ExportDataSourceToExcelStreamAsync(long carModelID);
        Task<(byte[] FileBytes, string FileName)> ExportConvertTabResultToExcelStreamAsync(long carModelID, string l1Code, List<Dictionary<string, object?>>? resultData);
        Task<(byte[] FileBytes, string FileName)> ExportCompareResultToExcelStreamAsync(long carModelID, string newFilePartNo, List<long> cuttingIDs, List<Dictionary<string, object?>>? newCreatedWires = null);
        Task<List<Dictionary<string, object?>>> BuildResultDataAsync(long? carModelID, long? l1ID, string? newFilePartNo, string? selectedL1Code, List<Dictionary<string, object>>? referenceFileData = null, HashSet<long>? solutionCuttingIdSet = null, List<Dictionary<string, object>>? newFileErrorRows = null);
        Task<(List<Dictionary<string, object?>> SolutionRows, HashSet<long> MatchedCuttingIdSet, List<BOMCuttingListCompareSuffixOption> DistinctSuffixes, string? SampleCircuitNo)> BuildSolutionDataAsync(long? carModelID, List<Dictionary<string, object>>? newFileErrorRows, string? selectedSuffix = null, long? selectedSuffixDataSourceID = null, string? selectedProject = null, string? selectedItem = null, string? selectedGroup = null);
        Task<List<Dictionary<string, object?>>> BuildConvertDataAsync(long carModelID, string project, string item, List<Dictionary<string, object>> fileRows);
    }
}
