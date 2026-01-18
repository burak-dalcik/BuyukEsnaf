# BuyukEsnaf

.NET 9.0 MVC ile geliştirilmiş ön muhasebe uygulaması.

## Özellikler

- **Müşteri (Cari) Yönetimi**: Müşteri ekleme, düzenleme, silme ve listeleme
- **Fatura Yönetimi**: Gelen ve giden fatura oluşturma, düzenleme ve yönetimi
- **Fatura Kalemleri**: Faturalara kalem ekleme ve otomatik toplam hesaplama
- **Dashboard**: Özet istatistikler ve son faturalar
- **SQLite Veritabanı**: Entity Framework Core ile veritabanı yönetimi

## Teknolojiler

- .NET 9.0
- ASP.NET Core MVC
- Entity Framework Core 9.0
- SQLite
- Bootstrap 5

## Kurulum

1. Projeyi klonlayın:
```bash
git clone https://github.com/burak-dalcik/BuyukEsnaf.git
```

2. Proje dizinine gidin:
```bash
cd BuyukEsnaf/BuyukEsnaf
```

3. Bağımlılıkları yükleyin:
```bash
dotnet restore
```

4. Veritabanını oluşturun:
```bash
dotnet ef database update
```

5. Uygulamayı çalıştırın:
```bash
dotnet run
```

## Kullanım

Uygulama çalıştıktan sonra tarayıcınızda `https://localhost:5001` veya `http://localhost:5000` adresine gidin.

## Proje Yapısı

- `Controllers/`: MVC Controller'ları
- `Models/`: Veri modelleri
- `Views/`: Razor view'ları
- `Data/`: DbContext ve veritabanı yapılandırması

## Lisans

Bu proje eğitim amaçlı geliştirilmiştir.
