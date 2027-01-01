using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace blank.Pages.MATH.APC
{
    public class AreaPerimeterCalculator : PageModel
     {
        [BindProperty]
        public string SelectedShape { get; set; } = "Circle";

        [BindProperty]
        public double? Radius { get; set; }

        [BindProperty]
        public double? Length { get; set; }

        [BindProperty]
        public double? Width { get; set; }

        [BindProperty]
        public double? Base { get; set; }

        [BindProperty]
        public double? Height { get; set; }

        [BindProperty]
        public double? SideB { get; set; }

        [BindProperty]
        public double? SideC { get; set; }

        public bool HasCalculated { get; set; }
        public double Area { get; set; }
        public double Perimeter { get; set; }

        private readonly ILogger<AreaPerimeterCalculator> _logger;

        public AreaPerimeterCalculator(ILogger<AreaPerimeterCalculator> logger)
        {
            _logger = logger;
        }

        public void OnGet()
        {
            HasCalculated = false;
            
            // Log standard page load
            _logger.LogInformation("Area Perimeter Calculator app visited at {Timestamp} with HasCalculated: {HasCalculated}", DateTime.UtcNow, HasCalculated);
        }

        public void OnPost()
        {
            switch (SelectedShape)
            {
                case "Circle":
                    if (Radius.HasValue && Radius.Value > 0)
                    {
                        Area = System.Math.PI * System.Math.Pow(Radius.Value, 2);
                        Perimeter = 2 * System.Math.PI * Radius.Value;
                        HasCalculated = true;
                    }
                    break;

                case "Rectangle":
                    if (Length.HasValue && Width.HasValue && Length.Value > 0 && Width.Value > 0)
                    {
                        Area = Length.Value * Width.Value;
                        Perimeter = 2 * (Length.Value + Width.Value);
                        HasCalculated = true;
                    }
                    break;

                case "Triangle":
                    if (Base.HasValue && Height.HasValue && SideB.HasValue && SideC.HasValue &&
                        Base.Value > 0 && Height.Value > 0 && SideB.Value > 0 && SideC.Value > 0)
                    {
                        Area = 0.5 * Base.Value * Height.Value;
                        Perimeter = Base.Value + SideB.Value + SideC.Value;
                        HasCalculated = true;
                    }
                    break;
            }
        }

    }
}
