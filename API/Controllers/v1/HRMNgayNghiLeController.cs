using Data.Model;
using Microsoft.AspNetCore.Mvc;
using Service.Interface;
using Service.Model;

namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class HRMNgayNghiLeController : BaseController<HRMNgayNghiLe, IHRMNgayNghiLeService>
    {
        private readonly IHRMNgayNghiLeService _service;

        public HRMNgayNghiLeController(IHRMNgayNghiLeService service, IWebHostEnvironment environment)
            : base(service, environment)
        {
            _service = service;
        }

        [HttpGet("GetByCompanyIDAndYear")]
        public async Task<BaseResult<HRMNgayNghiLe>> GetByCompanyIDAndYear([FromQuery] long companyID, [FromQuery] int year)
        {
            if (companyID <= 0 || year < 1900 || year > 9999)
                return new BaseResult<HRMNgayNghiLe> { StatusCode = 400, Message = "CompanyID and a valid year are required." };
            return await _service.GetByCompanyIDAndYearAsync(companyID, year);
        }

        [HttpGet("GetByCompanyIDAndYearAndEmpty")]
        public async Task<BaseResult<HRMNgayNghiLe>> GetByCompanyIDAndYearAndEmpty([FromQuery] long companyID, [FromQuery] int year)
        {
            if (companyID <= 0 || year < 1900 || year > 9999)
                return new BaseResult<HRMNgayNghiLe> { StatusCode = 400, Message = "CompanyID and a valid year are required." };
            return await _service.GetByCompanyIDAndYearAndEmptyAsync(companyID, year);
        }
    }
}
