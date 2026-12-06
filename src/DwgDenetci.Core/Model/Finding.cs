namespace DwgDenetci.Core.Model;

/// <summary>Firma rapor formatı: Kritik (ERR) / Orta (MED) / Kiçik (LOW).</summary>
public enum Severity
{
    Kritik,
    Orta,
    Kicik,
}

public sealed record Finding(
    string RuleId,
    Severity Severity,
    string Message,
    string? EntityHandle = null,
    string? NormRef = null)
{
    public string Code => Severity switch
    {
        Severity.Kritik => "ERR",
        Severity.Orta => "MED",
        _ => "LOW",
    };

    public override string ToString() =>
        $"[{Code}] {RuleId}: {Message}" +
        (NormRef is null ? "" : $" ({NormRef})") +
        (EntityHandle is null ? "" : $" #{EntityHandle}");
}
