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
            
            // Log a warning if a blank query string ? Name= was passed
            if (string.IsNullOrWhiteSpace(Name))
            {
                _logger.LogWarning("About page loaded with an empty Name parameter; defaulting to 'Technical APPs'.");
            }

            // Log standard page load
            _logger.LogInformation("About page visited at {Timestamp} with Name: {Name}", DateTime.UtcNow, Name);
        }
    }
}
