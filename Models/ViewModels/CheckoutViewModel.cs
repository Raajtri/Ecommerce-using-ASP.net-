using System.ComponentModel.DataAnnotations;

namespace EcommerceStore.Models.ViewModels
{
    public class CheckoutViewModel
    {
        [Required]
        [Display(Name = "Shipping Address")]
        public string ShippingAddress { get; set; } = string.Empty;

        public List<CartItem> CartItems { get; set; } = new();

        public decimal TotalAmount { get; set; }
    }
}
