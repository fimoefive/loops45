using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace blank.Pages.MATH.DPC
{
    public class DiscountPriceCal : PageModel
     {
        [BindProperty]
        public double? OriginalPrice { get; set; }
        [BindProperty]
        public double? DiscountPercent { get; set; }
        [BindProperty]
        public double? SalesTaxPercent { get; set; }

        public bool HasCalculated { get; set; }
        public double SalePriceBeforeTax { get; set; }
        public double TaxAmount {get; set; }
        public double DiscountAmount { get; set; }
        public double FinalPrice { get; set; }

        private readonly ILogger<DiscountPriceCal> _logger;

        public DiscountPriceCal(ILogger<DiscountPriceCal> logger)
        {
            _logger = logger;
        }

        public void OnGet()
        {
            HasCalculated = false;

            // Log standard page load
            _logger.LogInformation("Discount Price Calculator app visited at {Timestamp} with HasCalculated: {HasCalculated}", DateTime.UtcNow, HasCalculated);
        }

        public void OnPost()
        {
            if (!OriginalPrice.HasValue || OriginalPrice.Value < 0 ||
                !DiscountPercent.HasValue || DiscountPercent.Value < 0 ||
                !SalesTaxPercent.HasValue || SalesTaxPercent.Value < 0)
            {
                HasCalculated = false;
                return;

            // NULL Logger
            // _logger.LogInformation("POST: NULL Logger for DiscountAmount: {DiscountAmount}, SalePriceBeforeTax: {SalePriceBeforeTax}, TaxAmount: {TaxAmount}, FinalPrice: {FinalPrice} HasCalculated: {HasCalculated}", DiscountAmount, SalePriceBeforeTax, TaxAmount, FinalPrice, HasCalculated);
            }

            DiscountAmount = System.Math.Round(OriginalPrice.Value * (DiscountPercent.Value / 100.0), 2);
            SalePriceBeforeTax = System.Math.Round(OriginalPrice.Value - DiscountAmount, 2);
            TaxAmount = System.Math.Round(SalePriceBeforeTax * (SalesTaxPercent.Value / 100.0), 2);
            FinalPrice = System.Math.Round(SalePriceBeforeTax + TaxAmount, 2);
            HasCalculated = true;
             // Logger
            _logger.LogInformation("POST: Logger for DiscountAmount: {DiscountAmount}, SalePriceBeforeTax: {SalePriceBeforeTax}, TaxAmount: {TaxAmount}, FinalPrice: {FinalPrice} HasCalculated: {HasCalculated}", DiscountAmount, SalePriceBeforeTax, TaxAmount, FinalPrice, HasCalculated);
        }

    }
}