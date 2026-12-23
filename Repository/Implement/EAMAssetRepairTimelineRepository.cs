namespace Repository.Implement
{
    public class EAMAssetRepairTimelineRepository : BaseRepository<EAMAssetRepairTimeline>, IEAMAssetRepairTimelineRepository
    {
        public EAMAssetRepairTimelineRepository(Context.Context.Context context) : base(context)
        {
        }
    }
}
