namespace Data.Model
{
    /// <summary>
    /// AI tool catalog used to control which tools can be invoked.
    /// Maps to the existing ERP table AITool.
    /// </summary>
    public partial class AITool : BaseModel
    {
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? Person { get; set; }
    }
}
