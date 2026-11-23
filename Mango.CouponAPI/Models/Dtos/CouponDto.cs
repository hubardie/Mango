using System.ComponentModel.DataAnnotations;

namespace Mango.CouponAPI.Models.Dtos
{
    public class CouponDto
    {
        public int CouponId { get; set; }
        [Required]
        public string CouponCode { get; set; }
        [Required]
        public double DiscountAmount { get; set; }
        public double MinAmount { get; set; }
    }
}
