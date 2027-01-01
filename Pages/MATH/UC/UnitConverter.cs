using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace blank.Pages.MATH.UC
{
    public class UnitConverterModel : PageModel
    {
        [BindProperty]
        public string InputValue { get; set; } = string.Empty;

        [BindProperty]
        public string ConversionType { get; set; } = "FtoC";

        public bool HasConverted { get; set; }
        public string FromUnitLabel { get; set; } = string.Empty;
        public string ToUnitLabel { get; set; } = string.Empty;
        public double ConvertedValue { get; set; }

        private readonly ILogger<UnitConverterModel> _logger;

        public UnitConverterModel(ILogger<UnitConverterModel> logger)
        {
            _logger = logger;
        }

        public void OnGet()
        {
            HasConverted = false;

            // Log standard page load
            _logger.LogInformation("Unit Converter app visited at {Timestamp}.", DateTime.UtcNow);
        }

        public void OnPost()
        {
            if (!double.TryParse(InputValue, out double parsedValue))
            {
                HasConverted = false;
                
                // Log standard page load
                _logger.LogInformation("Tip Bill Split Calculator app visited at {Timestamp} with HasCalculated: {HasCalculated}", DateTime.UtcNow, HasConverted);
                return;
            }

            switch (ConversionType)
            {
                case "FtoC":
                    ConvertedValue = System.Math.Round((parsedValue - 32.0) * 5.0 / 9.0, 2);
                    FromUnitLabel = "°F";
                    ToUnitLabel = "°C";
                    break;

                case "CtoF":
                    ConvertedValue = System.Math.Round((parsedValue * 9.0 / 5.0) + 32.0, 2);
                    FromUnitLabel = "°C";
                    ToUnitLabel = "°F";
                    break;

                case "MiToKm":
                    ConvertedValue = System.Math.Round(parsedValue * 1.60934, 2);
                    FromUnitLabel = "mi";
                    ToUnitLabel = "km";
                    break;

                case "KmToMi":
                    ConvertedValue = System.Math.Round(parsedValue / 1.60934, 2);
                    FromUnitLabel = "km";
                    ToUnitLabel = "mi";
                    break;

                case "LbToKg":
                    ConvertedValue = System.Math.Round(parsedValue * 0.453592, 2);
                    FromUnitLabel = "lb";
                    ToUnitLabel = "kg";
                    break;

                case "KgToLb":
                    ConvertedValue = System.Math.Round(parsedValue / 0.453592, 2);
                    FromUnitLabel = "kg";
                    ToUnitLabel = "lb";
                    break;

                default:
                    HasConverted = false;
                    return;
            }

            HasConverted = true;
             // Logger
            _logger.LogInformation("POST: Logger for HasConverted: {HasConverted}", HasConverted);
        }
    }
}
