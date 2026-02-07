using UnityEngine;
using System;
using System.Numerics;

public class BigNumberFormatter : MonoBehaviour
{
    private static readonly string[] suffixes = { "", "K", "M", "B", "T",
        "Aa", "Ab", "Ac", "Ad", "Ae", "Af", "Ag", "Ah", "Ai", "Aj", "Ak", "Al", "Am", "An",
        "Ao", "Ap", "Aq", "Ar", "As", "At", "Au", "Av", "Aw", "Ax", "Ay", "Az" };

    /// <summary>
    /// Formats a BigInteger into a readable string with suffixes.
    /// </summary>
    public static string FormatNumber(BigInteger num)
    {
        int tier = 0;
        decimal decimalNum = (decimal)num;

        while (decimalNum >= 1000 && tier < suffixes.Length - 1)
        {
            decimalNum /= 1000;
            tier++;
        }

        string formatted = decimalNum % 1 == 0 ? $"{(int)decimalNum}{suffixes[tier]}" : $"{decimalNum:F2}{suffixes[tier]}";
        return formatted;
    }

    /// <summary>
    /// Parses a formatted string (e.g., "1.2M") into a BigInteger.
    /// </summary>
    public static BigInteger ParseFormattedNumber(string formatted)
    {
        foreach (string suffix in suffixes)
        {
            if (formatted.EndsWith(suffix, StringComparison.OrdinalIgnoreCase))
            {
                string numPart = formatted.Substring(0, formatted.Length - suffix.Length);
                if (BigInteger.TryParse(numPart, out BigInteger number))
                {
                    int tier = Array.IndexOf(suffixes, suffix);
                    return number * BigInteger.Pow(1000, tier);
                }
            }
        }
        return BigInteger.Zero;
    }
}
