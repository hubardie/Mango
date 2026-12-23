using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mango.CouponAPI.Models;
using Mango.CouponAPI.Data;
using Mango.Services.Shared.Models;
using AutoMapper;
using Mango.CouponAPI.Models.Dtos;

[Route("api/[controller]")]
[ApiController]
public class CouponAPIController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ResponseDto _response;
    private readonly IMapper _mapper;

    public CouponAPIController(ApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
        _response = new ResponseDto();
    }

    // GET: api/Coupon
    [HttpGet]
    public async Task<ActionResult<ResponseDto>> GetAllCoupons()
    {
        try
        {
            IEnumerable<Coupon> coupons = await _context.Coupons.ToListAsync();
            _response.Result = _mapper.Map<IEnumerable<CouponDto>>(coupons);
        }
        catch (Exception ex)
        {
            _response.IsSuccess = false;
            _response.ErrorMessages = ex.Message;
        }
        if (!_response.IsSuccess)
        {
            return BadRequest(_response);
        }

        return Ok(_response);
    }

    // GET: api/Coupon/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Coupon>> GetCouponById(int id)
    {
        try
        {
            var objCoupon = await _context.Coupons.FindAsync(id);
            _response.Result = _mapper.Map<CouponDto>(objCoupon);
        }
        catch (Exception ex)
        {
            _response.IsSuccess = false;
            _response.ErrorMessages = ex.Message;
        }
        if (!_response.IsSuccess)
        {
            return BadRequest(_response);
        }
        return Ok(_response);
    }

    // PUT: api/Coupon/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut]
    public async Task<IActionResult<ResponseDto>> UpdateCoupon([FromBody]CouponDto couponDto)
    {
        try
        {
            Coupon obj = _mapper.Map<Coupon>(couponDto);
            if (obj.CouponId == 0) // if you pass 0 as couponId, it will add a new coupon
            {
                _response.IsSuccess = false;
                _response.ErrorMessages = "CouponId is required for update.";
                return BadRequest(_response);
            }
            _context.Coupons.Update(obj);
            await _context.SaveChangesAsync();
            _response.Result = _mapper.Map<CouponDto>(obj);
        }
        catch (Exception ex)
        {
            _response.IsSuccess = false;
            _response.ErrorMessages = ex.Message;
        }
        if (!_response.IsSuccess)
        {
            return BadRequest(_response);
        }
        return Ok(_response);


      
    }

    // POST: api/Coupon
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Coupon>> CreateCoupon([FromBody] CouponDto couponDto)
    {
        try
        {
            Coupon obj = _mapper.Map<Coupon>(couponDto);
            _context.Coupons.Add(obj);
            await _context.SaveChangesAsync();
            _response.Result = _mapper.Map<CouponDto>(obj);
        }
        catch (Exception ex)
        {
            _response.IsSuccess = false;
            _response.ErrorMessages = ex.Message;
        }
        if (!_response.IsSuccess)
        {
            return BadRequest(_response);
        }
        return Ok(_response);

    }

    // DELETE: api/Coupon/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteCoupon(int id)
    {
        try
        { 
        var coupon = await _context.Coupons.FindAsync(id);
            if (coupon == null)
            { 
                _response.IsSuccess = false;
                _response.ErrorMessages = "Coupon not found.";
                return NotFound(_response);
            }
            _context.Coupons.Remove(coupon);
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _response.IsSuccess = false;
            _response.ErrorMessages = ex.Message;
        }
        if (!_response.IsSuccess)
        {
            return BadRequest(_response);
        }
        return Ok(_response);
    }
}
