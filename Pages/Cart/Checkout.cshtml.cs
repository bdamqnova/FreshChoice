using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FreshChoice.Helpers;

namespace FreshChoice.Pages.Checkout
{
    public class CheckoutModel : PageModel
    {
        private const string CartKey = "CART";
        private const string CheckoutKey = "CHECKOUT";

        public List<CheckoutItemVm> Items { get; set; } = new();
        public decimal Total { get; set; }

        [BindProperty] public string FullName { get; set; } = "";
        [BindProperty] public string Phone { get; set; } = "";
        [BindProperty] public string Address { get; set; } = "";
        [BindProperty] public string? Notes { get; set; }

        public void OnGet()
        {
            LoadCart();
        }

        public IActionResult OnPost()
        {
            LoadCart();
            if (Items.Count == 0) return RedirectToPage("/Cart/CartView");

            if (string.IsNullOrWhiteSpace(FullName) ||
                string.IsNullOrWhiteSpace(Phone) ||
                string.IsNullOrWhiteSpace(Address))
            {
                ModelState.AddModelError("", "Please fill all required fields.");
                return Page();
            }

            var checkout = new CheckoutInfo(FullName.Trim(), Phone.Trim(), Address.Trim(), Notes?.Trim(), Total);
            HttpContext.Session.SetJson(CheckoutKey, checkout);

            return RedirectToPage("/Payment/StripePayment");
        }

        private void LoadCart()
        {
            var cart = HttpContext.Session.GetJson<List<CartItem>>(CartKey) ?? new();

            Items = cart.Select(x => new CheckoutItemVm(
                x.ProductId,
                x.Name,
                x.Price,
                x.Quantity,
                x.Price * x.Quantity
            )).ToList();

            Total = Items.Sum(x => x.LineTotal);
        }

        public record CartItem(int ProductId, string Name, string? ImageURL, decimal Price, int Quantity);

        public record CheckoutItemVm(
            int ProductId,
            string Name,
            decimal UnitPrice,
            int Quantity,
            decimal LineTotal
        );

        public record CheckoutInfo(string FullName, string Phone, string Address, string? Notes, decimal Total);
    }
}
