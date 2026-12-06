namespace DwgDenetci.Core.Model;

/// <summary>AutoCAD'den bağımsız varlık modeli. Plugin, DWG nesnelerini bunlara çevirir.</summary>
public abstract record CadEntity(string Handle, string Layer);

public sealed record CadLine(string Handle, string Layer, Point2 Start, Point2 End)
    : CadEntity(Handle, Layer)
{
    public double Length => Math.Sqrt(Math.Pow(End.X - Start.X, 2) + Math.Pow(End.Y - Start.Y, 2));
}

/// <summary>Kurallarda özel geometrisi kullanılmayan diğer varlıklar (katman kontrolü için).</summary>
public sealed record CadGeneric(string Handle, string Layer, string Kind)
    : CadEntity(Handle, Layer);

/// <summary>Kapalı polyline ile tanımlı oda. Label: içindeki yazı (ör. "YATAQ OTAĞI").</summary>
public sealed record CadRoom(string Handle, string Layer, IReadOnlyList<Point2> Boundary, string? Label)
    : CadEntity(Handle, Layer);

/// <summary>Bir çizimin denetime giren anlık görüntüsü.</summary>
public sealed class DrawingSnapshot
{
    public required IReadOnlyList<CadEntity> Entities { get; init; }
    public IReadOnlyList<string> LayerNames { get; init; } = Array.Empty<string>();

    /// <summary>1 çizim birimi kaç metre? (mm çizim = 0.001)</summary>
    public double MetersPerUnit { get; init; } = 0.001;

    public IEnumerable<T> Of<T>() where T : CadEntity => Entities.OfType<T>();
}
