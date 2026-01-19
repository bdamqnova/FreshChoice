using FreshChoice.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace FreshChoice.Pages.Items
{
    public class ItemDeleteModel : PageModel
    {
        private readonly ApplicationDbContext _db;

        public ItemDeleteModel(ApplicationDbContext db)
        {
            _db = db;
        }

        public ProductVm Product { get; set; } = null!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
                return BadRequest();

            var p = await _db.Products
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id.Value);

            if (p == null)
                return NotFound();

            Product = new ProductVm(
                p.Id,
                p.Name,
                p.PriceCents / 100m,
                p.ImageURL,
                p.Category
            );

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var p = await _db.Products.FirstOrDefaultAsync(x => x.Id == id);
            if (p == null)
                return NotFound();

            _db.Products.Remove(p);
            await _db.SaveChangesAsync();

            return RedirectToPage("/Items/Index");
        }

        public record ProductVm(int Id, string Name, decimal Price, string? ImageURL, int Category);
    }
}
        