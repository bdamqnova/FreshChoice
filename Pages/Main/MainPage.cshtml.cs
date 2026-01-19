using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration;

namespace FreshChoice.Pages.Main
{
    public class MainPageModel : PageModel
    {
        private readonly IConfiguration _config;

        public MainPageModel(IConfiguration config)
        {
            _config = config;
        }

        public string SupabaseUrl { get; private set; } = "";
        public string SupabaseAnonKey { get; private set; } = "";

        public void OnGet()
        {
            SupabaseUrl = _config["Supabase:Url"] ?? "";
            SupabaseAnonKey = _config["Supabase:AnonKey"] ?? "";
        }
    }
}
