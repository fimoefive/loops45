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

        public void OnGet()
        {
            HasCalculated = false; 
        }

        public void OnPost()
        {
            if (!BillAmount.HasValue || BillAmount.Value <= 0 || NumberOfPeople < 1)
            {
                HasCalculated = false;
                return;
            }

            TipAmount = System.Math.Round(BillAmount.Value * (TipPercent / 100.0), 2);
            TotalBill = System.Math.Round(BillAmount.Value + TipAmount, 2);
            CostPerPerson = System.Math.Round(TotalBill / NumberOfPeople, 2);
            HasCalculated = true;
        }

    }
}