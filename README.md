# YMH219 - Speech-to-Text ve Text-to-Speech Uygulaması

Bu proje, **YMH 219 Nesne Tabanlı Programlama** dersi kapsamında geliştirilmiş, ses sentezleme (Text-to-Speech) ve ses tanıma (Speech-to-Text) teknolojilerini çift yönlü olarak sunan bir Windows Forms masaüstü uygulamasıdır.

---

## 🚀 Proje Amacı ve Açıklaması
Bu uygulamanın amacı; `System.Speech` kütüphanesi (`SpeechSynthesizer` ve `SpeechRecognitionEngine`) kullanılarak metinlerin sese, mikrofondan alınan konuşmaların ise metne dönüştürülmesini sağlamak; ses hızı/düzeyi ayarlarını, asenkron olay yönetimini ve hata kontrollerini nesne tabanlı mimariyle gerçekleştirmektir.

---

## 🛠️ Kullanılan Teknolojiler
- **Programlama Dili:** C# 13 / .NET 10.0
- **Platform:** Windows Forms (WinForms Desktop)
- **Konuşma Kütüphanesi:** `System.Speech` (Microsoft)
- **Ses Sentezi:** `System.Speech.Synthesis.SpeechSynthesizer`
- **Konuşma Tanıma:** `System.Speech.Recognition.SpeechRecognitionEngine`
- **Dosya İşlemleri:** `System.IO` (`StreamWriter`, `SaveFileDialog`)
- **IDE:** Visual Studio 2022 / 2026
- **Versiyon Kontrol:** Git & GitHub

---

## 📦 Kurulum ve Çalıştırma Adımları
1. Bu repository'yi bilgisayarınıza indirin veya klonlayın:
   ```bash
   git clone https://github.com/EcenurUner/YMH219-SpeechApp.git
   ```
2. Visual Studio ile `YMH219-SpeechApp.sln` çözüm dosyasını açın.
3. Projede eksik paket varsa geri yükleyin (`System.Speech`).
4. Çözümü derleyin (**Build > Build Solution** veya `Ctrl+Shift+B`).
5. **F5** tuşuna basarak uygulamayı başlatın.

---

## 🎮 Uygulamanın Temel Özellikleri
- **Metinden Sese (Text-to-Speech - TTS):**
  - Yazılan metni doğal sistem sesiyle okuma.
  - **Oynatma Kontrolleri:** Seslendir (▶), Duraklat (⏸), Devam Et (▶), Durdur (⏹) ve Temizle (🗑).
  - **Sistem Sesi Seçimi:** Bilgisayarda yüklü olan tüm sesleri (örn: Microsoft Zira, David) dinamik algılama ve seçme.
  - **Ses & Hız Ayarı:** Konuşma hızını (-10 ile +10 arası) ve ses düzeyini (%0 - %100) anlık ayarlayabilme.
  - **İşlem Durum Rozeti:** "Beklemede", "Seslendiriliyor...", "Duraklatıldı" durumlarının renkli görsel gösterimi.
- **Sesten Metne (Speech-to-Text - STT):**
  - Mikrofondan gelen ses dalgalarını gerçek zamanlı metne dönüştürme.
  - **Hata ve Donanım Yönetimi:** Mikrofon erişimi veya Windows tanıma motoru eksikliğinde anlaşılır hata mesajı gösterimi.
  - **Zaman Damgalı Log Listesi:** Algılanan her bir cümlenin saat/dakika/saniye ve % güven skoruyla listelenmesi.
  - **Rapor Kaydetme:** Algılanan metnin ve logların tek tıkla `.txt` formatında bilgisayara kaydedilmesi.

---

## 🏗️ Nesne Tabanlı Tasarım (OOP) Mimarisi
- **`SpeechLogEntry.cs`**: Ses tanıma ve sentezleme olaylarını modelleyen veri sınıfıdır; zaman damgası, güven skoru ve formatlama metotlarını içerir.
- **`TtsManager.cs`**: `SpeechSynthesizer` motorunu sarmalayan (encapsulation), ses seçimi, hız/ses seviyesi ve asenkron okuma süreçlerini yöneten servis sınıfıdır.
- **`SttManager.cs`**: `SpeechRecognitionEngine` nesnesini, mikrofon dinleme akışını, dikte gramerini ve donanım hata yakalama mekanizmasını yöneten sınıftır.
- **`Form1.cs`**: Sekmeli (`TabControl`) modern kullanıcı arayüzü ve olay dinleyicileridir.

---

## 📸 Ekran Görüntüleri

### 1. Metinden Sese (Text-to-Speech Ekranı)
![Metinden Sese](screenshot1.png)

### 2. Sesten Metne (Speech-to-Text Ekranı)
![Sesten Metne](screenshot2.png)

---

## ⚠️ Bilinen Sınırlamalar / Geliştirme Notları
- Konuşma tanıma başarısı ortam gürültüsüne ve Windows'ta yüklü konuşma tanıma dil paketine bağlıdır.
- Gelecek versiyonlarda ses kaydını `.wav` dosyası olarak dışa aktarma özelliği eklenebilir.

---

## 👤 Öğrenci Bilgileri
- **Ad Soyad:** Ecenur Üner
- **Öğrenci No:** [250541078]
- **Ders:** Nesne Tabanlı Programlama (YMH 219)