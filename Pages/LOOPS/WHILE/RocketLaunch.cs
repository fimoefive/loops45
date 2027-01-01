using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace blank.Pages.LOOPS.WHILE
{
    public class RocketLaunch : PageModel
     {
        private readonly ILogger<RocketLaunch> _logger;

        public RocketLaunch(ILogger<RocketLaunch> logger)
        {
            _logger = logger;
        }

        public void OnGet()
        {
            // Log standard page load
            _logger.LogInformation("Rocket Launch page visited at {Timestamp}.", DateTime.UtcNow);
        }
        
     }
}