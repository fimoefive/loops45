using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace blank.Pages.LOOPS.NESTED
{
    public class EmojiBuilder : PageModel
     {
        private readonly ILogger<EmojiBuilder> _logger;

        public EmojiBuilder(ILogger<EmojiBuilder> logger)
        {
            _logger = logger;
        }

        public void OnGet()
        {
            // Log standard page load
            _logger.LogInformation("Emoji Builder page visited at {Timestamp}.", DateTime.UtcNow);
        }
        
     }
}