# Virüs / Antivirüs Masaüstü Uygulaması

Modern ve kullanıcı dostu bir C# WPF masaüstü uygulaması. Bu uygulama, dosya ve klasörleri tarayarak şüpheli içerikleri tespit eder.

## 🎯 Özellikler

- ✅ **Dosya ve Klasör Seçme**: Tek dosya veya tüm klasörü tarayabilme
- ✅ **Gerçek Zamanlı Tarama**: İlerleme çubuğu ile tarama durumu takibi
- ✅ **Şüpheli Dosya Listeleme**: Tespit edilen tehditlerin detaylı listesi
- ✅ **Durum Göstergeleri**: Temiz/Tehlikeli durum görsel göstergeleri
- ✅ **Modern Arayüz**: Kullanıcı dostu ve modern WPF tasarımı
- ✅ **Güvenli Simülasyon**: Gerçek zararlı yazılım üretmeden eğitim amaçlı çalışma

## 🛠️ Teknolojiler

- **.NET 6.0**
- **WPF (Windows Presentation Foundation)**
- **C#**

## 📋 Gereksinimler

- .NET 6.0 SDK veya üzeri
- Windows işletim sistemi

## 🚀 Kurulum ve Çalıştırma

1. Projeyi klonlayın veya indirin
2. Terminal/Command Prompt'ta proje dizinine gidin
3. Projeyi derleyin:
   ```bash
   dotnet build
   ```
4. Uygulamayı çalıştırın:
   ```bash
   dotnet run
   ```

## 📖 Kullanım

1. **Dosya Seç**: "📁 Dosya Seç" butonuna tıklayarak tek bir dosyayı seçin
2. **Klasör Seç**: "📂 Klasör Seç" butonuna tıklayarak bir klasörü seçin
3. **Taramayı Başlat**: "🔍 Taramayı Başlat" butonuna tıklayın
4. **Sonuçları İncele**: Tarama sonuçları tabloda görüntülenecektir
   - 🟢 Yeşil: Temiz dosyalar
   - 🔴 Kırmızı: Tehlikeli dosyalar

## ⚠️ Önemli Notlar

- Bu uygulama **eğitim amaçlı** geliştirilmiştir
- Gerçek zararlı yazılım tespiti yapmaz, sadece simülasyon yapar
- İmza tabanlı basit bir kontrol mekanizması kullanır
- Gerçek antivirüs yazılımları çok daha gelişmiş teknolojiler kullanır

## 🔍 Tarama Mantığı

Uygulama şu kriterlere göre dosyaları kontrol eder:

1. **Dosya Adı Kontrolü**: Şüpheli kelimeler içeren dosya adları
2. **İmza Kontrolü**: Dosya içeriğinde belirli imzaların aranması
3. **Uzantı Kontrolü**: Şüpheli dosya uzantıları

## 📁 Proje Yapısı

```
VirusAntivirusApp/
├── Models/
│   └── ScanResult.cs          # Tarama sonuç modeli
├── Services/
│   ├── SignatureDatabase.cs   # İmza veritabanı simülasyonu
│   └── VirusScanner.cs        # Tarama servisi
├── App.xaml                    # Uygulama kaynakları
├── App.xaml.cs                 # Uygulama giriş noktası
├── MainWindow.xaml             # Ana pencere arayüzü
├── MainWindow.xaml.cs          # Ana pencere mantığı
└── VirusAntivirusApp.csproj    # Proje dosyası
```

## 🎨 Arayüz Özellikleri

- Modern ve temiz tasarım
- Renk kodlu durum göstergeleri
- Gerçek zamanlı ilerleme çubuğu
- Detaylı sonuç tablosu
- Kullanıcı dostu hata mesajları

## 📝 Lisans

Bu proje eğitim amaçlı geliştirilmiştir.

