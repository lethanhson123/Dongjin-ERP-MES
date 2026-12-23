namespace Service.Implement
{
    public class MembershipContactService : BaseService<MembershipContact, IMembershipContactRepository>
    , IMembershipContactService
    {
        private readonly IMembershipContactRepository _MembershipContactRepository;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public MembershipContactService(IMembershipContactRepository MembershipContactRepository, IWebHostEnvironment webHostEnvironment) : base(MembershipContactRepository)
        {
            _MembershipContactRepository = MembershipContactRepository;
            _WebHostEnvironment = webHostEnvironment;
        }

        public virtual void InitializationSave(T model)
        {
            BaseInitialization(model);
        }

        public virtual void BaseInitialization(T model)
        {
            
        }
    }
}
