namespace Service.Model
{
    public sealed class ZKTecoBatchSyncResult
    {
        public int Inserted { get; set; }
        public int Updated { get; set; }
        public int Skipped { get; set; }
    }
}
