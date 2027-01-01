using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace blank.Pages.LOOPS.FOR.NA
{
    public class NumberAnalyzer : PageModel
     {
        private readonly ILogger<NumberAnalyzer> _logger;

        public NumberAnalyzer(ILogger<NumberAnalyzer> logger)
        {
            _logger = logger;
        }

        public void OnGet()
        {
            // Log standard page load
            _logger.LogInformation("Number Analyzer page visited at {Timestamp}.", DateTime.UtcNow);
        }
        
     }
}