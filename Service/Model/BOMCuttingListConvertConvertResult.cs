namespace Service.Model
{
    public class BOMCuttingListConvertConvertResult
    {
        public string L1Code { get; set; } = string.Empty;
        public List<Dictionary<string, object?>> ResultData { get; set; } = new List<Dictionary<string, object?>>();
    }
}
