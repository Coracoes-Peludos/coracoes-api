namespace CoracoesPeludos.Shared.Utils;

public static class CodeGenerator
{
    private static readonly Random _random = new Random();
    private static readonly object _lockObject = new object();

    public static string GenerateAlphanumericCode(int length = 8)
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

        lock (_lockObject)
        {
            return new string(Enumerable.Range(0, length)
                .Select(_ => chars[_random.Next(chars.Length)])
                .ToArray());
        }
    }

    public static string GenerateNumericCode(int length = 6)
    {
        const string digits = "0123456789";

        lock (_lockObject)
        {
            return new string(Enumerable.Range(0, length)
                .Select(_ => digits[_random.Next(digits.Length)])
                .ToArray());
        }
    }

    public static string GenerateMixedCode(int length = 8, bool includeLowercase = false)
    {
        var chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        if (includeLowercase)
        {
            chars += "abcdefghijklmnopqrstuvwxyz";
        }

        lock (_lockObject)
        {
            return new string(Enumerable.Range(0, length)
                .Select(_ => chars[_random.Next(chars.Length)])
                .ToArray());
        }
    }

    public static string GenerateReadableCode(int length = 8)
    {
        // Remove caracteres ambíguos (0, O, 1, I, etc.)
        const string readableChars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

        lock (_lockObject)
        {
            return new string(Enumerable.Range(0, length)
                .Select(_ => readableChars[_random.Next(readableChars.Length)])
                .ToArray());
        }
    }
}
