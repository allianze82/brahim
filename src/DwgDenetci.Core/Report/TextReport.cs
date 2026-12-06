using System.Text;
using DwgDenetci.Core.Model;
using DwgDenetci.Core.Norms;

namespace DwgDenetci.Core.Report;

public static class TextReport
{
    public static string Build(IReadOnlyList<Finding> findings, NormSet norms)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"DwgDenetci — {norms.Name}");
        sb.AppendLine($"Tətbiq sahəsi: {norms.Scope}");
        sb.AppendLine(
            $"Kritik: {Count(findings, Severity.Kritik)} | " +
            $"Orta: {Count(findings, Severity.Orta)} | " +
            $"Kiçik: {Count(findings, Severity.Kicik)}");
        sb.AppendLine(new string('-', 60));

        if (findings.Count == 0)
        {
            sb.AppendLine("Uyğunsuzluq tapılmadı.");
        }
        else
        {
            foreach (var f in findings) sb.AppendLine(f.ToString());
        }
        return sb.ToString();
    }

    private static int Count(IReadOnlyList<Finding> f, Severity s) => f.Count(x => x.Severity == s);
}
