using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace blank.Pages.MATH.TBSC
{
    public class TipBillSplitCalculator : PageModel
     {
        [BindProperty]
        public double? BillAmount { get; set; }

        [BindProperty] //[15, 18, 20, 22, 25]
        public double TipPercent { get; set; } 

        [BindProperty]
        public int NumberOfPeople { get; set; }

        public double TipAmount { get; set; }
        public double TotalBill { get; set; }
        public double CostPerPerson { get; set; }
        public bool HasCalculated { get; set; }

        private readonly ILogger<TipBillSplitCalculator> _logger;

        public TipBillSplitCalculator(ILogger<TipBillSplitCalculator> logger)
        {
            _logger = logger;
        }

        public void OnGet()
        {
            HasCalculated = false; 
            _logger.LogInformation("Tip Bill Split Calculator app visited.");
        }

        public void OnPost()
        {
            if (!BillAmount.HasValue || BillAmount.Value <= 0 || NumberOfPeople < 1)
            {
                HasCalculated = false;
                _logger.LogWarning("Tip Bill Split validation failed: BillAmount={BillAmount}, NumberOfPeople={NumberOfPeople}, HasCalculated={HasCalculated}",
                        BillAmount, NumberOfPeople, HasCalculated);
                return;
            }

            TipAmount = System.Math.Round(BillAmount.Value * (TipPercent / 100.0), 2);
            TotalBill = System.Math.Round(BillAmount.Value + TipAmount, 2);
            CostPerPerson = System.Math.Round(TotalBill / NumberOfPeople, 2);
            HasCalculated = true;
            
            _logger.LogInformation("Tip Bill Split calculated: BillAmount={BillAmount}, TipPercent={TipPercent}%, People={NumberOfPeople}," 
            + "TipAmount={TipAmount}, TotalBill={TotalBill}, CostPerPerson={CostPerPerson}",
            + BillAmount.Value, TipPercent, NumberOfPeople, TipAmount, TotalBill, CostPerPerson);
        }

    }
}