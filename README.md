Bu proje, Nesne Tabanlı Programlama (YMH 219) dersi kapsamında C# ve .NET Windows Forms kullanılarak geliştirilmiş, asenkron web API entegrasyonuna sahip masaüstü çeviri uygulamasıdır.

## Uygulamanın Temel Özellikleri

* **Çok Dilli Çeviri Desteği:** Türkçe, İngilizce, Almanca, Fransızca, İspanyolca, İtalyanca, Rusça, Arapça ve Japonca dilleri arasında çift yönlü metin çevirisi.
* **Asenkron Mimari (`async/await`):** Ağ istekleri kullanıcı arayüzünü (UI thread) bloklamadan arka planda yürütülür; işlem sırasında ilerleme çubuğu (`ProgressBar`) ile kullanıcıya görsel geri bildirim sağlanır.
* **Hızlı Dil Değiştirme ve Temizleme:** Tek tıkla kaynak ve hedef dilleri ile metin alanlarını karşılıklı değiştirme (`Değiştir`) ve alanları sıfırlama.
* **Kapsamlı Hata Yönetimi:** İnternet bağlantısı kesintisi, zaman aşımı, HTTP hataları ve boş girdi durumları özel `TranslationException` sınıfı ile yakalanarak uygulama çökmeden kullanıcıya anlaşılır mesajlar gösterilir.
* **Katmanlı Mimari (Separation of Concerns):** İş mantığı ve API iletişimi (`Translator.Core`), arayüz katmanından (`Translator.WinForms`) tamamen izole edilmiştir.

## Kullanılan Teknolojiler ve API Tercihi

* **Dil ve Platform:** C# / .NET 10.0
* **Arayüz:** Windows Forms
* **HTTP ve JSON İşlemleri:** `System.Net.Http.HttpClient` ve `System.Text.Json`
* **Çeviri Servisi (API):** Ücretsiz ve API anahtarı gerektirmeyen (keyless) çeviri uç noktası (`GoogleTranslationService` — `translate.googleapis.com`).

## Kurulum ve Çalıştırma Adımları
1. Depoyu bilgisayarınıza klonlayın:
   ```bash
   git clone https://github.com/GurkanBugdaycioglu/YMH219-Translator.git
   ```
2. Visual Studio ile: YMH219-Translator.slnx dosyasını açın, Translator.WinForms projesinin başlangıç projesi olduğundan emin olun ve F5 tuşuna basın.

## Ekran Görüntüleri
| Başarılı Çeviri Ekranı | Bağlantı Hatası |
| :---: | :---: |
| ![Başarılı Çeviri Ekranı](Screenshots/1.PNG) | ![Bağlantı Hatası](Screenshots/2.PNG) |

## Bilinen Sınırlamalar
1. İnternet bağlantısı gerektiriyor.
2. Çeviriyi yapması yaklaşık 1-2 saniye zaman alıyor.

## Geliştirici Bilgileri
- **Adı Soyadı:** Gürkan Buğdaycıoğlu
- **Öğrenci Numarası:** 200541048