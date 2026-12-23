using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Newtonsoft.Json;
using RDData.Model;
using Microsoft.EntityFrameworkCore;
using Data.Model;
using Helper;

namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class ContactPersonController : BaseController<ContactPerson, IContactPersonService>
    {
        private readonly IContactPersonService _ContactPersonService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        private readonly Context.Context.Context _erpContext;

        public ContactPersonController(
            IContactPersonService ContactPersonService,
            IWebHostEnvironment WebHostEnvironment,
            Context.Context.Context erpContext) : base(ContactPersonService, WebHostEnvironment)
        {
            _ContactPersonService = ContactPersonService;
            _WebHostEnvironment = WebHostEnvironment;
            _erpContext = erpContext;
        }

        [HttpPost]
        [Route("GetAllToListAsync")]
        public override async Task<BaseResult<ContactPerson>> GetAllToListAsync()
        {
            var result = new BaseResult<ContactPerson>();
            try
            {
                string lang = "vi";
                if (Request.HasFormContentType)
                {
                    if (Request.Form.ContainsKey("lang"))
                    {
                        lang = Request.Form["lang"].ToString();
                    }
                    else if (Request.Form.ContainsKey("BaseParameter"))
                    {
                        try
                        {
                            var bp = JsonConvert.DeserializeObject<BaseParameter<ContactPerson>>(Request.Form["BaseParameter"]);
                            if (!string.IsNullOrEmpty(bp?.SearchString))
                            {
                                // if searchString passed lang
                            }
                        }
                        catch { }
                    }
                }

                var employees = await _ContactPersonService.GetAllActiveToListAsync();
                var departmentMap = await _ContactPersonService.GetDepartmentMapMultiLangAsync();

                foreach (var emp in employees)
                {
                    if (departmentMap.TryGetValue((int)emp.Id, out var dept))
                    {
                        emp.DepartmentName = lang switch
                        {
                            "en" => !string.IsNullOrEmpty(dept.Item2) ? dept.Item2 : dept.Item1,
                            "ko" => !string.IsNullOrEmpty(dept.Item3) ? dept.Item3 : dept.Item1,
                            _ => dept.Item1
                        };
                    }
                }

                result.List = employees;
                result.StatusCode = 200;
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }

        [HttpPost]
        [Route("GetAllActiveToListAsync")]
        public async Task<IActionResult> GetAllActiveToListAsync([FromForm] string lang = "vi")
        {
            try
            {
                var employees = await _ContactPersonService.GetAllActiveToListAsync();
                var departmentMap = await _ContactPersonService.GetDepartmentMapMultiLangAsync();

                var result = employees.Select(emp =>
                {
                    var dept = departmentMap.ContainsKey((int)emp.Id) ? departmentMap[(int)emp.Id] : ("", "", "");
                    var deptVn = dept.Item1;
                    var deptEn = dept.Item2;
                    var deptKr = dept.Item3;

                    var deptName = lang switch
                    {
                        "en" => !string.IsNullOrEmpty(deptEn) ? deptEn : deptVn,
                        "ko" => !string.IsNullOrEmpty(deptKr) ? deptKr : deptVn,
                        _ => deptVn
                    };

                    var posName = lang switch
                    {
                        "en" => !string.IsNullOrEmpty(emp.PositionEn) ? emp.PositionEn : emp.PositionVn,
                        "ko" => !string.IsNullOrEmpty(emp.PositionKr) ? emp.PositionKr : emp.PositionVn,
                        _ => emp.PositionVn ?? ""
                    };

                    return new
                    {
                        ID = emp.Id,
                        EmployeeCode = emp.EmployeeCode,
                        FullName = emp.FullName,
                        Name = emp.FullName,
                        department = deptName,
                        position = posName,
                        Email = emp.Email ?? "",
                        Phone = emp.Phone ?? "",
                        IsActive = emp.IsActive
                    };
                }).ToList();

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = ex.Message });
            }
        }

        [HttpPost]
        [Route("GetInactiveAssetHolders")]
        public async Task<IActionResult> GetInactiveAssetHolders([FromForm] string employeeCodes, [FromForm] string lang = "vi")
        {
            try
            {
                var codes = JsonConvert.DeserializeObject<List<string>>(employeeCodes ?? "[]") ?? new List<string>();
                codes = codes.Where(code => !string.IsNullOrWhiteSpace(code))
                    .Select(code => code.Trim())
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();
                if (codes.Count > 500)
                    return BadRequest(new { Message = "At most 500 employee codes may be resolved." });
                if (codes.Count == 0) return Ok(Array.Empty<object>());

                var companyId = GlobalHelper.CompanyID;
                var holderCodes = await _erpContext.EAMAsset.AsNoTracking()
                    .Where(asset => asset.Active == true
                        && asset.Status != null
                        && asset.Status.ToLower() == "in_use"
                        && asset.CurrentUserID != null
                        && (companyId == null || companyId <= 0 || asset.CompanyID == companyId)
                        && codes.Select(code => code.ToUpper()).Contains(asset.CurrentUserID.ToUpper()))
                    .Select(asset => asset.CurrentUserID!)
                    .Distinct()
                    .ToListAsync();
                if (holderCodes.Count == 0) return Ok(Array.Empty<object>());

                var people = await _ContactPersonService.GetByEmployeeCodesAsync(holderCodes);
                var departmentMap = await _ContactPersonService.GetDepartmentMapMultiLangAsync();
                var result = people.Select(person =>
                {
                    var dept = departmentMap.TryGetValue((int)person.Id, out var localizedDepartment)
                        ? localizedDepartment : ("", "", "");
                    return new
                    {
                        ID = person.Id,
                        EmployeeCode = person.EmployeeCode,
                        FullName = person.FullName,
                        IsActive = person.IsActive,
                        department = lang switch
                        {
                            "en" => !string.IsNullOrEmpty(dept.Item2) ? dept.Item2 : dept.Item1,
                            "ko" => !string.IsNullOrEmpty(dept.Item3) ? dept.Item3 : dept.Item1,
                            _ => dept.Item1
                        },
                        position = lang switch
                        {
                            "en" => !string.IsNullOrEmpty(person.PositionEn) ? person.PositionEn : person.PositionVn,
                            "ko" => !string.IsNullOrEmpty(person.PositionKr) ? person.PositionKr : person.PositionVn,
                            _ => person.PositionVn ?? ""
                        }
                    };
                }).ToList();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = ex.Message });
            }
        }

        [HttpPost]
        [Route("GetDepartmentsToListAsync")]
        public async Task<IActionResult> GetDepartmentsToListAsync([FromForm] string lang = "vi")
        {
            try
            {
                var departments = await _ContactPersonService.GetDepartmentsToListAsync();

                var result = departments.Select(d =>
                {
                    var name = lang switch
                    {
                        "en" => !string.IsNullOrEmpty(d.NameEn) ? d.NameEn : d.NameVn,
                        "ko" => !string.IsNullOrEmpty(d.NameKr) ? d.NameKr : d.NameVn,
                        _ => d.NameVn
                    };
                    return new
                    {
                        ID = d.Id,
                        Code = d.Code,
                        NameVn = d.NameVn,
                        NameEn = d.NameEn,
                        NameKr = d.NameKr,
                        Name = name,
                        ParentId = d.ParentId,
                        DepartmentType = d.DepartmentType,
                        SortOrder = d.SortOrder,
                        IsActive = d.IsActive
                    };
                }).ToList();

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = ex.Message });
            }
        }

        [HttpPost]
        [Route("SoftDelete")]
        public async Task<IActionResult> SoftDelete([FromForm] long id)
        {
            try
            {
                await _ContactPersonService.SoftDeleteAsync(id);
                return Ok(new { StatusCode = 200, Message = "Deleted" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = ex.Message });
            }
        }
    }
}
