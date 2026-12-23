using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Service.Interface;
using Service.Model;

namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class HRMChamCongTongHopController : ControllerBase
    {
        private readonly IHRMChamCongTongHopService _service;

        public HRMChamCongTongHopController(IHRMChamCongTongHopService service)
        {
            _service = service;
        }


        [HttpPost]
        [Route("GetByCompanyID_CategoryHRMPhongBanID_DateAsyncToList")]
        public async Task<BaseResult<HRMChamCongTongHop>> GetByCompanyID_CategoryHRMPhongBanID_DateAsyncToList()
        {
            var result = new BaseResult<HRMChamCongTongHop>();
            try
            {
                var parameter = JsonConvert.DeserializeObject<BaseParameter<HRMChamCongTongHop>>(
                    Request.Form["BaseParameter"]);
                if (parameter == null)
                {
                    result.StatusCode = 400;
                    result.Message = "BaseParameter is required.";
                    return result;
                }

                return await _service.GetByCompanyID_CategoryHRMPhongBanID_DateAsyncToList(parameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
                return result;
            }
        }

        [HttpPost]
        [Route("GetByCompanyID_CategoryHRMPhongBanID_MonthAsyncToList")]
        public async Task<BaseResult<HRMChamCongTongHop>> GetByCompanyID_CategoryHRMPhongBanID_MonthAsyncToList()
        {
            var result = new BaseResult<HRMChamCongTongHop>();
            try
            {
                var parameter = JsonConvert.DeserializeObject<BaseParameter<HRMChamCongTongHop>>(
                    Request.Form["BaseParameter"]);
                if (parameter == null)
                {
                    result.StatusCode = 400;
                    result.Message = "BaseParameter is required.";
                    return result;
                }

                return await _service.GetByCompanyID_CategoryHRMPhongBanID_MonthAsyncToList(parameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
                return result;
            }
        }

        [HttpPost]
        [Route("GetByCompanyID_CategoryHRMPhongBanID_DateAsyncToExcel")]
        public async Task<BaseResult<HRMChamCongTongHop>> GetByCompanyID_CategoryHRMPhongBanID_DateAsyncToExcel()
        {
            var result = new BaseResult<HRMChamCongTongHop>();
            try
            {
                var parameter = JsonConvert.DeserializeObject<BaseParameter<HRMChamCongTongHop>>(
                    Request.Form["BaseParameter"]);
                if (parameter == null)
                {
                    result.StatusCode = 400;
                    result.Message = "BaseParameter is required.";
                    return result;
                }

                return await _service.GetByCompanyID_CategoryHRMPhongBanID_DateAsyncToExcel(parameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
                return result;
            }
        }
    }
}
