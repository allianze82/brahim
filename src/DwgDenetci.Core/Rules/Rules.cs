using System.Globalization;
using System.Text.RegularExpressions;
using DwgDenetci.Core.Model;
using DwgDenetci.Core.Norms;

namespace DwgDenetci.Core.Rules;

public interface IRule
{
    string Id { get; }
    IEnumerable<Finding> Check(DrawingSnapshot drawing, NormSet norms);
}

/// <summary>CAD hijyeni: "0" katmanında çizim ve katman adı standardı.</summary>
public sealed class LayerRule : IRule
{
    public string Id => "CAD-LAYER";

    public IEnumerable<Finding> Check(DrawingSnapshot d, NormSet norms)
    {
        foreach (var e in d.Entities.Where(e => e.Layer == "0"))
        {
            yield return new Finding(Id, Severity.Orta,
                "Obyekt \"0\" layında çəkilib", e.Handle);
        }

        var pattern = new Regex(norms.CadHygiene.LayerPattern);
        foreach (var name in d.LayerNames)
        {
            if (name == "0" || name.Equals("Defpoints", StringComparison.OrdinalIgnoreCase)) continue;
            if (!pattern.IsMatch(name))
            {
                yield return new Finding(Id, Severity.Kicik,
                    $"Lay adı standarta uyğun deyil: \"{name}\" (gözlənilən: {norms.CadHygiene.LayerPattern})");
            }
        }
    }
}

/// <summary>CAD hijyeni: sıfır uzunluklu çizgiler.</summary>
public sealed class ZeroLengthLineRule : IRule
{
    public string Id => "CAD-ZEROLEN";

    public IEnumerable<Finding> Check(DrawingSnapshot d, NormSet norms)
    {
        foreach (var line in d.Of<CadLine>())
        {
            if (line.Length * d.MetersPerUnit < norms.CadHygiene.MinLineLengthM)
            {
                yield return new Finding(Id, Severity.Kicik,
                    "Sıfır uzunluqlu xətt", line.Handle);
            }
        }
    }
}

/// <summary>AzDTN 2.7-3, 5.1: otaq eni (məcburi) və sahəsi (tövsiyə).</summary>
public sealed class RoomDimensionRule : IRule
{
    public string Id => "AZ-ROOM";

    private static string F(double v) => v.ToString("0.00", CultureInfo.InvariantCulture);

    public IEnumerable<Finding> Check(DrawingSnapshot d, NormSet norms)
    {
        foreach (var room in d.Of<CadRoom>())
        {
            var norm = norms.ResolveRoom(room.Label);
            if (norm is null)
            {
                yield return new Finding(Id, Severity.Kicik,
                    $"Otaq tipi tanınmadı: \"{room.Label ?? "(etiket yoxdur)"}\"", room.Handle);
                continue;
            }

            double width = Geometry.MinWidth(room.Boundary) * d.MetersPerUnit;
            double area = Geometry.Area(room.Boundary) * d.MetersPerUnit * d.MetersPerUnit;

            if (norm.MinWidthM is double minW && width + 1e-6 < minW)
            {
                yield return new Finding(Id, Severity.Kritik,
                    $"{norm.Name}: en {F(width)} m < tələb olunan {F(minW)} m",
                    room.Handle, norm.Ref);
            }

            if (norm.MinAreaM2 is double minA && area + 1e-6 < minA)
            {
                yield return new Finding(Id, Severity.Kicik,
                    $"{norm.Name}: sahə {F(area)} m² < tövsiyə olunan {F(minA)} m²" +
                    (norm.Note is null ? "" : $" — {norm.Note}"),
                    room.Handle, norm.Ref);
            }
        }
    }
}
