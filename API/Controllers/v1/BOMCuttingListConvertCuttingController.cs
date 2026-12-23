namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class BOMCuttingListConvertCuttingController : BaseController<BOMCuttingListConvertCutting, IBOMCuttingListConvertCuttingService>
    {
        private readonly IBOMCuttingListConvertCuttingService _BOMCuttingListConvertCuttingService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public BOMCuttingListConvertCuttingController(IBOMCuttingListConvertCuttingService BOMCuttingListConvertCuttingService, IWebHostEnvironment WebHostEnvironment) : base(BOMCuttingListConvertCuttingService, WebHostEnvironment)
        {
            _BOMCuttingListConvertCuttingService = BOMCuttingListConvertCuttingService;
            _WebHostEnvironment = WebHostEnvironment;
        }

        // Lấy danh sách Cutting list lọc theo CarModelID (ParentID) và SearchString
        [HttpPost]
        [Route("GetByParentID_SearchStringToListAsync")]
        public virtual async Task<BaseResult<BOMCuttingListConvertCutting>> GetByParentID_SearchStringToListAsync()
        {
            var result = new BaseResult<BOMCuttingListConvertCutting>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOMCuttingListConvertCutting>>(Request.Form["BaseParameter"]);
                var query = _BOMCuttingListConvertCuttingService.GetByCondition(o => o.Active == true);

                if (BaseParameter.ParentID.HasValue && BaseParameter.ParentID.Value > 0)
                {
                    query = query.Where(o => o.ParentID == BaseParameter.ParentID.Value);
                }

                if (!string.IsNullOrEmpty(BaseParameter.SearchString))
                {
                    string keyword = BaseParameter.SearchString.Trim();
                    query = query.Where(o =>
                        (o.Step1 != null && o.Step1.Contains(keyword)) ||
                        (o.Step2 != null && o.Step2.Contains(keyword)) ||
                        (o.Step3 != null && o.Step3.Contains(keyword)) ||
                        (o.Step4 != null && o.Step4.Contains(keyword)) ||
                        (o.LeadNo != null && o.LeadNo.Contains(keyword)) ||
                        (o.CombinationLeadNo != null && o.CombinationLeadNo.Contains(keyword)) ||
                        (o.Project != null && o.Project.Contains(keyword)) ||
                        (o.Item != null && o.Item.Contains(keyword)) ||
                        (o.Group != null && o.Group.Contains(keyword)) ||
                        (o.Wire != null && o.Wire.Contains(keyword)) ||
                        (o.Color != null && o.Color.Contains(keyword)) ||
                        (o.WPartNo != null && o.WPartNo.Contains(keyword)) ||
                        (o.WRNo != null && o.WRNo.Contains(keyword)) ||
                        (o.Term1 != null && o.Term1.Contains(keyword)) ||
                        (o.Term2 != null && o.Term2.Contains(keyword)) ||
                        (o.Tube1 != null && o.Tube1.Contains(keyword)) ||
                        (o.Tube2 != null && o.Tube2.Contains(keyword)) ||
                        (o.Tape != null && o.Tape.Contains(keyword))
                    );
                }

                result.List = await query.OrderBy(o => o.SortOrder).ThenBy(o => o.ID).ToListAsync();

                // Tính toán thống kê Max SP/ST và số khuyết theo toàn bộ dòng xe (ParentID)
                if (BaseParameter.ParentID.HasValue && BaseParameter.ParentID.Value > 0)
                {
                    long parentID = BaseParameter.ParentID.Value;
                    var stepRawList = await _BOMCuttingListConvertCuttingService
                        .GetByCondition(o => o.Active == true && o.ParentID == parentID)
                        .Select(o => new { o.Step1, o.Step2, o.Step3, o.Step4 })
                        .ToListAsync();

                    var spSet = new HashSet<int>();
                    var stSet = new HashSet<int>();
                    var regexSP = new System.Text.RegularExpressions.Regex(@"\bSP(\d+)", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                    var regexST = new System.Text.RegularExpressions.Regex(@"\bST(\d+)", System.Text.RegularExpressions.RegexOptions.IgnoreCase);

                    foreach (var row in stepRawList)
                    {
                        string[] steps = { row.Step1, row.Step2, row.Step3, row.Step4 };
                        foreach (var step in steps)
                        {
                            if (string.IsNullOrWhiteSpace(step)) continue;

                            var matchSP = regexSP.Match(step);
                            if (matchSP.Success && int.TryParse(matchSP.Groups[1].Value, out int numSP) && numSP > 0)
                            {
                                spSet.Add(numSP);
                            }

                            var matchST = regexST.Match(step);
                            if (matchST.Success && int.TryParse(matchST.Groups[1].Value, out int numST) && numST > 0)
                            {
                                stSet.Add(numST);
                            }
                        }
                    }

                    int maxSP = spSet.Count > 0 ? spSet.Max() : 0;
                    var missingSP = new List<int>();
                    for (int i = 1; i < maxSP; i++)
                    {
                        if (!spSet.Contains(i))
                        {
                            missingSP.Add(i);
                        }
                    }

                    int maxST = stSet.Count > 0 ? stSet.Max() : 0;
                    var missingST = new List<int>();
                    for (int i = 1; i < maxST; i++)
                    {
                        if (!stSet.Contains(i))
                        {
                            missingST.Add(i);
                        }
                    }

                    var statDto = new
                    {
                        MaxSP = maxSP,
                        MissingSP = missingSP,
                        MissingSPText = missingSP.Count > 0 ? string.Join(", ", missingSP.Select(n => "SP" + n)) : "",
                        MaxST = maxST,
                        MissingST = missingST,
                        MissingSTText = missingST.Count > 0 ? string.Join(", ", missingST.Select(n => "ST" + n)) : ""
                    };

                    result.Note = JsonConvert.SerializeObject(statDto);
                }
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }

        [HttpPost]
        [Route("GetDistinctSuffixByParentIDToListAsync")]
        public virtual async Task<IActionResult> GetDistinctSuffixByParentIDToListAsync()
        {
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<BOMCuttingListConvertCutting>>(Request.Form["BaseParameter"]);
                if (BaseParameter == null || !BaseParameter.ParentID.HasValue || BaseParameter.ParentID.Value <= 0)
                {
                    return Ok(new { Success = false, Error = "Vui lòng chọn Car Model hợp lệ!", Data = new List<BOMCuttingListCompareSuffixOption>() });
                }

                var ListSuffix = await _BOMCuttingListConvertCuttingService
                    .GetDistinctSuffixByParentIDToListAsync(BaseParameter.ParentID.Value);
                return Ok(new { Success = true, Data = ListSuffix });
            }
            catch (Exception ex)
            {
                return Ok(new { Success = false, Error = ex.Message, Data = new List<BOMCuttingListCompareSuffixOption>() });
            }
        }

        // Xuất trực tiếp file Data Source dưới dạng luồng byte (MemoryStream) theo CarModelID
        [HttpPost]
        [Route("ExportDataSourceToExcelStreamAsync")]
        public virtual async Task<IActionResult> ExportDataSourceToExcelStreamAsync()
        {
            try
            {
                long carModelID = 0;
                if (Request.HasFormContentType && Request.Form.ContainsKey("BaseParameter"))
                {
                    var baseParameter = JsonConvert.DeserializeObject<BaseParameter<BOMCuttingListConvertCutting>>(Request.Form["BaseParameter"]);
                    if (baseParameter != null && baseParameter.ParentID.HasValue)
                    {
                        carModelID = baseParameter.ParentID.Value;
                    }
                }

                if (carModelID <= 0)
                {
                    return BadRequest(new { Message = "Vui lòng chọn Car Model hợp lệ!" });
                }

                var (fileBytes, fileName) = await _BOMCuttingListConvertCuttingService.ExportDataSourceToExcelStreamAsync(carModelID);

                // Expose header Content-Disposition để client Angular có thể đọc chính xác tên file nếu cần
                Response.Headers.Append("Access-Control-Expose-Headers", "Content-Disposition");
                Response.Headers.Append("Content-Disposition", $"attachment; filename=\"{fileName}\"");

                return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = ex.Message });
            }
        }

        [HttpPost]
        [RequestSizeLimit(512 * 1024 * 1024)]
        [Route("ExportConvertTabResultToExcelStreamAsync")]
        public virtual async Task<IActionResult> ExportConvertTabResultToExcelStreamAsync()
        {
            try
            {
                if (!long.TryParse(Request.Form["carModelID"], out long carModelID) || carModelID <= 0)
                {
                    return BadRequest(new { Message = "Vui lòng chọn Car Model hợp lệ!" });
                }

                string l1Code = Request.Form["l1Code"].ToString();
                string resultDataJson = Request.Form["resultData"].ToString();
                var resultData = string.IsNullOrWhiteSpace(resultDataJson)
                    ? null
                    : JsonConvert.DeserializeObject<List<Dictionary<string, object?>>>(resultDataJson);

                var (fileBytes, fileName) = await _BOMCuttingListConvertCuttingService
                    .ExportConvertTabResultToExcelStreamAsync(carModelID, l1Code, resultData);

                Response.Headers.Append("Access-Control-Expose-Headers", "Content-Disposition");
                Response.Headers.Append("Content-Disposition", $"attachment; filename=\"{fileName}\"");

                return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = ex.Message });
            }
        }

        // Xuất toàn bộ kết quả và chỉ bổ sung cột L1 mới khi mã chưa tồn tại trong Car Model.
        [HttpPost]
        [Route("ExportCompareResultToExcelStreamAsync")]
        public virtual async Task<IActionResult> ExportCompareResultToExcelStreamAsync()
        {
            try
            {
                long carModelID = 0;
                string newFilePartNo = string.Empty;
                var cuttingIDs = new List<long>();
                var newCreatedWires = new List<Dictionary<string, object?>>();

                if (Request.HasFormContentType && Request.Form.ContainsKey("BaseParameter"))
                {
                    var baseParameter = JsonConvert.DeserializeObject<BaseParameter<BOMCuttingListConvertCutting>>(Request.Form["BaseParameter"]);
                    if (baseParameter != null)
                    {
                        carModelID = baseParameter.ParentID ?? 0;
                        newFilePartNo = baseParameter.Code?.Trim() ?? string.Empty;
                        cuttingIDs = baseParameter.ListID ?? new List<long>();
                        newCreatedWires = baseParameter.NewCreatedWires ?? new List<Dictionary<string, object?>>();
                    }
                }

                if (carModelID <= 0)
                {
                    return BadRequest(new { Message = "Vui lòng chọn Car Model hợp lệ!" });
                }

                var (fileBytes, fileName) = await _BOMCuttingListConvertCuttingService
                    .ExportCompareResultToExcelStreamAsync(carModelID, newFilePartNo, cuttingIDs, newCreatedWires);

                Response.Headers.Append("Access-Control-Expose-Headers", "Content-Disposition");
                Response.Headers.Append("Content-Disposition", $"attachment; filename=\"{fileName}\"");

                return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = ex.Message });
            }
        }
    }
}
