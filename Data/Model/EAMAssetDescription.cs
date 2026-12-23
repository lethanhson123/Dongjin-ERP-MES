namespace Data.Model
{
    public partial class EAMAssetDescription : BaseModel
    {
        public long? AssetID { get; set; }
        /// <summary>
        /// FK to EAMLookupItem.ID where Category = 'description_type'.
        /// </summary>
        public long? DetailTypeID { get; set; }
        /// <summary>
        /// Cached display name of the detail type (populated from EAMLookupItem).
        /// </summary>
        public string? DetailTypeName { get; set; }
        /// <summary>
        /// Giá trị của loại thông tin chi tiết (IP, MAC, S/N, thông số kỹ thuật...).
        /// </summary>
        public string? Value { get; set; }
        public EAMAssetDescription()
        {
            Active = true;
        }
    }
}
