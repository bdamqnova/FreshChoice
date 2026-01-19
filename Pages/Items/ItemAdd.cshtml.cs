using FreshChoice.Data;
using FreshChoice.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FreshChoice.Pages.Items
{
    public class ItemAddModel : PageModel
    {
        private readonly ApplicationDbContext _db;

        public ItemAddModel(ApplicationDbContext db)
        {
            _db = db;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            var product = new Product
            {
                Name = Input.Name.Trim(),
                ImageURL = string.IsNullOrWhiteSpace(Input.ImageURL) ? null : Input.ImageURL.Trim(),
                PriceCents = (int)Math.Round(Input.Price * 100m),
                Allergens = string.IsNullOrWhiteSpace(Input.Allergens) ? null : Input.Allergens.Trim(),
                Category = Input.Category
            };

            _db.Products.Add(product);
            await _db.SaveChangesAsync();

            return RedirectToPage("/Items/Index");
        }

        public class InputModel
        {
            public string Name { get; set; } = "";
            public decimal Price { get; set; }
            public string? ImageURL { get; set; }
            public string? Allergens { get; set; }

            public int Category { get; set; }
        }
    }
}
