using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace blank.Pages.LOOPS.DOWHILE
{
    public class DiceRoll : PageModel
     {
        private readonly ILogger<DiceRoll> _logger;

        public DiceRoll(ILogger<DiceRoll> logger)
        {
            _logger = logger;
        }
        
        public void OnGet()
        {
            // Log standard page load
            _logger.LogInformation("Dice Roll page visited at {Timestamp}.", DateTime.UtcNow);
        }
        
     }
}