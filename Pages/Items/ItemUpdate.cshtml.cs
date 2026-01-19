using FreshChoice.Data;
using FreshChoice.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace FreshChoice.Pages.Items
{
    public class ItemUpdateModel : PageModel
    {
        private readonly ApplicationDbContext _db;

        public ItemUpdateModel(ApplicationDbContext db)
        {
            _db = db;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var p = await _db.Products.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            if (p == null) return NotFound();

            Input = new InputModel
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.PriceCents / 100m,
                ImageURL = p.ImageURL,
                Allergens = p.Allergens,
                Category = p.Category
            };

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            var p = await _db.Products.FirstOrDefaultAsync(x => x.Id == Input.Id);
            if (p == null) return NotFound();

            p.Name = Input.Name.Trim();
            p.ImageURL = string.IsNullOrWhiteSpace(Input.ImageURL) ? null : Input.ImageURL.Trim();
            p.PriceCents = (int)Math.Round(Input.Price * 100m, 0, MidpointRounding.AwayFromZero);
            p.Allergens = string.IsNullOrWhiteSpace(Input.Allergens) ? null : Input.Allergens.Trim();
            p.Category = Input.Category;

            await _db.SaveChangesAsync();

            return RedirectToPage("/Items/Index");
        }

        public class InputModel
        {
            public int Id { get; set; }
            public string Name { get; set; } = "";
            public decimal Price { get; set; }
            public string? ImageURL { get; set; }
            public string? Allergens { get; set; }
            public int Category { get; set; }
        }
    }
}
