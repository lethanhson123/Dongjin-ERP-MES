namespace Repository.Implement
{
    public class ChatRepository : BaseRepository<Chat>
    , IChatRepository
    {
        private readonly Context.Context.Context _context;
        public ChatRepository(Context.Context.Context context) : base(context)
        {
            _context = context;
        }
    }
}

