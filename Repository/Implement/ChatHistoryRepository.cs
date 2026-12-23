namespace Repository.Implement
{
    public class ChatHistoryRepository : BaseRepository<ChatHistory>
    , IChatHistoryRepository
    {
        private readonly Context.Context.Context _context;
        public ChatHistoryRepository(Context.Context.Context context) : base(context)
        {
            _context = context;
        }
    }
}

