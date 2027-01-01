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

            // Log a warning if a blank query string ? Name= was passed
            if (string.IsNullOrWhiteSpace(Name))
            {
                _logger.LogWarning("Contact page loaded with an empty Name parameter; defaulting to 'MARTIN SISK'.");
            }
            MessageSent = false;

            // Log standard page load
            _logger.LogInformation("Contact page visited at {Timestamp} with Name: {Name}", DateTime.UtcNow, Name);
        }

        public IActionResult OnPost()
        {
            ViewData["name"] = string.IsNullOrWhiteSpace(Name) ? "MARTIN SISK" : Name;

            if (!ModelState.IsValid)
            {
                // Log validation failures for  incomplete or invalid form submissions
                _logger.LogWarning("Contact form submission failed validation at {Timestamp} for {Email}.",
                    DateTime.UtcNow, SenderEmail);

                MessageSent = false;
                return Page();
            }
            
            // Existing submission log (also captures MessageBody if you want to read messages in log.out)
            _logger.LogInformation("Contact message received from {Name} ({Email}) - Subject: {Subject} | Body: {MessageBody}",
                SenderName, SenderEmail, Subject, MessageBody);

            MessageSent = true;
            return Page();
        }
    }
}
