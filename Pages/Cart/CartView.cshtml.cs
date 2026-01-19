using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FreshChoice.Helpers;

namespace FreshChoice.Pages.Cart
{
    public class CartViewModel : PageModel
    {
        private const string CartKey = "CART";

        public List<CartItemVm> Items { get; set; } = new();
        public decimal Total { get; set; }

        public void OnGet()
        {
            var cart = HttpContext.Session.GetJson<List<CartItem>>(CartKey) ?? new();
            Items = cart.Select(x => new CartItemVm(x.ProductId, x.Name, x.ImageURL, x.Price, x.Quantity)).ToList();
            Total = Items.Sum(x => x.Price * x.Quantity);
        }

        public IActionResult OnPostInc(int productId)
        {
            var cart = HttpContext.Session.GetJson<List<CartItem>>(CartKey) ?? new();
            cart = cart.Select(x => x.ProductId == productId ? x with { Quantity = x.Quantity + 1 } : x).ToList();
            HttpContext.Session.SetJson(CartKey, cart);
            return RedirectToPage();
        }

        public IActionResult OnPostDec(int productId)
        {
            var cart = HttpContext.Session.GetJson<List<CartItem>>(CartKey) ?? new();

            cart = cart.Select(x => x.ProductId == productId ? x with { Quantity = x.Quantity - 1 } : x)
                       .Where(x => x.Quantity > 0)
                       .ToList();

            HttpContext.Session.SetJson(CartKey, cart);
            return RedirectToPage();
        }

        public record CartItem(int ProductId, string Name, string? ImageURL, decimal Price, int Quantity);
        public record CartItemVm(int ProductId, string Name, string? ImageURL, decimal Price, int Quantity);
    }
}
