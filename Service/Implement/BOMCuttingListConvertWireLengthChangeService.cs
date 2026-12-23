namespace Service.Implement
{
    public class BOMCuttingListConvertWireLengthChangeService : BaseService<BOMCuttingListConvertWireLengthChange, IBOMCuttingListConvertWireLengthChangeRepository>
    , IBOMCuttingListConvertWireLengthChangeService
    {
        private readonly IBOMCuttingListConvertWireLengthChangeRepository _BOMCuttingListConvertWireLengthChangeRepository;
        private readonly IWebHostEnvironment _WebHostEnvironment;

        public BOMCuttingListConvertWireLengthChangeService(
            IBOMCuttingListConvertWireLengthChangeRepository BOMCuttingListConvertWireLengthChangeRepository,
            IWebHostEnvironment webHostEnvironment)
            : base(BOMCuttingListConvertWireLengthChangeRepository)
        {
            _BOMCuttingListConvertWireLengthChangeRepository = BOMCuttingListConvertWireLengthChangeRepository;
            _WebHostEnvironment = webHostEnvironment;
        }

        public override BaseResult<BOMCuttingListConvertWireLengthChange> Save(BaseParameter<BOMCuttingListConvertWireLengthChange> BaseParameter)
        {
            var result = new BaseResult<BOMCuttingListConvertWireLengthChange>();
            var ValidationMessage = ValidateModel(BaseParameter?.BaseModel);

            if (!string.IsNullOrEmpty(ValidationMessage))
            {
                result.StatusCode = 400;
                result.Message = ValidationMessage;
                return result;
            }

            var IsDuplicateLeadNo = _BOMCuttingListConvertWireLengthChangeRepository
                .GetByCondition(o => o.LeadNo == BaseParameter.BaseModel.LeadNo && o.ID != BaseParameter.BaseModel.ID)
                .Any();

            if (IsDuplicateLeadNo)
            {
                result.StatusCode = 400;
                result.Message = "Wire Name này đã tồn tại.";
                return result;
            }

            return base.Save(BaseParameter);
        }

        public override async Task<BaseResult<BOMCuttingListConvertWireLengthChange>> SaveAsync(BaseParameter<BOMCuttingListConvertWireLengthChange> BaseParameter)
        {
            var result = new BaseResult<BOMCuttingListConvertWireLengthChange>();
            var ValidationMessage = ValidateModel(BaseParameter?.BaseModel);

            if (!string.IsNullOrEmpty(ValidationMessage))
            {
                result.StatusCode = 400;
                result.Message = ValidationMessage;
                return result;
            }

            var IsDuplicateLeadNo = await _BOMCuttingListConvertWireLengthChangeRepository
                .GetByCondition(o => o.LeadNo == BaseParameter.BaseModel.LeadNo && o.ID != BaseParameter.BaseModel.ID)
                .AnyAsync();

            if (IsDuplicateLeadNo)
            {
                result.StatusCode = 400;
                result.Message = "Wire Name này đã tồn tại.";
                return result;
            }

            return await base.SaveAsync(BaseParameter);
        }

        private static string ValidateModel(BOMCuttingListConvertWireLengthChange? Model)
        {
            if (Model == null)
            {
                return "Dữ liệu dây cần lưu không hợp lệ.";
            }

            Model.LeadNo = Model.LeadNo?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(Model.LeadNo))
            {
                return "Wire Name không được để trống.";
            }

            var DotIndex = Model.LeadNo.IndexOf('.');
            var CirNo = DotIndex >= 0 ? Model.LeadNo.Substring(0, DotIndex).Trim() : Model.LeadNo;
            Model.Cir_no = System.Text.RegularExpressions.Regex.Replace(CirNo, @"-\d+$", string.Empty);

            if (string.IsNullOrWhiteSpace(Model.Cir_no))
            {
                return "Không thể xác định Cir_no từ Wire Name.";
            }

            if (Model.LeadNo.Length > 255 || Model.Cir_no.Length > 200)
            {
                return "Wire Name tối đa 255 ký tự và Cir_no tối đa 200 ký tự.";
            }

            if (Model.OriginalLength <= 0 || Model.ChangedLength <= 0)
            {
                return "Original Length và Changed Length phải lớn hơn 0.";
            }

            if (Model.OriginalLength >= 1000000000000000m || Model.ChangedLength >= 1000000000000000m)
            {
                return "Chiều dài không được vượt quá giới hạn của cột decimal(18,3).";
            }

            if (Model.OriginalLength == Model.ChangedLength)
            {
                return "Original Length và Changed Length không được bằng nhau.";
            }

            return string.Empty;
        }
    }
}
