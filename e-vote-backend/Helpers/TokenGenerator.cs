using System.Security.Cryptography;

namespace EVote.Helpers;

public static class TokenGenerator
{
    // tanpa 0/O/1/I supaya tidak membingungkan saat diketik
    private const string Chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

    public static string Generate()
        => $"EV-{Part()}-{Part()}";

    private static string Part()
    {
        var buf = new char[4];
        for (int i = 0; i < buf.Length; i++)
            buf[i] = Chars[RandomNumberGenerator.GetInt32(Chars.Length)];
        return new string(buf);
    }
}
