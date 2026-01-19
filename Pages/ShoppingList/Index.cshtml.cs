using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FreshChoice.Helpers;

namespace FreshChoice.Pages.ShoppingList
{
    public class IndexModel : PageModel
    {
        private const string ListKey = "SHOPPING_LIST";

        public List<ShoppingItemVm> Items { get; set; } = new();
        public decimal Total { get; set; }
        public int DoneCount { get; set; }

        public record ShoppingItemVm(int ProductId, string Name, decimal Price, bool IsDone);

        public void OnGet()
        {
            Load();
        }

        public IActionResult OnPostToggle(int productId)
        {
            var list = HttpContext.Session.GetJson<List<ShoppingItemVm>>(ListKey) ?? new();

            var idx = list.FindIndex(x => x.ProductId == productId);
            if (idx >= 0)
            {
                var existing = list[idx];
                list[idx] = existing with { IsDone = !existing.IsDone };
                HttpContext.Session.SetJson(ListKey, list);
            }

            return RedirectToPage();
        }

        public IActionResult OnPostRemove(int productId)
        {
            var list = HttpContext.Session.GetJson<List<ShoppingItemVm>>(ListKey) ?? new();
            list.RemoveAll(x => x.ProductId == productId);
            HttpContext.Session.SetJson(ListKey, list);

            return RedirectToPage();
        }

        public IActionResult OnPostClearDone()
        {
            var list = HttpContext.Session.GetJson<List<ShoppingItemVm>>(ListKey) ?? new();
            list.RemoveAll(x => x.IsDone);
            HttpContext.Session.SetJson(ListKey, list);

            return RedirectToPage();
        }

        public IActionResult OnPostClearAll()
        {
            HttpContext.Session.Remove(ListKey);
            return RedirectToPage();
        }

        private void Load()
        {
            Items = HttpContext.Session.GetJson<List<ShoppingItemVm>>(ListKey) ?? new();
            Total = Items.Sum(x => x.Price);
            DoneCount = Items.Count(x => x.IsDone);
        }
    }
}
