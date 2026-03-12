using System.Globalization;
using System.Runtime.CompilerServices;

namespace ProductManagment.blazor.Components.Shared;

public static class DecimalExtensions
{
    public static string ToUKPricingDisplay(this decimal price)
    {
        return price.ToString("C", new CultureInfo("en-GB"));
    }
}
