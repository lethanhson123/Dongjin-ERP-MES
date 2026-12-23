namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class EAMLookupCategoryController : BaseController<EAMLookupCategory, IEAMLookupCategoryService>
    {
        private readonly IEAMLookupCategoryService _EAMLookupCategoryService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public EAMLookupCategoryController(IEAMLookupCategoryService EAMLookupCategoryService, IWebHostEnvironment WebHostEnvironment) : base(EAMLookupCategoryService, WebHostEnvironment)
        {
            _EAMLookupCategoryService = EAMLookupCategoryService;
            _WebHostEnvironment = WebHostEnvironment;
        }

        [HttpPost]
        [Route("CreateCategory")]
        public BaseResult<EAMLookupCategory> CreateCategory([FromForm] string key, [FromForm] string label, [FromForm] int sortOrder = 10, [FromForm] string? nameKr = null, [FromForm] string? nameEn = null, [FromForm] long? parentId = null)
        {
            var result = new BaseResult<EAMLookupCategory>();
            try
            {
                if (string.IsNullOrWhiteSpace(key) || string.IsNullOrWhiteSpace(label))
                {
                    result.StatusCode = 400;
                    result.Message = "Key and Label are required";
                    return result;
                }

                if (parentId.HasValue)
                {
                    var parentResult = _EAMLookupCategoryService.GetByID(new BaseParameter<EAMLookupCategory> { ID = parentId.Value });
                    if (parentResult == null || parentResult.BaseModel == null || parentResult.BaseModel.ID == 0)
                    {
                        result.StatusCode = 400;
                        result.Message = "Parent category not found";
                        return result;
                    }
                }

                var entity = new EAMLookupCategory
                {
                    Code = key.Trim(),
                    Name = label.Trim(),
                    NameKr = string.IsNullOrWhiteSpace(nameKr) ? null : nameKr.Trim(),
                    NameEn = string.IsNullOrWhiteSpace(nameEn) ? null : nameEn.Trim(),
                    SortOrder = sortOrder,
                    Active = true,
                    ParentID = parentId
                };

                var baseParam = new BaseParameter<EAMLookupCategory>
                {
                    BaseModel = entity
                };
                result = _EAMLookupCategoryService.Save(baseParam);
                result.Message = "Category added successfully";
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }
    }
}
