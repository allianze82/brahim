using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Runtime;
using DwgDenetci.Core;
using DwgDenetci.Core.Norms;
using DwgDenetci.Core.Report;
using AcApp = Autodesk.AutoCAD.ApplicationServices.Core.Application;

[assembly: CommandClass(typeof(DwgDenetci.Plugin.Commands))]

namespace DwgDenetci.Plugin;

public class Commands
{
    /// <summary>Aktif çizimi denetler ve raporu komut satırına yazar.</summary>
    [CommandMethod("DWGDENETLE")]
    public void Denetle()
    {
        var doc = AcApp.DocumentManager.MdiActiveDocument;
        if (doc is null) return;

        var ed = doc.Editor;
        try
        {
            var norms = NormSet.LoadDefault();
            var snapshot = DrawingExtractor.Extract(doc.Database, norms);
            var findings = new RuleEngine(norms).Run(snapshot);
            ed.WriteMessage("\n" + TextReport.Build(findings, norms));
        }
        catch (System.Exception ex)
        {
            ed.WriteMessage($"\nDwgDenetci xətası: {ex.Message}");
        }
    }
}
