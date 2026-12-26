using System;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using TheraVet.Core.Interfaces;

namespace TheraVet.Business.Services
{
    /// <summary>
    /// Föy Madde 2.5: Yapay Zeka Entegrasyonu (Google Gemini REST API + Akıllı Klinik Kural Motoru)
    /// API anahtarı ortam değişkeninden (GEMINI_API_KEY), gitignore'daki appsettings.local.json dosyasından
    /// veya arayüzden güvenli şekilde okunur; bağlantı yoksa fail-safe yerel klinik motoru devreye girer.
    /// </summary>
    public class GeminiAiService : IAiService
    {
        private static readonly HttpClient SharedHttpClient = new()
        {
            Timeout = TimeSpan.FromSeconds(18)
        };

        private readonly string? _apiKey;

        public GeminiAiService(string? apiKey = null)
        {
            _apiKey = ResolveApiKey(apiKey);
        }

        public bool IsLiveApiConfigured => !string.IsNullOrWhiteSpace(_apiKey);

        private static string? ResolveApiKey(string? explicitKey)
        {
            if (!string.IsNullOrWhiteSpace(explicitKey))
                return explicitKey.Trim();

            var envKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
            if (!string.IsNullOrWhiteSpace(envKey))
                return envKey.Trim();

            try
            {
                var localConfigPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.local.json");
                if (File.Exists(localConfigPath))
                {
                    using var doc = JsonDocument.Parse(File.ReadAllText(localConfigPath));
                    if (doc.RootElement.TryGetProperty("GeminiApiKey", out var prop))
                    {
                        var val = prop.GetString();
                        if (!string.IsNullOrWhiteSpace(val))
                            return val.Trim();
                    }
                }
            }
            catch
            {
                // Yerel yapılandırma okunamazsa sessizce çevrimdışı moda geç
            }

            return null;
        }

        public async Task<string> GenerateClinicalAdviceAsync(
            string petName,
            string petSpecies,
            string breed,
            string ageDisplay,
            double weight,
            double dailyCalories,
            string symptomsOrNotes,
            string vaccinationHistorySummary = "")
        {
            if (IsLiveApiConfigured)
            {
                var prompt = $@"Sen deneyimli bir veteriner hekim klinik karar destek asistanısın. Aşağıdaki hasta için Türkçe, yapılandırılmış ve profesyonel bir ön değerlendirme hazırla:
- Hasta Adı: {petName}
- Tür / Irk: {petSpecies} / {breed}
- Yaş / Ağırlık: {ageDisplay} / {weight:N1} kg
- Hesaplanan Günlük Enerji İhtiyacı (MER): {dailyCalories:N1} kcal/gün
- Kayıtlı Aşı Özeti: {(string.IsNullOrWhiteSpace(vaccinationHistorySummary) ? "Belirtilmedi" : vaccinationHistorySummary)}
- Geliş Şikayeti ve Semptomlar: {symptomsOrNotes}

Lütfen yanıtını şu 4 net başlık altında maddeler halinde yaz:
1. Klinik Ön Değerlendirme & Olası Ayırıcı Tanılar
2. Önerilen Laboratuvar ve Görüntüleme Tetkikleri
3. Aşı & Koruyucu Hekimlik Kontrolü
4. Hasta Sahibine Evde Bakım ve Beslenme Planı ({dailyCalories:N1} kcal/gün baz alınarak)";

                var liveResult = await TryCallGeminiAsync(prompt);
                if (!string.IsNullOrWhiteSpace(liveResult))
                    return liveResult;
            }

            await Task.Delay(250);
            return BuildOfflineClinicalAdvice(petName, petSpecies, breed, ageDisplay, weight, dailyCalories, symptomsOrNotes, vaccinationHistorySummary);
        }

        public async Task<string> GenerateVaccineScheduleAdviceAsync(
            string petName,
            string petSpecies,
            string breed,
            int ageMonths,
            string existingVaccinesSummary = "")
        {
            if (IsLiveApiConfigured)
            {
                var prompt = $@"Sen uzman bir veteriner koruyucu hekimlik danışmanısın. Aşağıdaki hasta için kişiselleştirilmiş Türkçe aşı ve parazit takvimi analizi oluştur:
- Hasta Adı: {petName}
- Tür / Irk: {petSpecies} / {breed}
- Yaş: {ageMonths} aylık
- Mevcut Aşı Kayıtları: {(string.IsNullOrWhiteSpace(existingVaccinesSummary) ? "Henüz kayıt girilmemiş" : existingVaccinesSummary)}

Lütfen yanıtını şu 3 başlık altında maddeler halinde oluştur:
1. Mevcut Bağışıklık Durumu & Acil/Geciken Doz Analizi
2. Önümüzdeki 12 Ay İçin Önerilen Aşı ve Parazit Takvimi
3. Aşı Uygulaması Öncesi ve Sonrası Dikkat Edilecek Klinik Kurallar";

                var liveResult = await TryCallGeminiAsync(prompt);
                if (!string.IsNullOrWhiteSpace(liveResult))
                    return liveResult;
            }

            await Task.Delay(200);
            return BuildOfflineVaccineAdvice(petName, petSpecies, breed, ageMonths, existingVaccinesSummary);
        }

        private async Task<string?> TryCallGeminiAsync(string prompt)
        {
            string[] models = { "gemini-2.5-flash", "gemini-2.0-flash" };

            var requestBody = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new[] { new { text = prompt } }
                    }
                }
            };

            var payload = JsonSerializer.Serialize(requestBody);

            foreach (var model in models)
            {
                try
                {
                    using var content = new StringContent(payload, Encoding.UTF8, "application/json");
                    var url = $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent?key={_apiKey}";
                    using var response = await SharedHttpClient.PostAsync(url, content);
                    if (!response.IsSuccessStatusCode)
                        continue;

                    var json = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(json);
                    var text = doc.RootElement
                        .GetProperty("candidates")[0]
                        .GetProperty("content")
                        .GetProperty("parts")[0]
                        .GetProperty("text")
                        .GetString();

                    if (!string.IsNullOrWhiteSpace(text))
                        return $"[Google Gemini AI ({model}) Canlı Klinik Raporu]\r\n\r\n{text.Trim()}";
                }
                catch
                {
                    // Sonraki modele veya çevrimdışı kural motoruna geç
                }
            }

            return null;
        }

        private static string BuildOfflineClinicalAdvice(
            string petName,
            string petSpecies,
            string breed,
            string ageDisplay,
            double weight,
            double dailyCalories,
            string symptoms,
            string vaccinationHistory)
        {
            var lower = (symptoms ?? string.Empty).ToLowerInvariant();
            string differential;
            string diagnostics;

            if (lower.Contains("öksürük") || lower.Contains("hapşır") || lower.Contains("nefes") || lower.Contains("burun"))
            {
                differential = "• Üst solunum yolu enfeksiyonu (Trakeobronşit / Feline Herpes-Calicivirus) veya mevsimsel alerjik rinit olasılığı ön plandadır.\r\n" +
                               "• Egzersiz intoleransı eşlik ediyorsa kardiyopulmoner oskültasyon dikkatle değerlendirilmelidir.";
                diagnostics = "• Toraks oskültasyonu, rektal vücut ısısı ölçümü ve gerekirse toraks radyografisi.\r\n" +
                              "• Tam kan sayımı (Hemogram - lökosit/lenfosit profili) ve CRP/SAA inflamasyon kontrolü.";
            }
            else if (lower.Contains("kusma") || lower.Contains("ishal") || lower.Contains("iştah") || lower.Contains("mide"))
            {
                differential = "• Akut gastroenterit, ani mama değişimi / gıda intoleransı, yabancı cisim veya iç parazit yükü değerlendirilmelidir.\r\n" +
                               "• Dehidrasyon riski açısından mukoz membran nemliliği ve deri turgor testi kontrol edilmelidir.";
                diagnostics = "• Batın palpasyonu, dışkı mikroskobisi/antijen testi ve abdominal ultrasonografi.\r\n" +
                              "• Hemogram + Biyokimya paneli (ALT, ALP, BUN, Kreatinin ve elektrolit dengesi).";
            }
            else if (lower.Contains("kaşıntı") || lower.Contains("tüy") || lower.Contains("deri") || lower.Contains("kulak"))
            {
                differential = "• Ektoparaziter dermatit, atopik/gıda kaynaklı alerjik reaksiyon veya yüzeyel fungal/bakteriyel otit-dermatit düşünülmelidir.";
                diagnostics = "• Wood lambası muayenesi, deri kazıntısı sitolojisi ve otoskopik kanal kontrolü.\r\n" +
                              "• Hipolalerjenik eliminasyon diyeti ve dış parazit koruma geçmişinin doğrulanması.";
            }
            else
            {
                differential = "• Bildirilen klinik tablo metabolik stres, erken evre enfeksiyöz süreç veya beslenme dengesizliği açısından izlenmelidir.\r\n" +
                               "• Vital bulgular (ateş, nabız, solunum sayısı, lenf yumruları) fiziksel muayenede kayıt altına alınmalıdır.";
                diagnostics = "• Genel fiziksel muayene, Tam Kan Sayımı (Hemogram) ve temel serum biyokimya profili.\r\n" +
                              "• İdrar/dışkı rutin taraması ve ağırlık eğrisi takibi.";
            }

            string vaccineNote = string.IsNullOrWhiteSpace(vaccinationHistory)
                ? "• Hastanın aşı kartı kontrol edilerek Kuduz, Karma ve Parazit uygulamalarının güncelliği teyit edilmelidir."
                : $"• Sistemdeki Mevcut Aşı Kayıtları: {vaccinationHistory}";

            return $"══════════════════════════════════════════════════════════════\r\n" +
                   $"  THERAVET AI AKILLI KLİNİK KARAR DESTEK RAPORU\r\n" +
                   $"══════════════════════════════════════════════════════════════\r\n" +
                   $"Hasta        : {petName} ({petSpecies} • {breed})\r\n" +
                   $"Yaş / Kilo   : {ageDisplay} • {weight:N2} kg\r\n" +
                   $"Günlük Enerji: {dailyCalories:N1} kcal/gün (OOP Polimorfik MER Hesabı)\r\n" +
                   $"Şikayet      : {(string.IsNullOrWhiteSpace(symptoms) ? "Genel kontrol talebi" : symptoms)}\r\n" +
                   $"──────────────────────────────────────────────────────────────\r\n\r\n" +
                   $"1) KLİNİK ÖN DEĞERLENDİRME & AYIRICI TANILAR\r\n{differential}\r\n\r\n" +
                   $"2) ÖNERİLEN LABORATUVAR & KLİNİK TETKİKLER\r\n{diagnostics}\r\n\r\n" +
                   $"3) BAĞIŞIKLIK & AŞI GEÇMİŞİ KONTROLÜ\r\n{vaccineNote}\r\n\r\n" +
                   $"4) EVDE BAKIM & BESLENME PLANI\r\n" +
                   $"• Hastanın polimorfik metabolizma hesabına göre günlük enerji hedefi {dailyCalories:N1} kcal/gün olarak 2-3 öğüne bölünmelidir.\r\n" +
                   $"• Taze ve temiz içme suyuna kesintisiz erişim sağlanmalı; stres faktörleri azaltılmalıdır.\r\n" +
                   $"• Semptomlarda artış, yüksek ateş veya letarji gözlenirse 24 saat beklenmeden kliniğe başvurulmalıdır.";
        }

        private static string BuildOfflineVaccineAdvice(
            string petName,
            string petSpecies,
            string breed,
            int ageMonths,
            string existingVaccines)
        {
            string protocol;
            if (petSpecies.Contains("Köpek", StringComparison.OrdinalIgnoreCase) || petSpecies.Contains("Dog", StringComparison.OrdinalIgnoreCase))
            {
                protocol = ageMonths < 12
                    ? "• Yavru Köpek Protokolü: 6-8. haftadan itibaren 21 gün arayla 2-3 doz DHPPi-L4 Karma, 12. haftada Kuduz (Rabisin) ve Bronşin/Corona serisi tamamlanmalıdır."
                    : "• Yetişkin Köpek Protokolü: Yılda 1 kez DHPPi-L4 Karma rapeli, yılda 1 kez yasal zorunlu Kuduz rapeli, yılda 1 kez Bronşin ve her 2-3 ayda bir İç/Dış Parazit koruması uygulanmalıdır.";
            }
            else if (petSpecies.Contains("Kedi", StringComparison.OrdinalIgnoreCase) || petSpecies.Contains("Cat", StringComparison.OrdinalIgnoreCase))
            {
                protocol = ageMonths < 12
                    ? "• Yavru Kedi Protokolü: 8. haftadan itibaren 21 gün arayla 2 doz RCP Karma, FeLV testi negatifliği sonrası 2 doz Kedi Lösemi ve 12. haftada Kuduz aşısı planlanmalıdır."
                    : "• Yetişkin Kedi Protokolü: Yılda 1 kez Purevax RCP Karma, risk grubuna göre yıllık FeLV Lösemi + Kuduz rapeli ve her 2-3 ayda bir İç/Dış Parazit uygulaması önerilir.";
            }
            else
            {
                protocol = "• Özel Tür Koruyucu Hekimlik Protokolü: 6 ayda bir paraziter dışkı/tüy taraması, vitamin-mineral destek takvimi ve kafes/teraryum biyogüvenlik kontrolü önerilir.";
            }

            return $"══════════════════════════════════════════════════════════════\r\n" +
                   $"  THERAVET AI KORUYUCU HEKİMLİK & AŞI TAKVİM ANALİZİ\r\n" +
                   $"══════════════════════════════════════════════════════════════\r\n" +
                   $"Hasta      : {petName} ({petSpecies} • {breed} • {ageMonths} Aylık)\r\n" +
                   $"Kayıt Özeti: {(string.IsNullOrWhiteSpace(existingVaccines) ? "Kayıtlı geçmiş aşı bulunamadı" : existingVaccines)}\r\n" +
                   $"──────────────────────────────────────────────────────────────\r\n\r\n" +
                   $"1) TÜR VE YAŞA ÖZEL ÖNERİLEN TAKVİM\r\n{protocol}\r\n\r\n" +
                   $"2) UYGULAMA ÖNCESİ KLİNİK KONTROL LİSTESİ\r\n" +
                   $"• Aşılamadan 5-7 gün önce paraziter mücadelenin tamamlanmış olması bağışıklık yanıtını güçlendirir.\r\n" +
                   $"• Uygulama günü beden ısısı, lenf yumruları ve hidrasyon durumu normal sınırda olmalıdır.\r\n\r\n" +
                   $"3) AŞI SONRASI TAKİP UYARILARI\r\n" +
                   $"• İlk 24 saat hafif halsizlik veya uygulama bölgesinde hassasiyet normaldir.\r\n" +
                   $"• Yüzde şişlik, ürtiker veya kusma gibi erken anaflaktik belirtilerde derhal kliniğe başvurulmalıdır.";
        }
    }
}
