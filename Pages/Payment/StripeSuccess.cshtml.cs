using Microsoft.AspNetCore.Mvc.RazorPages;
using FreshChoice.Helpers;

namespace FreshChoice.Pages.Payment
{
    public class StripeSuccessModel : PageModel
    {
        private const string CartKey = "CART";

        public decimal Total { get; set; }

        public void OnGet()
        {
            var cart = HttpContext.Session.GetJson<List<CartItem>>(CartKey) ?? new();
            Total = cart.Sum(x => x.Price * x.Quantity);

            HttpContext.Session.Remove(CartKey);
        }

        public record CartItem(int ProductId, string Name, string? ImageURL, decimal Price, int Quantity);
    }
}
