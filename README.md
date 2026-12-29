# Depo Sevkiyat Sistemi

Nesne Tabanlı Programlama dersi projesi. Sipariş önceliklendirme, FIFO/LIFO toplama,
rota optimizasyonu, paketleme ve irsaliye/etiket üretimi. C#, Windows Forms, SQL Server.

## Proje yapısı
- `Models`: veri sınıfları (Urun, Siparis, StokPartisi ...)
- `Strategies`: ToplamaStratejisi (abstract), FifoStratejisi, LifoStratejisi
- `Documents`: Belge (abstract), Irsaliye, KargoEtiketi
- `Services`: DepoServisi, RotaOptimizasyonu, SiparisOnceliklendirici
- `Data`: IRepository<T> ve repository sınıfları (ADO.NET)
- `Exceptions`: özel exception sınıfları
- `Forms`: AnaForm ve ekranlar (UserControl)

## NTP prensipleri
- Soyutlama: ToplamaStratejisi, Belge, IRepository<T>
- Kalıtım: Fifo/Lifo, Irsaliye/KargoEtiketi
- Polimorfizm: strateji ve belge seçimi
- Kapsülleme: StokPartisi, Siparis

## Veritabanı
Proje, SQL Server Express üzerinde `DepoSevkiyatDB` veritabanı ile ilişkilendirilmiştir; bağlantı yönetimi `Data/VeriTabani.cs` ve repository sınıfları (`IRepository`, `MusteriRepository`, `PaketRepository`, `SiparisRepository`, `StokRepository`, `UrunRepository`) üzerinden yürütülmektedir.

Ana tablolar:
- `dbo.Musteriler`
- `dbo.Urunler`
- `dbo.StokPartileri`
- `dbo.Siparisler`
- `dbo.SiparisKalemleri`
- `dbo.Paketler`
