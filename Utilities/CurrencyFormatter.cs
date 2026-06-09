using System.Globalization;

namespace PulseGEO.Utilities;

public static class CurrencyFormatter
{
    private static readonly CultureInfo IndianCulture = CultureInfo.GetCultureInfo("en-IN");

    public static string FormatInr(decimal amount)
    {
        return amount.ToString("C0", IndianCulture);
    }

    public static string FormatInr(decimal amount, string format)
    {
        return amount.ToString(format, IndianCulture);
    }
}
