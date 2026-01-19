using FreshChoice.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using FreshChoice.Helpers;

namespace FreshChoice.Pages.Items
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _db;

        public IndexModel(ApplicationDbContext db)
        {
            _db = db;
        }

        private const string CartKey = "CART";

        private const string ListKey = "SHOPPING_LIST";

        public string SectionTitle { get; set; } = "Products";
        public string? Query { get; set; }
        public int? Category { get; set; }

        public List<ProductCardVm> Products { get; set; } = new();

        public record CartItem(int ProductId, string Name, string? ImageURL, decimal Price, int Quantity);
        public record ShoppingListItem(int ProductId, string Name, decimal Price, bool IsDone);

        public async Task OnGetAsync(string? q, int? category)
        {
            Query = q;
            Category = category;

            var queryable = _db.Products.AsNoTracking();

            if (category.HasValue)
            {
                queryable = queryable.Where(p => p.Category == category.Value);

                var catName = await _db.Categories
                    .Where(c => c.Id == category.Value)
                    .Select(c => c.Name)
                    .FirstOrDefaultAsync();

                if (!string.IsNullOrWhiteSpace(catName))
                    SectionTitle = catName;
            }

            if (!string.IsNullOrWhiteSpace(Query))
            {
                queryable = queryable.Where(p => EF.Functions.ILike(p.Name, $"%{Query}%"));
            }

            Products = await queryable
                .OrderBy(p => p.Name)
                .Select(p => new ProductCardVm(
                    p.Id,
                    p.ImageURL,
                    p.Name,
                    p.PriceCents / 100m,
                    p.Allergens,
                    p.Category
                ))
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostAddToCartAsync(int productId, int quantity, string? q, int? category)
        {
            if (quantity < 1) quantity = 1;

            var product = await _db.Products
                .AsNoTracking()
                .Where(p => p.Id == productId)
                .Select(p => new { p.Id, p.Name, p.ImageURL, p.PriceCents })
                .FirstOrDefaultAsync();

            if (product == null) return NotFound();

            var cart = HttpContext.Session.GetJson<List<CartItem>>(CartKey) ?? new List<CartItem>();

            var index = cart.FindIndex(x => x.ProductId == productId);
            if (index >= 0)
            {
                var existing = cart[index];
                cart[index] = existing with { Quantity = existing.Quantity + quantity };
            }
            else
            {
                cart.Add(new CartItem(
                    product.Id,
                    product.Name,
                    product.ImageURL,
                    product.PriceCents / 100m,
                    quantity
                ));
            }

            HttpContext.Session.SetJson(CartKey, cart);

            return RedirectToPage(new { q, category });
        }

        public async Task<IActionResult> OnPostAddToListAsync(int productId, string? q, int? category, int quantity)
        {
            var product = await _db.Products
                .AsNoTracking()
                .Where(p => p.Id == productId)
                .Select(p => new { p.Id, p.Name, p.PriceCents })
                .FirstOrDefaultAsync();

            if (product == null) return NotFound();

            var list = HttpContext.Session.GetJson<List<ShoppingListItem>>(ListKey) ?? new List<ShoppingListItem>();

            if (!list.Any(x => x.ProductId == productId))
            {
                list.Add(new ShoppingListItem(
                    product.Id,
                    product.Name,
                    product.PriceCents / 100m,
                    false
                ));
            }

            HttpContext.Session.SetJson(ListKey, list);

            return RedirectToPage(new { q, category });
        }


        public record ProductCardVm(
            int Id,
            string? ImageURL,
            string Name,
            decimal Price,
            string? Allergens,
            int Category
        );
    }
}
