using System.Security.Cryptography;
using System.Text.Json;

namespace Modnex.Launcher.Core.Contracts;

internal static class ContractHash
{
    // Callers that hash a contract payload must version its ordered schema explicitly.
    public static string Compute<T>(T payload) =>
        Convert.ToHexStringLower(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(payload)));

    public static string Normalize(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (value.Length != 64 || !value.All(char.IsAsciiHexDigit))
            throw new ArgumentException("Expected a SHA-256 digest in hexadecimal.", nameof(value));
        return value.ToLowerInvariant();
    }
}
