namespace Service.Implement
{
    public class HRMMayChamCongService : BaseService<HRMMayChamCong, IHRMMayChamCongRepository>
    , IHRMMayChamCongService
    {
        private readonly IHRMMayChamCongRepository _HRMMayChamCongRepository;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public HRMMayChamCongService(IHRMMayChamCongRepository HRMMayChamCongRepository
            , IWebHostEnvironment webHostEnvironment
            ) : base(HRMMayChamCongRepository)
        {
            _HRMMayChamCongRepository = HRMMayChamCongRepository;
            _WebHostEnvironment = webHostEnvironment;
        }
        public override void InitializationSave(HRMMayChamCong model)
        {
            BaseInitialization(model);
            model.CompanyID = model.CompanyID ?? GlobalHelper.CompanyID;
            model.SortOrder = model.SortOrder ?? 1;
            model.Active = model.Active ?? true;
            model.Code = model.Code ?? GlobalHelper.InitializationDateTimeCode + GlobalHelper.InitializationGUICode;
            model.Name = model.Name ?? GlobalHelper.InitializationString;
            model.Display = model.Display ?? model.Name;
        }
    }
}
