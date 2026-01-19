using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FreshChoice.Helpers;
using Stripe.Checkout;

namespace FreshChoice.Pages.Payment
{
    public class StripePaymentModel : PageModel
    {
        private readonly IConfiguration _config;

        public StripePaymentModel(IConfiguration config)
        {
            _config = config;
        }

        private const string CartKey = "CART";

        public List<CheckoutItemVm> Items { get; set; } = new();
        public decimal Total { get; set; }

        public void OnGet()
        {
            LoadCart();
        }

        public IActionResult OnPostPay()
        {
            LoadCart();
            if (Items.Count == 0) return RedirectToPage("/Cart/CartView");

            var domain = $"{Request.Scheme}://{Request.Host}";

            var lineItems = Items.Select(i => new SessionLineItemOptions
            {
                Quantity = i.Quantity,
                PriceData = new SessionLineItemPriceDataOptions
                {
                    Currency = "eur",
                    UnitAmount = (long)Math.Round(i.UnitPrice * 100m),
                    ProductData = new SessionLineItemPriceDataProductDataOptions
                    {
                        Name = i.Name
                    }
                }
            }).ToList();

            var options = new SessionCreateOptions
            {
                Mode = "payment",
                PaymentMethodTypes = new List<string> { "card" },
                LineItems = lineItems,
                SuccessUrl = domain + Url.Page("/Payment/StripeSuccess"),
                CancelUrl = domain + Url.Page("/Payment/StripeCancel")
            };

            var service = new SessionService();
            var session = service.Create(options);

            return Redirect(session.Url);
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
    }
}
