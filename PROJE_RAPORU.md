# NESNE TABANLI PROGRAMLAMA DÖNEM PROJESİ YAZILI RAPORU

## 1. Kapak Bilgileri
* **Ders:** Nesne Tabanlı Programlama (2. Sınıf)
* **Öğrenci Adı Soyadı:** Muhammet Sefa Kozan
* **Öğrenci Numarası:** 250541057
* **Proje Adı:** TheraVet — Veteriner & Evcil Hayvan Sağlık / Aşı Takip Sistemi
* **Geliştirme Ortamı:** Visual Studio 2026, C# (.NET 8 Windows Forms), DevExpress v26.1, SQLite & EF Core 8

---

## 2. Özet ve Projenin Amacı
Veteriner kliniklerinde hasta kayıtlarının, aşılama periyotlarının ve muayene geçmişlerinin kağıt üzerinde veya dağınık tablolarla takip edilmesi; rapel (tekrar) aşı dozlarının gecikmesine ve klinik geçmişin kaybolmasına yol açmaktadır. **TheraVet**, hasta sahiplerinin, farklı türlerdeki evcil hayvanların, aşı kataloğu ve aşılama takviminin, klinik muayene randevularının ve yapay zeka destekli klinik ön değerlendirmenin tek bir modern DevExpress masaüstü arayüzünden yönetilmesini sağlamak amacıyla geliştirilmiştir.

---

## 3. Kullanılan Teknolojiler
* **Programlama Dili & Çerçeve:** C# 12 / .NET 8 (`net8.0-windows`)
* **Kullanıcı Arayüzü (Zorunlu):** DevExpress WinForms v26.1 (`RibbonForm`, `RibbonControl`, `XtraTabbedMdiManager`, `GridControl`, `ChartControl`, `XtraTabControl`, `LookUpEdit`, `DateEdit`, `SpinEdit`, **WXI** Modern Skin ve Yüksek DPI Vektörel SVG ikonlar)
* **Veritabanı & ORM:** SQLite İlişkisel Veritabanı & Entity Framework Core 8 (`Microsoft.EntityFrameworkCore.Sqlite` — Code-First yaklaşımı)
* **Yapay Zeka Entegrasyonu (Zorunlu):** `HttpClient` ile Google Gemini REST API (`gemini-2.5-flash`) + çevrimdışı sunum güvenliği için yerleşik Akıllı Klinik Kural Motoru
* **Sürüm Kontrolü:** Git & GitHub (`.gitignore` ile veritabanı dosyaları ve API anahtarları hariç tutulmuştur)

---

## 4. Veritabanı Tasarımı (Tablolar ve İlişkiler)
Veri katmanında kurulum gerektirmeyen, taşınabilir ve tam ilişkisel **SQLite** veritabanı tercih edilmiştir:
1. **`Owners` (Hasta Sahipleri):** `Id (PK)`, `FirstName`, `LastName`, `Phone`, `Email`, `Address`, `Notes` -> `Pets` tablosu ile **1:N** ilişkili.
2. **`Pets` (Evcil Hayvanlar - TPH Kalıtım Tablosu):** `Id (PK)`, `OwnerId (FK)`, `Name`, `Species`, `Breed`, `Gender`, `Weight`, `BirthDate`, `MicrochipNumber`, `Discriminator` (`Dog`, `Cat`, `Bird`, `Exotic`) -> `Appointments` ve `VaccinationRecords` ile **1:N** ilişkili.
3. **`Vaccines` (Aşı Kataloğu):** `Id (PK)`, `Name`, `Manufacturer`, `TargetSpecies`, `PeriodDays`, `BasePrice`, `IsMandatory`, `Description` -> `VaccinationRecords` ile **1:N** ilişkili (`Restrict` silme kuralı ile veri bütünlüğü korunur).
4. **`VaccinationRecords` (Uygulanan Aşılar & Takvim):** `Id (PK)`, `PetId (FK)`, `VaccineId (FK)`, `AdministeredDate`, `NextDueDate`, `BatchNumber`, `VeterinarianName`, `AppliedPrice`, `Notes`.
5. **`Appointments` (Randevu & Muayeneler):** `Id (PK)`, `PetId (FK)`, `AppointmentDate`, `ProcedureType`, `Status`, `VeterinarianName`, `ChiefComplaint`, `Diagnosis`, `PrescribedTreatment`, `TotalCost`.

---

## 5. Sınıf Yapısı, Katmanlı Mimari ve OOP İlkeleri
Proje 4 katmandan oluşur: `TheraVet.Core`, `TheraVet.DataAccess`, `TheraVet.Business` ve `TheraVet.UI`.

* **Soyutlama (Abstraction):** `BaseEntity` soyut sınıfı tüm varlıkların ortak kimlik, zaman damgası ve soft-delete davranışını tanımlar (`abstract string EntityTitle`).
* **Kalıtım (Inheritance):** `Dog`, `Cat`, `Bird` ve `ExoticPet` sınıfları `Pet` sınıfından türetilmiştir.
* **Çok Biçimlilik (Polymorphism):** `Pet` üzerindeki `virtual CalculateDailyCalorieNeed()` ve `virtual GetCareProfile()` metotları alt sınıflarda `override` edilerek köpek, kısırlaştırılmış/normal kedi, kanatlı ve egzotik hayvanlar için farklı metabolik enerji katsayıları (MER) hesaplar.
* **Kapsülleme (Encapsulation):** Negatif kilo, negatif ücret, ileri tarihli doğum tarihi, boş isim veya geçersiz e-posta atamaları doğrudan Entity property `set` bloklarında doğrulanır.
* **Arayüzler ve Generic Yapılar:** Veri erişiminde `IRepository<T> where T : BaseEntity` ve `Repository<T>`, yapay zeka katmanında `IAiService`, arayüz raporlama katmanında `IExportableView` arayüzleri uygulanmıştır.
* **İstisna Yönetimi:** `TheraVetException`, `ValidationException` ve `EntityNotFoundException` özel sınıfları ile kullanıcıya anlamlı `XtraMessageBox` uyarıları gösterilir.

---

## 6. Uygulama Ekranları Özeti
1. **Genel Bakış (Dashboard):** 4 KPI kartı, 2 DevExpress grafik (`Doughnut` ve `Bar`) ve renk kodlu aşı/randevu izleme tabloları.
2. **Hastalar:** Polimorfik hasta kaydı, arama/filtreleme ve tek tıkla OOP Polimorfizm Kalori & Bakım analizi.
3. **Hasta Sahipleri:** Müşteri CRUD işlemleri ve ilişkisel silme koruması.
4. **Aşı Takip & Katalog:** Otomatik tekrar tarihi hesaplayan aşı takvimi (`Gecikti`, `Yaklaşıyor`, `Güncel`) ve aşı tanım kataloğu.
5. **Randevu & Muayene:** Şikayet, teşhis, reçete ve tek tıkla muayene sonuçlandırma.
6. **AI Klinik Danışman:** Kayıtlı hastayı otomatik yükleyerek Google Gemini API veya yerleşik kural motoruyla klinik değerlendirme ve aşı takvimi üretimi.

---

## 7. Karşılaşılan Zorluklar ve Çözümler
* **macOS Üzerinde WinForms & DevExpress Geliştirme:** macOS ortamında Windows Forms ve DevExpress bileşenlerini çalıştırmak için UTM üzerinde ARM64 Windows 11 sanal makinesi ve Visual Studio 2026 + DevExpress v26.1 kurulumu yapılandırılmış, SPICE WebDAV paylaşımlı dizini üzerinden senkronizasyon sağlanmıştır.
* **Yüksek DPI (Retina) Arayüz Ölçekleme:** Sabit piksel koordinatları yerine `PerMonitorV2` DPI desteği, `TableLayoutPanel` tabanlı esnek kart yerleşimi ve gömülü vektörel `SvgImage` ikonlar kullanılarak her ekran çözünürlüğünde net görünüm elde edilmiştir.
* **Canlı Demo Sırasında İnternet/API Kesintisi Riski:** `GeminiAiService` içerisine akıllı fail-safe mekanizması eklenerek API anahtarı bulunmadığında veya bağlantı koptuğunda hastanın gerçek verilerini analiz eden yerleşik klinik karar motorunun kesintisiz yanıt üretmesi sağlanmıştır.

---

## 8. Sonuç ve Kaynaklar
Bu proje ile Nesne Tabanlı Programlama dersinde işlenen kalıtım, çok biçimlilik, kapsülleme, soyutlama, jenerik arayüzler ve katmanlı mimari kavramları gerçek bir veteriner klinik otomasyonunda birleştirilmiştir.
* **Kaynaklar:**
  * Microsoft Entity Framework Core Belgeleri (`learn.microsoft.com/ef/core`)
  * DevExpress WinForms v26.1 Bileşen Belgeleri (`docs.devexpress.com/WindowsForms`)
  * Google Gemini API REST Belgeleri (`ai.google.dev`)
