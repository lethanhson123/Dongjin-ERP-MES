namespace Service.Model
{
    public class BOMCuttingListConvertFileSuggestionResult
    {
        public string NewPartNo { get; set; } = string.Empty;
        public int NewWireCount { get; set; }
        public List<BOMCuttingListConvertL1Suggestion> Suggestions { get; set; } = new List<BOMCuttingListConvertL1Suggestion>();
    }

    public class BOMCuttingListConvertL1Suggestion
    {
        public long L1ID { get; set; }
        public string L1Code { get; set; } = string.Empty;
        public int WireCount { get; set; }
        public int Delta { get; set; }
        public int AbsDelta { get; set; }
        public bool IsMatchPrefix8 { get; set; }
    }
}
