namespace Data.Model
{
    public partial class EAMLookupCategory : BaseModel
    {
        public string? NameKr { get; set; }
        public string? NameEn { get; set; }
        /// <summary>
        /// Marks this category as an Asset Group (used for grouping assets).
        /// Frontend uses this flag to populate group dropdowns instead of hardcoding Code.
        /// </summary>
        public bool IsGroup { get; set; }
        public EAMLookupCategory()
        {
            Active = true;
        }
    }
}
