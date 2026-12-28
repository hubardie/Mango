using Mango.Web.Models;
using Mango.Web.Models.Dtos;
using Mango.Web.Services.IServices;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Mango.Web.Controllers
{
    public class CouponController : Controller
    {
        private readonly ICouponService _couponService;
        public CouponController(ICouponService couponService)
        {
            _couponService = couponService;
        }           
        public async Task<IActionResult> CouponIndex()
        {
            List<CouponDto>? list = new();
            ResponseDto responseDto = await _couponService.GetAllCouponsAsync();
            if (responseDto != null && responseDto.IsSuccess)
            {
                list = responseDto.GetResult<List<CouponDto>>();
            }
            else 
            {
                TempData["error"] = responseDto?.ErrorMessages;
            }
            return View(list);
        }
        public async Task<IActionResult> CouponCreate()
        {
   
            return View();
        }
        public async Task<IActionResult> CouponDelete(int couponId)
        {
   
            return View();
        }
    }
}
