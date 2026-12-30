using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace blank.Pages.CONTACT
{
    public class ContactModel : PageModel
    {
        private readonly ILogger<ContactModel> _logger;

        public ContactModel(ILogger<ContactModel> logger)
        {
            _logger = logger;
        }

        [BindProperty(SupportsGet = true)]
        public string Name { get; set; } = "Get In Touch";

        [BindProperty]
        [Required(ErrorMessage = "Please enter your name.")]
        public string SenderName { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Please enter your email address.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        public string SenderEmail { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Please enter a subject.")]
        public string Subject { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Please enter a message.")]
        public string MessageBody { get; set; } = string.Empty;

        public bool MessageSent { get; set; }

        public void OnGet()
        {
            ViewData["name"] = string.IsNullOrWhiteSpace(Name) ? "MARTIN SISK" : Name;
            MessageSent = false;
        }

        public IActionResult OnPost()
        {
            ViewData["name"] = string.IsNullOrWhiteSpace(Name) ? "MARTIN SISK" : Name;

            if (!ModelState.IsValid)
            {
                MessageSent = false;
                return Page();
            }

            _logger.LogInformation("Contact message received from {Name} ({Email}): {Subject}",
                SenderName, SenderEmail, Subject);

            MessageSent = true;
            return Page();
        }
    }
}
