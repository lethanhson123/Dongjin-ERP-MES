namespace Repository.Implement
{
    public class MachineFileRepository : BaseRepository<MachineFile>
    , IMachineFileRepository
    {
        private readonly Context.Context.Context _context;
        public MachineFileRepository(Context.Context.Context context) : base(context)
        {
            _context = context;
        }
    }
}

