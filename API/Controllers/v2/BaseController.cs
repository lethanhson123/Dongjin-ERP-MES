namespace API.Controllers.v2
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class BaseController<T, TBaseService> : Controller
        where T : Data.Model.BaseModel
        where TBaseService : Service.Interface.IBaseService<T>
    {
        private readonly TBaseService _BaseService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public BaseController(TBaseService baseService
            , IWebHostEnvironment WebHostEnvironment)
        {
            _BaseService = baseService;
            _WebHostEnvironment = WebHostEnvironment;
        }
        //[HttpPost]
        //[Route("GetYearList")]
        //public virtual BaseResult<T> GetYearList()
        //{
        //    var result = new BaseResult<T>();
        //    try
        //    {
        //        result.List = new List<T>();
        //        var item = (T)Activator.CreateInstance(typeof(T));
        //        item.Name = "All";
        //        item.SortOrder = 0;
        //        result.List.Add(item);
        //        for (var i = GlobalHelper.YearBegin; i < GlobalHelper.YearEnd; i++)
        //        {
        //            item = (T)Activator.CreateInstance(typeof(T));
        //            item.Name = i.ToString();
        //            item.SortOrder = i;
        //            result.List.Add(item);
        //        }
        //        result.StatusCode = 200;
        //    }
        //    catch (Exception ex)
        //    {
        //        result.StatusCode = 500;
        //        result.Message = ex.Message;
        //    }
        //    return result;
        //}
        //[HttpPost]
        //[Route("GetMonthList")]
        //public virtual BaseResult<T> GetMonthList()
        //{
        //    var result = new BaseResult<T>();
        //    try
        //    {
        //        result.List = new List<T>();
        //        for (var i = 0; i < 13; i++)
        //        {
        //            var item = (T)Activator.CreateInstance(typeof(T));
        //            if (i == 0)
        //            {
        //                item.Name = "All";
        //            }
        //            else
        //            {
        //                item.Name = i.ToString();
        //                if (i < 10)
        //                {
        //                    item.Name = "0" + item.Name;
        //                }
        //            }
        //            item.SortOrder = i;
        //            result.List.Add(item);
        //        }
        //        result.StatusCode = 200;
        //    }
        //    catch (Exception ex)
        //    {
        //        result.StatusCode = 500;
        //        result.Message = ex.Message;
        //    }
        //    return result;
        //}
        //[HttpPost]
        //[Route("GetDayList")]
        //public virtual BaseResult<T> GetDayList()
        //{
        //    var result = new BaseResult<T>();
        //    try
        //    {
        //        result.List = new List<T>();
        //        for (var i = 0; i < 32; i++)
        //        {
        //            var item = (T)Activator.CreateInstance(typeof(T));
        //            if (i == 0)
        //            {
        //                item.Name = "All";
        //            }
        //            else
        //            {
        //                item.Name = i.ToString();
        //                if (i < 10)
        //                {
        //                    item.Name = "0" + item.Name;
        //                }
        //            }
        //            item.SortOrder = i;
        //            result.List.Add(item);
        //        }
        //        result.StatusCode = 200;
        //    }
        //    catch (Exception ex)
        //    {
        //        result.StatusCode = 500;
        //        result.Message = ex.Message;
        //    }
        //    return result;
        //}
    }
}
