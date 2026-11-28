# YMH219 - OpenCV ile Yüz Algılama ve Tanıma

## Proje Açıklaması
Nesne Tabanlı Programlama (YMH 219) dersi kapsamında `OpenCvSharp4` kütüphanesi kullanılarak geliştirilmiş, kamera veya resim dosyasından yüz algılayan ve yerel gönüllü örnek veri seti üzerinden temel etiketleme/tanıma yapan Windows Forms uygulamasıdır.

> **Kapsam ve Güvenlik Sınırı:** Bu çalışma yalnızca ders kapsamında yerel ve gönüllü örneklerle çalıştırılmak üzere geliştirilmiştir.

## Kullanılan Teknoloji ve Paketler
- C# / .NET 8.0 (Windows Forms)
- NuGet Paketleri: `OpenCvSharp4`, `OpenCvSharp4.Extensions`, `OpenCvSharp4.runtime.win`
- Haar Cascade modeli (`Models/haarcascade_frontalface_default.xml`)

## Kurulum ve Çalıştırma Adımları
1. Depoyu klonlayın:
   ```bash
   git clone https://github.com/255541002AsimGokalp/YMH219-FaceRecognition.git
   ```
2. `Models/haarcascade_frontalface_default.xml` dosyasının proje içinde bulunduğundan emin olun.
3. `YMH219-FaceRecognition.sln` dosyasını Visual Studio 2022 ile açın ve `F5` ile çalıştırın.
4. Kamerayı başlatın veya bir görüntü seçin; üstteki metin kutusuna etiket yazıp **Örnek Ekle** butonuna basarak en az 2 farklı sınıf/etiket kaydedip canlı tanımayı test edin.

## Uygulamanın Temel Özellikleri
- Canlı kamera akışı (Başlat / Durdur) veya bilgisayardan görüntü seçme
- Haar Cascade ile yüz tespiti ve dikdörtgen çerçeve çizimi
- Uygulama içinden yerel veri setine (`Dataset/`) örnek yüz ekleme
- Tahmin edilen kişi etiketi ve benzerlik güven skoru (%) gösterimi
- Kamera veya model dosyası eksikliğinde açıklayıcı hata yönetimi

## Ekran Görüntüleri
![Yüz Algılama ve Örnek Ekleme](screenshots/screenshot1.png)
![Yüz Tanıma ve Güven Skoru](screenshots/screenshot2.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- Temel yerel demonstrasyon amaçlı normalize histogram/şablon eşleştirme kullanır; aydınlatma ve açı değişimleri güven skorunu etkileyebilir.

## Öğrenci Bilgileri
- **Ad-Soyad:** Asım Gökalp
- **Öğrenci Numarası:** 255541002
