using System;
using System.Globalization;

namespace trabajoprogramacionMedia1.Application;

public static class Input
{
    public static string ReadNonEmpty(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var s = Console.ReadLine() ?? "";
            if (!string.IsNullOrWhiteSpace(s)) return s.Trim();
            Console.WriteLine("⚠️ Campo obligatorio. Intenta de nuevo.");
        }
    }

    public static string ReadOptional(string prompt)
    {
        Console.Write(prompt);
        return (Console.ReadLine() ?? "").Trim();
    }

    public static DateTime ReadDate(string prompt, string format = "yyyy-MM-dd")
    {
        while (true)
        {
            Console.Write(prompt);
            var s = Console.ReadLine() ?? "";
            if (DateTime.TryParseExact(s.Trim(), format, CultureInfo.InvariantCulture,
                                       DateTimeStyles.None, out var dt))
                return dt;

            Console.WriteLine($"⚠️ Fecha inválida. Usa el formato {format}. Ej: {DateTime.Today:yyyy-MM-dd}");
        }
    }

    public static DateTime? ReadNullableDate(string prompt, string format = "yyyy-MM-dd")
    {
        while (true)
        {
            Console.Write(prompt);
            var s = (Console.ReadLine() ?? "").Trim();
            if (string.IsNullOrEmpty(s)) return null;

            if (DateTime.TryParseExact(s, format, CultureInfo.InvariantCulture,
                                       DateTimeStyles.None, out var dt))
                return dt;

            Console.WriteLine($"⚠️ Fecha inválida. Deja vacío para omitir o usa {format}.");
        }
    }

    public static int ReadInt(string prompt, int? min = null, int? max = null)
    {
        while (true)
        {
            Console.Write(prompt);
            var s = Console.ReadLine() ?? "";
            if (int.TryParse(s, out var v))
            {
                if (min.HasValue && v < min.Value) { Console.WriteLine($"⚠️ Debe ser ≥ {min}"); continue; }
                if (max.HasValue && v > max.Value) { Console.WriteLine($"⚠️ Debe ser ≤ {max}"); continue; }
                return v;
            }
            Console.WriteLine("⚠️ Número inválido. Intenta de nuevo.");
        }
    }

    public static double ReadDouble(string prompt, double? min = null, double? max = null)
    {
        while (true)
        {
            Console.Write(prompt);
            var s = Console.ReadLine() ?? "";
            if (double.TryParse(s, out var v))
            {
                if (min.HasValue && v < min.Value) { Console.WriteLine($"⚠️ Debe ser ≥ {min}"); continue; }
                if (max.HasValue && v > max.Value) { Console.WriteLine($"⚠️ Debe ser ≤ {max}"); continue; }
                return v;
            }
            Console.WriteLine("⚠️ Número inválido. Intenta de nuevo.");
        }
    }

    public static decimal ReadDecimal(string prompt, decimal? min = null, decimal? max = null)
    {
        while (true)
        {
            Console.Write(prompt);
            var s = Console.ReadLine() ?? "";
            if (decimal.TryParse(s, out var v))
            {
                if (min.HasValue && v < min.Value) { Console.WriteLine($"⚠️ Debe ser ≥ {min}"); continue; }
                if (max.HasValue && v > max.Value) { Console.WriteLine($"⚠️ Debe ser ≤ {max}"); continue; }
                return v;
            }
            Console.WriteLine("⚠️ Número inválido. Intenta de nuevo.");
        }
    }
}
