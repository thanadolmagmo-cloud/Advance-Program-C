using System;
using System.Globalization;
namespace ProductCalculatorWorkshop
{
    class Program
    {
        static void Main(string[] args)
        {
            CultureInfo.CurrentCulture =
                CultureInfo.GetCultureInfo("en-US");
            const decimal VatRate = 0.07m;
            const decimal DiscountRate = 0.10m;
            const decimal MinimumDiscount = 1000m;
            // TODO 1-3: Input
            // TODO 4: Validation
            // TODO 5a: Total and discount
            // TODO 5b: VAT and net amount
            // TODO 6: Output
        }
    }
}
