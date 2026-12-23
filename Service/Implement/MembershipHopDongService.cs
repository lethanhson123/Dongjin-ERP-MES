namespace Service.Implement
{
    public class MembershipHopDongService : BaseService<MembershipHopDong, IMembershipHopDongRepository>
    , IMembershipHopDongService
    {
        private readonly IMembershipHopDongRepository _MembershipHopDongRepository;
        public MembershipHopDongService(IMembershipHopDongRepository MembershipHopDongRepository) : base(MembershipHopDongRepository)
        {
            _MembershipHopDongRepository = MembershipHopDongRepository;
        }
        public override void InitializationSave(MembershipHopDong model)
        {
            BaseInitialization(model);
            model.SalaryDay = model.Salary / model.Day;
            model.SalaryHour = model.SalaryDay / model.Day;
        }
    }
}

