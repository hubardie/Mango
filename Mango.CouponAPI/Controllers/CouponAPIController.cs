
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mango.CouponAPI.Models;
using Mango.CouponAPI.Data;
using AutoMapper;
using Mango.Services.Shared.Models;

public class CouponAPIController : Controller
{
    private readonly ApplicationDbContext _context;
    private ResponseDto _response;
    private IMapper _mapper;

    public CouponAPIController(ApplicationDbContext context, ResponseDto response, IMapper mapper)
    {
        _context = context;
        _response = response;
        _mapper = mapper;
    }

    // GET: COUPONS
    public async Task<IActionResult> Index()    
    {
        try
        {
            var list = await _context.Coupons.ToListAsync();
            _response.Result = list;
        }
        catch (Exception ex)
        {
            _response.IsSuccess = false;
        }


        return View(_response);
    }

    // GET: COUPONS/Details/5
    public async Task<IActionResult> Details(int? couponid)
    {
        if (couponid == null)
        {
            return NotFound();
        }

        var coupon = await _context.Coupons
            .FirstOrDefaultAsync(m => m.CouponId == couponid);
        if (coupon == null)
        {
            return NotFound();
        }

        return View(coupon);
    }

    // GET: COUPONS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: COUPONS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("CouponId,CouponCode,DiscountAmount,MinAmount")] Coupon coupon)
    {
        if (ModelState.IsValid)
        {
            _context.Add(coupon);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(coupon);
    }

    // GET: COUPONS/Edit/5
    public async Task<IActionResult> Edit(int? couponid)
    {
        if (couponid == null)
        {
            return NotFound();
        }

        var coupon = await _context.Coupons.FindAsync(couponid);
        if (coupon == null)
        {
            return NotFound();
        }
        return View(coupon);
    }

    // POST: COUPONS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? couponid, [Bind("CouponId,CouponCode,DiscountAmount,MinAmount")] Coupon coupon)
    {
        if (couponid != coupon.CouponId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(coupon);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CouponExists(coupon.CouponId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(coupon);
    }

    // GET: COUPONS/Delete/5
    public async Task<IActionResult> Delete(int? couponid)
    {
        if (couponid == null)
        {
            return NotFound();
        }

        var coupon = await _context.Coupons
            .FirstOrDefaultAsync(m => m.CouponId == couponid);
        if (coupon == null)
        {
            return NotFound();
        }

        return View(coupon);
    }

    // POST: COUPONS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? couponid)
    {
        var coupon = await _context.Coupons.FindAsync(couponid);
        if (coupon != null)
        {
            _context.Coupons.Remove(coupon);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool CouponExists(int? couponid)
    {
        return _context.Coupons.Any(e => e.CouponId == couponid);
    }
}
