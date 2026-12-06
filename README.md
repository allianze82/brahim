# DwgDenetci

AutoCAD 2025 için DWG denetim eklentisi. Çizimdeki CAD hijyeni hatalarını ve norm uyumsuzluklarını
Kritik (ERR) / Orta (MED) / Kiçik (LOW) olarak raporlar.

## İlk sürümdeki kontroller

| Kural | Kontrol | Önem |
|---|---|---|
| CAD-LAYER | "0" katmanında çizilmiş nesne | MED |
| CAD-LAYER | Standart dışı katman adı (`A-WALL` biçimi beklenir) | LOW |
| CAD-ZEROLEN | Sıfır uzunluklu çizgi | LOW |
| AZ-ROOM | Oda eni < AzDTN 2.7-3, 5.1 minimumu (zorunlu) | ERR |
| AZ-ROOM | Oda alanı < AzDTN 2.7-3, 5.1 tavsiyesi | LOW |
| AZ-ROOM | Oda tipi tanınmadı / etiket yok | LOW |

## Çizim hazırlığı
- Odaları **kapalı polyline** olarak `A-AREA`, `A-ROOM`, `ODA` veya `OTAQ` katmanına çiz.
- Oda adını (ör. `YATAQ OTAĞI`, `Mətbəx`, `Hamam`) polyline'ın **içine** TEXT/MTEXT olarak yaz.
- `INSUNITS` doğru ayarlı olmalı (tanımsızsa mm kabul edilir).

## Kurulum (Windows)
```
dotnet build src/DwgDenetci.Plugin -c Release
```
AutoCAD'de `NETLOAD` → `src/DwgDenetci.Plugin/bin/Release/net8.0-windows/DwgDenetci.Plugin.dll` → `DWGDENETLE`

AutoCAD farklı klasördeyse: `dotnet build src/DwgDenetci.Plugin -p:AcadDir="D:\Autodesk\AutoCAD 2025"`

## Test
```
dotnet test tests/DwgDenetci.Core.Tests/DwgDenetci.Core.Tests.csproj
```
