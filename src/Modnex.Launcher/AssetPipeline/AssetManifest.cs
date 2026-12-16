using System.Collections.Immutable;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Unicode;
using Modnex.Launcher.Core.Contracts;

namespace Modnex.Launcher.AssetPipeline;

public enum AssetKind { Texture, Model, Sound }
public enum AssetOrigin { Original, ThirdParty, Generated }

public sealed record AssetTransform(string Tool, string Version, string Settings, string OutputSha256);

public sealed record AssetEntry(
    string RelativePath, AssetKind Kind, AssetOrigin Origin, string Source, string? Attribution,
    string? License, string SourceSha256, string ImportSettings, ImmutableArray<AssetTransform> History)
{
    // A step consumes the previous output, starting with the declared source digest.
    public string GetContentHash() => History.IsEmpty ? SourceSha256 : History[^1].OutputSha256;
}

/// <summary>Immutable, validated metadata. No path resolution, file access or license verification.</summary>
public sealed class AssetManifest
{
    public const int MaxBytes = 256 * 1024;
    public const int MaxEntries = 64;
    private const int SchemaVersion = 1;
    private sealed record Document(int SchemaVersion, ImmutableArray<AssetEntry> Assets);

    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Cyrillic),
        Converters =
        {
            new StrictEnumConverter<AssetKind>(),
            new StrictEnumConverter<AssetOrigin>()
        },
        RespectRequiredConstructorParameters = true,
        RespectNullableAnnotations = true,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        AllowDuplicateProperties = false,
        MaxDepth = 10,
        WriteIndented = true
    };

    private sealed class StrictEnumConverter<TEnum> : JsonConverter<TEnum>
        where TEnum : struct, Enum
    {
        public override TEnum Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType != JsonTokenType.String)
                throw new JsonException("Expected a single enum name.");

            var name = reader.GetString();
            if (string.IsNullOrEmpty(name)
                || name.Contains(',')
                || !Enum.TryParse<TEnum>(name, ignoreCase: false, out var value)
                || !Enum.IsDefined(value)
                || !string.Equals(Enum.GetName(value), name, StringComparison.Ordinal))
                throw new JsonException("Expected a single, declared enum name.");

            return value;
        }

        public override void Write(Utf8JsonWriter writer, TEnum value, JsonSerializerOptions options)
        {
            var name = Enum.GetName(value)
                ?? throw new JsonException("Cannot serialize an undefined enum value.");
            writer.WriteStringValue(name);
        }
    }

    public static AssetManifest Empty { get; } = new([]);
    public ImmutableArray<AssetEntry> Assets { get; }
    private AssetManifest(ImmutableArray<AssetEntry> assets) => Assets = assets;

    public string ToJson() => JsonSerializer.Serialize(new Document(SchemaVersion, Assets), Options);

    public static AssetManifest Parse(string json)
    {
        if (string.IsNullOrWhiteSpace(json) || Encoding.UTF8.GetByteCount(json) > MaxBytes)
            throw new FormatException("Enter a JSON manifest up to 256 KiB.");

        Document document;
        try
        {
            document = JsonSerializer.Deserialize<Document>(json, Options)
                ?? throw new FormatException("Expected a manifest object.");
        }
        catch (JsonException error)
        {
            throw new FormatException($"Check JSON fields and types near line {1 + (error.LineNumber ?? 0)}.");
        }

        if (document.SchemaVersion != SchemaVersion)
            throw new FormatException("Only asset schema version 1 is supported.");
        if (document.Assets.IsDefault || document.Assets.Length > MaxEntries)
            throw new FormatException($"Supply up to {MaxEntries} asset records.");

        var paths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        for (var i = 0; i < document.Assets.Length; i++)
        {
            var entry = document.Assets[i];
            var label = $"Asset {i + 1}";
            if (entry is null || !Enum.IsDefined(entry.Kind) || !Enum.IsDefined(entry.Origin))
                throw new FormatException($"{label} needs a valid kind and origin.");
            ValidatePath(entry, label);
            if (!paths.Add(entry.RelativePath))
                throw new FormatException($"{label} repeats a path in this manifest.");

            ValidateText(entry.Source, $"{label} source");
            if (!ValidSource(entry.Source))
                throw new FormatException($"{label} needs a source label or a public HTTPS link without credentials or parameters.");
            if (entry.Attribution is not null) ValidateText(entry.Attribution, $"{label} attribution");
            if (entry.License is not null) ValidateText(entry.License, $"{label} license");
            ValidateText(entry.ImportSettings, $"{label} import settings");
            ValidateHash(entry.SourceSha256, $"{label} source");
            if (entry.History.IsDefault || entry.History.Length > 8)
                throw new FormatException($"{label} can have up to eight transformations.");
            for (var j = 0; j < entry.History.Length; j++)
            {
                var step = entry.History[j];
                var stepLabel = $"{label}, step {j + 1}";
                if (step is null) throw new FormatException($"{stepLabel} is empty.");
                ValidateText(step.Tool, $"{stepLabel} tool");
                ValidateText(step.Version, $"{stepLabel} version");
                ValidateText(step.Settings, $"{stepLabel} settings");
                ValidateHash(step.OutputSha256, stepLabel);
            }
        }

        var result = new AssetManifest(document.Assets);
        if (Encoding.UTF8.GetByteCount(result.ToJson()) > MaxBytes)
            throw new FormatException("Formatted manifest exceeds 256 KiB.");
        return result;
    }

    private static bool ValidSource(string source)
    {
        if (source.Contains('\\') || source.StartsWith('/') || source.StartsWith("../") ||
            source != source.Trim()) return false;
        if (!source.Contains(':')) return true;
        return Uri.TryCreate(source, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps &&
               uri.UserInfo.Length == 0 && uri.Query.Length == 0 && uri.Fragment.Length == 0;
    }

    private static void ValidateText(string value, string label)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length > 256 || value.Any(char.IsControl))
            throw new FormatException($"{label} needs one line of up to 256 characters.");
    }

    private static void ValidateHash(string value, string label)
    {
        try
        {
            if (ContractHash.Normalize(value) == value) return;
        }
        catch (ArgumentException) { }
        throw new FormatException($"{label} needs a lowercase SHA-256 digest of 64 hex characters.");
    }

    private static void ValidatePath(AssetEntry entry, string label)
    {
        var path = entry.RelativePath;
        if (string.IsNullOrEmpty(path) || path.Length > 240 || path.Split('/').Any(InvalidSegment))
            throw new FormatException($"{label} needs a relative path with lowercase letters, digits, /, ., _ or -.");
        var extension = entry.Kind switch
        {
            AssetKind.Texture => ".png",
            AssetKind.Model => ".json",
            AssetKind.Sound => ".ogg",
            _ => throw new FormatException($"{label} has an unsupported kind.")
        };
        if (!path.EndsWith(extension, StringComparison.Ordinal))
            throw new FormatException($"{label} must use {extension} for {entry.Kind}.");
    }

    private static bool InvalidSegment(string part)
    {
        if (part.Length == 0 || part.StartsWith('.') || part.EndsWith('.') ||
            part.Any(c => !char.IsAsciiLetterLower(c) && !char.IsAsciiDigit(c) && c is not ('.' or '_' or '-')))
            return true;
        var stem = part.Split('.')[0];
        return stem is "aux" or "con" or "prn" or "nul" ||
               stem.Length == 4 && stem[..3] is "lpt" or "com" && stem[3] is >= '1' and <= '9';
    }
}
