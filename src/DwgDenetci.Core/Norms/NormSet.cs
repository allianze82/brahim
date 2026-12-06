using System.Text.Json;
using System.Text.RegularExpressions;

namespace DwgDenetci.Core.Norms;

public sealed class NormSet
{
    public string Name { get; set; } = "";
    public string Scope { get; set; } = "";
    public string? EffectiveDate { get; set; }
    public CadHygieneNorms CadHygiene { get; set; } = new();
    public List<RoomNorm> Rooms { get; set; } = new();

    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
    };

    public static NormSet FromJson(string json) =>
        JsonSerializer.Deserialize<NormSet>(json, Options)
        ?? throw new InvalidDataException("Norm JSON boş.");

    /// <summary>Gömülü varsayılan norm seti (AzDTN 2.7-3).</summary>
    public static NormSet LoadDefault()
    {
        var asm = typeof(NormSet).Assembly;
        using var s = asm.GetManifestResourceStream("DwgDenetci.Core.Norms.default.json")
            ?? throw new InvalidOperationException("Gömülü norm dosyası bulunamadı.");
        using var r = new StreamReader(s);
        return FromJson(r.ReadToEnd());
    }

    /// <summary>Oda etiketinden norm tipini bulur. Listede ilk eşleşen kazanır.</summary>
    public RoomNorm? ResolveRoom(string? label)
    {
        if (string.IsNullOrWhiteSpace(label)) return null;
        var text = Normalize(label);
        return Rooms.FirstOrDefault(r => r.Keywords.Any(k => ContainsWord(text, Normalize(k))));
    }

    /// <summary>Büyük harf + Türkçe/Azerice İ→I eşitleme, böylece "İ" ve "I" aynı sayılır.</summary>
    public static string Normalize(string s) =>
        s.ToUpperInvariant().Replace('İ', 'I').Replace('ı', 'I');

    // "WC" gibi kısa anahtarların başka kelimelerin içinde eşleşmesini önler.
    private static bool ContainsWord(string text, string keyword) =>
        Regex.IsMatch(text, $@"(^|[^\p{{L}}]){Regex.Escape(keyword)}");
}

public sealed class CadHygieneNorms
{
    public string LayerPattern { get; set; } = "^[A-Z]{1,2}-[A-Z0-9_-]+$";
    public double MinLineLengthM { get; set; } = 0.001;
    public List<string> RoomLayers { get; set; } = new();
}

public sealed class RoomNorm
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public List<string> Keywords { get; set; } = new();

    /// <summary>Məcburi (AzDTN 2.7-3, 5.1).</summary>
    public double? MinWidthM { get; set; }

    /// <summary>Tövsiyə xarakterli.</summary>
    public double? MinAreaM2 { get; set; }

    public string? Note { get; set; }
    public string Ref { get; set; } = "";
}
