using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mango.CouponAPI.Models;
using Mango.CouponAPI.Data;
using Mango.Services.Shared.Models;
using AutoMapper;
using Mango.CouponAPI.Models.Dtos;

// [Route("api/[controller]")] if controller name changes API interface will change
[Route("api/coupons")]
[ApiController]
public class CouponAPIController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    private readonly ResponseDto _response;
    private readonly IMapper _mapper;

    public CouponAPIController(ApplicationDbContext context, IMapper mapper)
    {
        _db = context;
        _mapper = mapper;
        _response = new ResponseDto();
    }

    // GET: api/Coupon
    [HttpGet]
    public async Task<ActionResult<ResponseDto>> GetAllCoupons()
    {
        try
        {
            IEnumerable<Coupon> coupons = await _db.Coupons.ToListAsync();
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
            var objCoupon = await _db.Coupons.FindAsync(id);
            _response.Result = _mapper.Map<CouponDto>(objCoupon);
            if(objCoupon == null)
            {
                _response.IsSuccess = false;
                _response.ErrorMessages = "Coupon not found.";
                return NotFound(_response);
            }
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

    [HttpGet("GetByCode/{code:string}")]
    public async Task<ActionResult<Coupon>> GetCouponByCode(string code)
    {
        try
        {
            var objCoupon = await _db.Coupons.FirstOrDefaultAsync(x=> x.CouponCode.ToLower() == code.ToLower());
            _response.Result = _mapper.Map<CouponDto>(objCoupon);
            if (objCoupon == null)
            {
                _response.IsSuccess = false;
                _response.ErrorMessages = "Coupon not found.";
                return NotFound(_response);
            }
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
    public async Task<ActionResult<ResponseDto>> UpdateCoupon([FromBody]CouponDto couponDto)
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
            _db.Coupons.Update(obj);
            await _db.SaveChangesAsync();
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
            _db.Coupons.Add(obj);
            await _db.SaveChangesAsync();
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
        var coupon = await _db.Coupons.FindAsync(id);
            if (coupon == null)
            { 
                _response.IsSuccess = false;
                _response.ErrorMessages = "Coupon not found.";
                return NotFound(_response);
            }
            _db.Coupons.Remove(coupon);
            await _db.SaveChangesAsync();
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
