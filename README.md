# 🐾 TheraVet — Veteriner & Evcil Hayvan Sağlık / Aşı Takip Sistemi

![C#](https://img.shields.io/badge/Dil-C%23%20%7C%20.NET%208-239120?logo=csharp)
![UI](https://img.shields.io/badge/Aray%C3%BCz-DevExpress%2026.1%20WinForms%20(WXI)-0D9488)
![Database](https://img.shields.io/badge/Veritaban%C4%B1-SQLite%20%2B%20EF%20Core%208-003B57?logo=sqlite)
![AI](https://img.shields.io/badge/Yapay%20Zeka-Google%20Gemini%20API-7C3AED?logo=google)
![Architecture](https://img.shields.io/badge/Mimari-4%20Katmanl%C4%B1%20OOP-2563EB)

> **Ders:** Nesne Tabanlı Programlama (2. Sınıf Dönem Projesi)  
> **Geliştirme Ortamı:** Visual Studio 2026 & C# Windows Forms  
> **Arayüz Bileşenleri:** DevExpress WinForms v26.1 (`RibbonForm`, `XtraTabbedMdiManager`, `GridControl`, `ChartControl`, `XtraTabControl`, `LookUpEdit`, WXI Modern Tema)  
> **Veritabanı:** SQLite & Entity Framework Core 8  
> **Proje Dokümantasyonu (PDF):** [TheraVet_Proje_Raporu.pdf](./TheraVet_Proje_Raporu.pdf)  

---

## 1. Projenin Amacı

**TheraVet**, veteriner kliniklerinde hasta (evcil hayvan) kabulü, hasta sahibi yönetimi, aşı kataloğu ve aşılama takvimi izleme (geciken/yaklaşan doz uyarıları), randevu-muayene takibi ile yapay zeka destekli klinik ön değerlendirme süreçlerini tek bir modern masaüstü arayüzünde birleştiren **4 katmanlı nesne tabanlı** bir otomasyon sistemidir.

---

## 2. Öne Çıkan Modüller

1. **Genel Bakış (Dashboard):** Canlı KPI özet kartları, DevExpress `ChartControl` ile *Türlere Göre Hasta Dağılımı (Doughnut)* ve *İşlem Türlerine Göre Klinik Gelir Analizi (Bar)* grafikleri, geciken/yaklaşan aşı uyarı tablosu.
2. **Hastalar (Evcil Hayvan Yönetimi):** `Dog`, `Cat`, `Bird` ve `ExoticPet` kalıtım hiyerarşisiyle tam CRUD işlemleri, türe özgü polimorfik günlük kalori (`MER`) ve bakım rehberi analizi.
3. **Hasta Sahipleri (Müşteri Yönetimi):** İlişkisel veri bütünlüğü korumalı müşteri ekleme, güncelleme, silme ve listeleme.
4. **Aşı Takip & Katalog Yönetimi:**
   - *Aşı Takvimi:* Aşı seçildiğinde periyot gününe göre otomatik **Sonraki Tekrar Tarihi** hesaplama; `Gecikti`, `Yaklaşıyor` ve `Güncel` durumlarına göre renk kodlu takip.
   - *Aşı Kataloğu:* Klinikte uygulanan aşıların periyot, hedef tür ve birim fiyat tanımları.
5. **Randevu & Muayene Yönetimi:** Tarih/saat bazlı randevu planlama, şikayet-teşhis-tedavi kaydı ve tek tıkla muayene sonuçlandırma.
6. **TheraVet AI Klinik Danışman:** Veritabanındaki gerçek hasta ve aşı geçmişini otomatik çekerek **Google Gemini REST API** (`HttpClient`) üzerinden klinik ön değerlendirme, beslenme planı ve kişiselleştirilmiş aşı takvimi üreten yapay zeka modülü *(çevrimdışı ortamlar için yerleşik fail-safe klinik kural motoru içerir)*.
7. **Tek Tıkla Raporlama:** `IExportableView` arayüzü sayesinde aktif sekmedeki tüm DevExpress tablolarını tek tıkla **PDF** ve **Excel (`.xlsx`)** formatında dışa aktarma.

---

## 3. Mimari Yapı (4 Katmanlı Mimari)

```mermaid
flowchart TD
    UI["TheraVet.UI (DevExpress 26.1 WXI WinForms Arayüzü)"]
    BLL["TheraVet.Business (İş Kuralları, ClinicWorkspace, Doğrulama & Gemini AI)"]
    DAL["TheraVet.DataAccess (EF Core 8, SQLite DbContext, Generic Repository & Seed)"]
    CORE["TheraVet.Core (Varlıklar, Kalıtım Hiyerarşisi, Arayüzler, Enum & İstisnalar)"]

    UI --> BLL
    UI --> CORE
    BLL --> DAL
    BLL --> CORE
    DAL --> CORE
```

---

## 4. Nesne Tabanlı Programlama (OOP) Kavramları Eşlemesi

| OOP Kavramı | Projedeki Karşılığı |
| :--- | :--- |
| **Soyut Sınıf (Abstract Class)** | `BaseEntity` (`Id`, `CreatedAt`, `UpdatedAt`, `IsDeleted`, soyut `EntityTitle` özelliği ve sanal `GetSummary()` metodu). |
| **Kalıtım (Inheritance)** | • `BaseEntity` → `Owner`, `Pet`, `Vaccine`, `VaccinationRecord`, `Appointment`<br>• `Pet` → `Dog`, `Cat`, `Bird`, `ExoticPet` (EF Core TPH Discriminator ile). |
| **Çok Biçimlilik (Polymorphism)** | `Pet.CalculateDailyCalorieNeed()` ve `Pet.GetCareProfile()` sanal metotları `Dog`, `Cat`, `Bird` ve `ExoticPet` alt sınıflarında türe özgü metabolik katsayılarla `override` edilmiştir. |
| **Kapsülleme (Encapsulation)** | `Owner` (boş ad/soyad ve `@` e-posta kontrolü), `Pet` (negatif ağırlık ve ileri doğum tarihi engeli), `Vaccine` ve `Appointment` (negatif fiyat ve sıfır periyot engeli) property `set` bloklarında doğrulanır. |
| **Arayüzler & Generic Yapılar** | • `IRepository<T> where T : BaseEntity` ve `Repository<T>`<br>• `IAiService` (`GeminiAiService`)<br>• `IExportableView` (tüm UI formlarında ortak PDF/Excel dışa aktarma sözleşmesi) |
| **Özel İstisna Yönetimi** | `TheraVetException`, `ValidationException`, `EntityNotFoundException` ve katmanlar arası güvenli `try/catch` blokları. |

---

## 5. Veritabanı ER Şeması (SQLite + EF Core)

```mermaid
erDiagram
    OWNER ||--o{ PET : "1:N sahiptir"
    PET ||--o{ APPOINTMENT : "1:N randevu alir"
    PET ||--o{ VACCINATION_RECORD : "1:N asi uygulanir"
    VACCINE ||--o{ VACCINATION_RECORD : "1:N katalog referansi"
```

---

## 6. Kurulum ve Çalıştırma

1. Depoyu klonlayın:
   ```bash
   git clone https://github.com/sefakozan/YMH219-TheraVet.git
   ```
2. **Visual Studio 2022 / 2026** üzerinde `TheraVet.sln` çözüm dosyasını açın (DevExpress WinForms v26.1 bileşen paketi kurulu olmalıdır).
3. NuGet paketlerinin geri yüklenmesini bekleyin (`dotnet restore`) ve `TheraVet.UI` projesini **Başlangıç Projesi (Startup Project)** olarak çalıştırın (`F5`).
4. İlk açılışta `theravet.db` SQLite veritabanı ve örnek klinik verileri `DbInitializer` tarafından **otomatik oluşturulur**; ek veritabanı sunucusu kurulumu gerektirmez.
5. *(İsteğe Bağlı Canlı AI)* Google Gemini API anahtarınızı `GEMINI_API_KEY` ortam değişkenine tanımlayabilir, `.gitignore` ile korunan `appsettings.local.json` içine yazabilir veya doğrudan uygulama içindeki **AI Klinik Danışman** sekmesinden girebilirsiniz. API anahtarı girilmese bile yerleşik klinik karar motoru tam işlevli çalışır.
