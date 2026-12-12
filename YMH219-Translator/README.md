# YMH219 - Çok Dilli Sözlük ve Çeviri Uygulaması (API)

## Proje Açıklaması
Nesne Tabanlı Programlama (YMH 219) dersi kapsamında geliştirilmiş, dış bir çeviri web servisine (API) asenkron olarak bağlanarak metin çevirisi yapan C#/.NET Windows Forms uygulamasıdır. `HttpClient` ile yapılan istekler `async/await` kullanılarak arayüzü kilitlemeden yürütülür ve dönen JSON cevabı `System.Text.Json` ile çözümlenir.

## Kullanılan Teknoloji ve Servisler
- **Dil:** C#
- **Platform:** .NET 8.0 (Windows Forms)
- **HTTP İstemcisi:** `System.Net.Http.HttpClient` (`async/await`)
- **JSON Çözümleme:** `System.Text.Json` (`JsonDocument`, `JsonSerializer`)
- **Çeviri API:** [MyMemory Translation API](https://mymemory.translated.net/) — ücretsiz ve API anahtarı gerektirmeyen (keyless) REST API tercih edilmiştir.
- **IDE:** Visual Studio 2022

## Kurulum ve Çalıştırma Adımları
1. Depoyu bilgisayarınıza klonlayın:
   ```bash
   git clone https://github.com/255541002AsimGokalp/YMH219-EkOdevler.git
   ```
2. `YMH219-Translator/YMH219-Translator.sln` dosyasını Visual Studio ile açın.
3. İnternet bağlantınızın aktif olduğundan emin olun ve **Başlat (F5)** butonuna basarak uygulamayı çalıştırın.

## Uygulamanın Temel Özellikleri
- **Çok Dilli Çeviri:** Türkçe, İngilizce, Almanca, Fransızca, İspanyolca, İtalyanca, Rusça, Arapça, Japonca ve Korece dilleri arasında anlık çeviri.
- **Asenkron Çalışma (`async/await`):** Çeviri isteği sürerken arayüz donmaz; alt çubukta yüklenme göstergesi (`ProgressBar`) ve durum bilgisi görüntülenir.
- **Servis Katmanı Kapsüllemesi:** Tüm HTTP istekleri, JSON çözümleme ve hata yönetimi `Services/CeviriServisi.cs` sınıfında ayrıştırılmıştır.
- **Hata Yönetimi:** İnternet kesintisi, zaman aşımı veya servis hatalarında uygulama kapanmaz; kullanıcıya anlaşılır hata mesajı gösterilir.
- **Çeviri Geçmişi ve Dışa Aktarma:** Yapılan çeviriler sağ panelde listelenir, tıklandığında geri yüklenebilir ve `.json` dosyası olarak kaydedilebilir.
- **Dil Değiştirme (`<->`) ve Panoya Kopyalama:** Kaynak ve hedef diller tek tıkla yer değiştirilebilir.

## Ekran Görüntüleri
### 1. Başarılı Çeviri ve Geçmiş Listeleme
![Çeviri Uygulaması Ana Ekranı](screenshots/screenshot1.png)

### 2. Çevrimdışı / Ağ Hatası Yönetimi
![Çevrimdışı Hata Mesajı](screenshots/screenshot2.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- Uygulama Windows Forms tabanlı olduğu için yalnızca Windows işletim sisteminde çalışır.
- Ücretsiz MyMemory API tek istekte 500 karakter sınırı ve günlük istek limiti uygular; API anahtarı gerektirmediği için depoda gizli anahtar barındırılmaz.
- Çalışması için aktif internet bağlantısı gereklidir.

## Öğrenci Bilgileri
- **Ad Soyad:** Asım Gökalp
- **Öğrenci No:** 255541002
- **GitHub:** [255541002AsimGokalp](https://github.com/255541002AsimGokalp)
