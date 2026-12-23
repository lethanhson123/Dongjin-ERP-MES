namespace Data.Model
{
    public partial class ChatHistory : BaseModel
    {
        public List<ChatMembership>? ListChatMembership { get; set; } = new List<ChatMembership>();
        public ChatHistory()
        {
            UpdateDate = new DateTime();
        }
    }
}

