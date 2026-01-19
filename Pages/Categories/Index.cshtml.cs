using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using FreshChoice.Data;
using FreshChoice.Models;

namespace FreshChoice.Pages.Categories
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _db;
        public IndexModel(ApplicationDbContext db) => _db = db;

        public List<Category> Categories { get; private set; } = new();

        public async Task OnGetAsync()
        {
            Categories = await _db.Categories
                .AsNoTracking()
                .OrderBy(c => c.Id)
                .ToListAsync();
        }

        public static string Slugify(string input)
        {
            input = input.Trim().ToLowerInvariant();
            var chars = input.Select(ch => char.IsLetterOrDigit(ch) ? ch : '-').ToArray();
            var slug = new string(chars);
            while (slug.Contains("--")) slug = slug.Replace("--", "-");
            return slug.Trim('-');
        }
    }
}
