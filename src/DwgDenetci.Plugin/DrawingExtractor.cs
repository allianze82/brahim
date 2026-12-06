using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using DwgDenetci.Core.Model;
using DwgDenetci.Core.Norms;

namespace DwgDenetci.Plugin;

/// <summary>DWG veritabanını AutoCAD'den bağımsız DrawingSnapshot'a çevirir.</summary>
internal static class DrawingExtractor
{
    public static DrawingSnapshot Extract(Database db, NormSet norms)
    {
        var roomLayers = new HashSet<string>(norms.CadHygiene.RoomLayers, StringComparer.OrdinalIgnoreCase);
        var entities = new List<CadEntity>();
        var layerNames = new List<string>();
        var roomPolys = new List<(string Handle, string Layer, List<Point2> Pts)>();
        var texts = new List<(Point2 Pos, string Text)>();

        using (var tr = db.TransactionManager.StartOpenCloseTransaction())
        {
            var lt = (LayerTable)tr.GetObject(db.LayerTableId, OpenMode.ForRead);
            foreach (ObjectId id in lt)
            {
                var ltr = (LayerTableRecord)tr.GetObject(id, OpenMode.ForRead);
                layerNames.Add(ltr.Name);
            }

            var bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
            var ms = (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForRead);

            foreach (ObjectId id in ms)
            {
                if (tr.GetObject(id, OpenMode.ForRead) is not Entity ent) continue;
                string handle = ent.Handle.ToString();

                switch (ent)
                {
                    case Line ln:
                        entities.Add(new CadLine(handle, ln.Layer, P(ln.StartPoint), P(ln.EndPoint)));
                        break;

                    case Polyline pl when pl.Closed && roomLayers.Contains(pl.Layer):
                        // Not: yay (bulge) segmentleri şimdilik düz kabul edilir.
                        var pts = new List<Point2>();
                        for (int i = 0; i < pl.NumberOfVertices; i++)
                        {
                            var v = pl.GetPoint2dAt(i);
                            pts.Add(new Point2(v.X, v.Y));
                        }
                        roomPolys.Add((handle, pl.Layer, pts));
                        break;

                    case DBText t:
                        texts.Add((P(t.Position), t.TextString));
                        entities.Add(new CadGeneric(handle, ent.Layer, "TEXT"));
                        break;

                    case MText mt:
                        texts.Add((P(mt.Location), mt.Text));
                        entities.Add(new CadGeneric(handle, ent.Layer, "MTEXT"));
                        break;

                    default:
                        entities.Add(new CadGeneric(handle, ent.Layer, ent.GetType().Name));
                        break;
                }
            }

            tr.Commit();
        }

        foreach (var (handle, layer, pts) in roomPolys)
        {
            string? label = texts.FirstOrDefault(t => DwgDenetci.Core.Model.Geometry.Contains(pts, t.Pos)).Text;
            entities.Add(new CadRoom(handle, layer, pts, label));
        }

        return new DrawingSnapshot
        {
            Entities = entities,
            LayerNames = layerNames,
            MetersPerUnit = MetersPerUnit(db.Insunits),
        };
    }

    private static Point2 P(Point3d p) => new(p.X, p.Y);

    private static double MetersPerUnit(UnitsValue u) => u switch
    {
        UnitsValue.Millimeters => 0.001,
        UnitsValue.Centimeters => 0.01,
        UnitsValue.Decimeters => 0.1,
        UnitsValue.Meters => 1.0,
        UnitsValue.Inches => 0.0254,
        UnitsValue.Feet => 0.3048,
        _ => 0.001, // INSUNITS tanımsızsa mm varsayılır
    };
}
