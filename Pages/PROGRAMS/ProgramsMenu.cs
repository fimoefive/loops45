 using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace blank.Pages.PROGRAMS
{
    public class ProgramsMenu : PageModel
     {
        private readonly ILogger<ProgramsMenu> _logger;

        public ProgramsMenu(ILogger<ProgramsMenu> logger)
        {
            _logger = logger;
        }
        
     }
}