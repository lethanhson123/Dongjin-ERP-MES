namespace Data.Model
{
    /// <summary>
    /// Associates an AI tool with the application menu required to invoke it.
    /// Maps to the existing ERP table AIToolMenuPermission.
    /// </summary>
    public partial class AIToolMenuPermission : BaseModel
    {
        public long? AIToolID { get; set; }
        public string? AIToolName { get; set; }
        public long? ApplicationID { get; set; }
        public string? ApplicationName { get; set; }
        public long? CategoryMenuID { get; set; }
        public string? CategoryMenuName { get; set; }
    }
}
