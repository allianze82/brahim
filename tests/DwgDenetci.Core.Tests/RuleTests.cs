using DwgDenetci.Core;
using DwgDenetci.Core.Model;
using DwgDenetci.Core.Norms;
using DwgDenetci.Core.Rules;

namespace DwgDenetci.Core.Tests;

public class RuleTests
{
    private static readonly NormSet Norms = NormSet.LoadDefault();

    private static CadRoom Rect(double w, double h, string? label, string handle = "R1") =>
        new(handle, "A-AREA", new List<Point2> { new(0, 0), new(w, 0), new(w, h), new(0, h) }, label);

    private static IReadOnlyList<Finding> Run(IRule rule, double metersPerUnit, params CadEntity[] e) =>
        new RuleEngine(Norms, new[] { rule }).Run(new DrawingSnapshot
        {
            Entities = e,
            MetersPerUnit = metersPerUnit,
        });

    [Fact]
    public void Norm_dosyasi_yuklenir()
    {
        Assert.Contains("2.7-3", Norms.Name);
        Assert.Equal(7, Norms.Rooms.Count);
    }

    [Theory]
    [InlineData("YATAQ OTAĞI", "yataq")]
    [InlineData("Yatak odası", "yataq")]
    [InlineData("ümumi otaq", "qonaq")]
    [InlineData("Mətbəx", "metbex")]
    [InlineData("Birləşmiş sanitar qovşaq", "sanitar-qovsaq")]
    [InlineData("WC", "ayaqyolu")]
    public void Oda_etiketi_tanınır(string label, string expectedId)
    {
        Assert.Equal(expectedId, Norms.ResolveRoom(label)?.Id);
    }

    [Fact]
    public void Kisa_anahtar_kelime_baska_kelime_icinde_eslesmez()
    {
        Assert.Null(Norms.ResolveRoom("AWCX"));
    }

    [Fact]
    public void Yataq_3x4_m_uygundur()
    {
        Assert.Empty(Run(new RoomDimensionRule(), 1.0, Rect(3.0, 4.0, "Yataq otağı")));
    }

    [Fact]
    public void Yataq_eni_2_8_m_kritikdir()
    {
        var f = Run(new RoomDimensionRule(), 1.0, Rect(2.8, 4.0, "Yataq otağı"));
        Assert.Contains(f, x => x.Severity == Severity.Kritik && x.NormRef == "AzDTN 2.7-3, 5.1");
    }

    [Fact]
    public void Milimetre_cizimde_birim_donusumu_dogrudur()
    {
        Assert.Empty(Run(new RoomDimensionRule(), 0.001, Rect(3000, 4000, "YATAQ")));
        Assert.NotEmpty(Run(new RoomDimensionRule(), 0.001, Rect(2900, 4000, "YATAQ")));
    }

    [Fact]
    public void Hamam_alani_tovsiyeden_azsa_yalniz_LOW()
    {
        // 1.6 x 1.9 = 3.04 m² < 3.2 m² (tövsiyə), en 1.6 m ≥ 1.5 m
        var f = Run(new RoomDimensionRule(), 1.0, Rect(1.6, 1.9, "Hamam"));
        var single = Assert.Single(f);
        Assert.Equal("LOW", single.Code);
    }

    [Fact]
    public void Etiketsiz_oda_raporlanir()
    {
        var single = Assert.Single(Run(new RoomDimensionRule(), 1.0, Rect(3, 4, null)));
        Assert.Equal(Severity.Kicik, single.Severity);
    }

    [Fact]
    public void Sifir_uzunluklu_cizgi_bulunur()
    {
        var f = Run(new ZeroLengthLineRule(), 0.001,
            new CadLine("L1", "A-WALL", new(10, 10), new(10, 10)),
            new CadLine("L2", "A-WALL", new(0, 0), new(1000, 0)));
        Assert.Equal("L1", Assert.Single(f).EntityHandle);
    }

    [Fact]
    public void Sifir_katmani_ve_standart_disi_katman_bulunur()
    {
        var drawing = new DrawingSnapshot
        {
            Entities = new CadEntity[] { new CadGeneric("C1", "0", "Circle") },
            LayerNames = new[] { "0", "A-WALL", "duvar eski" },
        };
        var f = new RuleEngine(Norms, new IRule[] { new LayerRule() }).Run(drawing);

        Assert.Contains(f, x => x.Severity == Severity.Orta && x.EntityHandle == "C1");
        Assert.Contains(f, x => x.Severity == Severity.Kicik && x.Message.Contains("duvar eski"));
        Assert.Equal(2, f.Count);
    }

    [Fact]
    public void Dikdortgenin_min_genisligi_kisa_kenaridir()
    {
        var pts = new List<Point2> { new(0, 0), new(5, 0), new(5, 2), new(0, 2) };
        Assert.Equal(2.0, Geometry.MinWidth(pts), 6);
        Assert.Equal(10.0, Geometry.Area(pts), 6);
    }
}
