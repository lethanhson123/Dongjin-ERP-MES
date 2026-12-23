namespace Helper.Model
{
    public class DeepLTranslation
    {
        public string? detected_source_language { get; set; }
        public string? text { get; set; }
    }
    public class DeepLRespond
    {
        public List<DeepLTranslation>? translations { get; set; }
    }
}
