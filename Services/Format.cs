using System.Globalization;

namespace AarjuFix.Mobile.Services;

public static class Format
{
    private static readonly CultureInfo Indian = new("en-IN");

    // 1499 -> "₹1,499", 150000 -> "₹1,50,000"
    public static string Rupee(int amount) => "₹" + amount.ToString("N0", Indian);
}
