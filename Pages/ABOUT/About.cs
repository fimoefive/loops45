using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace blank.Pages.ABOUT
{
    public class AboutModel : PageModel
    {
        private readonly ILogger<AboutModel> _logger;

        public AboutModel(ILogger<AboutModel> logger)
        {
            _logger = logger;
        }

        [BindProperty(SupportsGet = true)]
        public string Name { get; set; } = "Technical APPs";

        public void OnGet()
        {
            ViewData["name"] = string.IsNullOrWhiteSpace(Name) ? "Technical APPs" : Name;
        }
    }
}
