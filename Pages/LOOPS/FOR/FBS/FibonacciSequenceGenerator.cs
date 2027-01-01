using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace blank.Pages.LOOPS.FOR.FBS
{
    public class FibonacciSequenceGenerator : PageModel
     {
        private readonly ILogger<FibonacciSequenceGenerator> _logger;

        public FibonacciSequenceGenerator(ILogger<FibonacciSequenceGenerator> logger)
        {
            _logger = logger;
        }

        public void OnGet()
        {
            // Log standard page load
            _logger.LogInformation("Factorial & Fibonacci Sequence Generator page visited at {Timestamp}.", DateTime.UtcNow);
        }
        
     }
}