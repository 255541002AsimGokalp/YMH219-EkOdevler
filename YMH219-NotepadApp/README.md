# YMH219 - Not Defteri Uygulaması (File I/O & JSON Serileştirme)

## Proje Açıklaması
Nesne Tabanlı Programlama (YMH 219) dersi kapsamında geliştirilmiş, notları JSON formatında kalıcı olarak saklayan C#/.NET Windows Forms masaüstü not defteri uygulamasıdır. Uygulama kapatılıp yeniden açıldığında kayıtlı notlar otomatik olarak geri yüklenir.

## Kullanılan Teknoloji ve Kütüphaneler
- **Dil:** C#
- **Platform:** .NET 8.0 (Windows Forms)
- **Dosya İşlemleri:** `System.IO` (`File`, `StreamReader`, `StreamWriter`)
- **Serileştirme:** `System.Text.Json` (`JsonSerializer`)
- **IDE:** Visual Studio 2022

## Kurulum ve Çalıştırma Adımları
1. Depoyu bilgisayarınıza klonlayın:
   ```bash
   git clone https://github.com/255541002AsimGokalp/YMH219-NotepadApp.git
   ```
2. `YMH219-NotepadApp.sln` dosyasını Visual Studio ile açın.
3. Üst menüden **Başlat (F5)** butonuna basarak uygulamayı derleyip çalıştırın.

## Uygulamanın Temel Özellikleri
- **Not Yönetimi (CRUD):** Başlık, kategori ve içerikten oluşan not ekleme, listeleme, düzenleme ve silme.
- **JSON Serileştirme ve Kalıcılık:** Notların `List<Not>` koleksiyonu üzerinden `notlar.json` dosyasına kaydedilmesi ve uygulama açılışında otomatik yüklenmesi.
- **Düz Metin (.txt) Dışa Aktarma:** Seçili notun başlık, kategori ve tarih bilgileriyle birlikte `.txt` dosyasına aktarılması.
- **Arama ve Kategori Filtreleme:** Başlık veya içeriğe göre anlık arama ve kategori bazlı filtreleme.
- **Tarih Takibi:** Her not için oluşturma ve son düzenleme tarihlerinin otomatik tutulması.
- **Hata Yönetimi:** Eksik veya bozuk JSON dosyaları için kontrollü hata yakalama ve kullanıcı bildirimi.

## Ekran Görüntüleri
### 1. Not Ekleme, Listeleme ve Kategori Filtreleme
![Not Defteri Ana Ekranı](screenshots/screenshot1.png)

### 2. Not Düzenleme ve .txt Olarak Dışa Aktarma
![Not Düzenleme ve Dışa Aktarma](screenshots/screenshot2.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- Uygulama Windows Forms tabanlı olduğu için yalnızca Windows işletim sisteminde çalışır.
- Varsayılan kayıt dosyası (`notlar.json`) uygulamanın çalıştığı dizinde otomatik oluşturulur.

## Öğrenci Bilgileri
- **Ad Soyad:** Asım Gökalp
- **Öğrenci No:** 255541002
- **GitHub:** [255541002AsimGokalp](https://github.com/255541002AsimGokalp)
