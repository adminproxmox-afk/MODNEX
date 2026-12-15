using System.Diagnostics;
using System.Globalization;
using Modnex.Launcher.Core.Contracts;

namespace Modnex.Launcher.Infrastructure.Logging;

/// <summary>
/// Lightweight logger for the desktop foundation. Uses configured System.Diagnostics.Trace listeners;
/// it does not create a persistent log file.
/// </summary>
public sealed class TraceAppLogger : IAppLogger
{
    private static readonly string[] SensitiveKeyFragments = ["password", "secret", "token", "apikey", "authorization", "credential"];

    public void Info(string message, IReadOnlyDictionary<string, object?>? properties = null) =>
        Write("INFO", message, properties, null);

    public void Warning(string message, IReadOnlyDictionary<string, object?>? properties = null) =>
        Write("WARN", message, properties, null);

    public void Error(string message, Exception? exception = null, IReadOnlyDictionary<string, object?>? properties = null) =>
        Write("ERROR", message, properties, exception);

    private static void Write(string level, string message, IReadOnlyDictionary<string, object?>? properties, Exception? exception)
    {
        var safeMessage = Sanitize(message);
        var safeProperties = properties is null
            ? string.Empty
            : string.Join(" ", properties.OrderBy(pair => pair.Key, StringComparer.Ordinal).Select(pair =>
            {
                var safeValue = IsSensitiveKey(pair.Key)
                    ? "[REDACTED]"
                    : Sanitize(Convert.ToString(pair.Value, CultureInfo.InvariantCulture) ?? "null");
                return $"{Sanitize(pair.Key)}={safeValue}";
            }));
        var exceptionType = exception is null ? string.Empty : $" exceptionType={Sanitize(exception.GetType().Name)}";

        try
        {
            Trace.WriteLine($"{DateTimeOffset.UtcNow:O} [{level}] {safeMessage} {safeProperties}{exceptionType}".TrimEnd());
        }
        catch
        {
            // A broken trace listener must not take down the launcher.
        }
    }

    private static bool IsSensitiveKey(string key)
    {
        var normalized = key.Replace("_", string.Empty, StringComparison.Ordinal)
            .Replace("-", string.Empty, StringComparison.Ordinal)
            .ToLowerInvariant();
        return SensitiveKeyFragments.Any(normalized.Contains);
    }

    private static string Sanitize(string value) => value.Replace('\r', ' ').Replace('\n', ' ').Trim();
}
