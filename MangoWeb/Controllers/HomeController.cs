using Mango.Web.Models;
using Mango.Web.Models.Dtos;
using Mango.Web.Services.IServices;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Mango.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ICouponService _couponService;
        public HomeController(ICouponService couponService)
        {
            _couponService = couponService;
        }
        public async Task<IActionResult> Index()
        {
            ResponseDto responseDto = await _couponService.GetAllCouponsAsync();
            if(responseDto != null && responseDto.IsSuccess)
            {
                List<CouponDto>? list = JsonConvert.DeserializeObject<List<CouponDto>>(Convert.ToString(responseDto.Result)!);
     
            }   
                return View();

        }
    }
}