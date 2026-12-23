using Data.Model;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Service.Interface;

namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class EAMToolSeqController : BaseController<EAMToolSeq, IEAMToolSeqService>
    {
        private readonly IEAMToolSeqService _service;

        public EAMToolSeqController(IEAMToolSeqService service, IWebHostEnvironment environment) : base(service, environment)
        {
            _service = service;
        }

        [HttpPost]
        [Route("GetFiltered")]
        public async Task<BaseResult<EAMToolSeq>> GetFiltered()
        {
            var parameter = JsonConvert.DeserializeObject<BaseParameter<EAMToolSeq>>(Request.Form["BaseParameter"])
                ?? new BaseParameter<EAMToolSeq>();
            return await _service.GetFilteredToListAsync(parameter);
        }

        [HttpPost]
        [Route("SaveAsync")]
        public override async Task<BaseResult<EAMToolSeq>> SaveAsync()
        {
            var parameter = JsonConvert.DeserializeObject<BaseParameter<EAMToolSeq>>(Request.Form["BaseParameter"])
                ?? new BaseParameter<EAMToolSeq>();
            return await _service.SaveAsync(parameter);
        }

        [HttpPost]
        [Route("DeleteFromMes")]
        public async Task<BaseResult<EAMToolSeq>> DeleteFromMes()
        {
            _ = long.TryParse(Request.Form["ID"].ToString(), out var id);
            _ = long.TryParse(Request.Form["CompanyID"].ToString(), out var companyId);
            return await _service.DeleteFromMesAsync(id, companyId > 0 ? companyId : null);
        }

        [HttpPost]
        [Route("Delete")]
        public async Task<BaseResult<EAMToolSeq>> Delete()
        {
            _ = long.TryParse(Request.Form["ID"].ToString(), out var id);
            _ = long.TryParse(Request.Form["CompanyID"].ToString(), out var companyId);
            return await _service.DeleteSoftAsync(id, companyId > 0 ? companyId : null);
        }
    }
}
