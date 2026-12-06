# DwgDenetci — Claude talimatları

AutoCAD 2025 (.NET 8) eklentisi: DWG çizimlerinde CAD hijyeni ve norm uyumsuzluklarını bulur.
Hedef normlar: Azerbaycan (AzDTN, AZS, SNiP) ve Türkiye (TBDY 2018, TS 500, BYKHY, İmar).

## Mimari
- `src/DwgDenetci.Core` — AutoCAD'e bağımlı DEĞİL (net8.0). Model, kurallar, norm tabloları, rapor.
  Tüm kural mantığı burada yazılır ve Linux'ta test edilir.
- `src/DwgDenetci.Plugin` — net8.0-windows. Sadece DWG → `DrawingSnapshot` dönüşümü ve komutlar.
  AutoCAD DLL'leri `$(AcadDir)` yolundan alınır; bulut/CI ortamında DERLENMEZ.
- `tests/DwgDenetci.Core.Tests` — xUnit. Her yeni kurala en az bir geçen ve bir kalan test ekle.

## Kurallar
- Yeni kural: `IRule` uygula, `RuleEngine.DefaultRules()` listesine ekle, test yaz.
- Norm değerleri koda gömülmez; `src/DwgDenetci.Core/Norms/*.json` içine yazılır.
- Sadece kaynak belgeden doğrulanmış değer kullan. Doğrulanmamış değer eklenecekse JSON'da
  `"note": "dəqiqləşdirilməlidir"` ile işaretle ve bulguyu en fazla Kiçik (LOW) yap.
- Önem dereceleri: Kritik (ERR) = zorunlu norm ihlali, Orta (MED) = CAD/koordinasyon hatası,
  Kiçik (LOW) = tavsiye veya standart dışı.
- Bulgu mesajları Azerbaycan Türkçesiyle, norm referansı `NormRef` alanında ("AzDTN 2.7-3, 5.1").

## Komutlar
- Test: `dotnet test tests/DwgDenetci.Core.Tests/DwgDenetci.Core.Tests.csproj`
- Plugin (Windows): `dotnet build src/DwgDenetci.Plugin -c Release`, AutoCAD'de `NETLOAD`, sonra `DWGDENETLE`

## Bilinen sınırlamalar
- Oda genişliği dışbükey zarftan hesaplanır; L biçimli odalarda dar kısmı kaçırabilir.
- Polyline yay (bulge) segmentleri düz kabul edilir.
- Sadece ModelSpace okunur; blok içleri ve XREF'ler henüz denetlenmez.
- Mevcut norm seti yalnızca AzDTN 2.7-3 (fərdi yaşayış evləri). TR normları henüz eklenmedi.
