namespace Repository.Implement
{
    public class EAMToolSeqRepository : BaseRepository<EAMToolSeq>, IEAMToolSeqRepository
    {
        public EAMToolSeqRepository(Context.Context.Context context) : base(context)
        {
        }
    }
}
