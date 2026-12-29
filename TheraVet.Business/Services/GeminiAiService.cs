using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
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
            Timeout = TimeSpan.FromSeconds(60)
        };

        private readonly string? _apiKey;

        private readonly HttpClient _httpClient;

        public GeminiAiService(string? apiKey = null) : this(apiKey, SharedHttpClient) { }

        internal GeminiAiService(string? apiKey, HttpClient httpClient)
        {
            _apiKey = ResolveApiKey(apiKey);
            _httpClient = httpClient;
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

        public async Task<AiAdviceResult> GenerateClinicalAdviceAsync(
            string petName,
            string petSpecies,
            string breed,
            string ageDisplay,
            double weight,
            double dailyCalories,
            string symptomsOrNotes,
            string vaccinationHistorySummary = "")
        {
            var reason = "API anahtarı girilmediği için Gemini çağrılmadı.";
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

                var (liveResult, failure) = await TryCallGeminiAsync(prompt);
                if (liveResult != null)
                    return liveResult;
                reason = failure;
            }

            await Task.Delay(250);
            return new AiAdviceResult(BuildOfflineClinicalAdvice(petName, petSpecies, breed, ageDisplay, weight, dailyCalories, symptomsOrNotes, vaccinationHistorySummary), null, reason);
        }

        public async Task<AiAdviceResult> GenerateVaccineScheduleAdviceAsync(
            string petName,
            string petSpecies,
            string breed,
            int ageMonths,
            string existingVaccinesSummary = "")
        {
            var reason = "API anahtarı girilmediği için Gemini çağrılmadı.";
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

                var (liveResult, failure) = await TryCallGeminiAsync(prompt);
                if (liveResult != null)
                    return liveResult;
                reason = failure;
            }

            await Task.Delay(200);
            return new AiAdviceResult(BuildOfflineVaccineAdvice(petName, petSpecies, breed, ageMonths, existingVaccinesSummary), null, reason);
        }

        private const string ApiBase = "https://generativelanguage.googleapis.com/v1beta/";

        private static string DescribeApiError(int status, string json)
        {
            var detail = status switch
            {
                400 when json.Contains("\"API_KEY_INVALID\"", StringComparison.Ordinal) => "API anahtarı geçersiz.",
                400 => "İstek geçersiz bulundu.",
                401 => "Kimlik doğrulama başarısız.",
                403 => "Projenin veya anahtarın erişim izni yok.",
                404 => "Model veya API uç noktası bulunamadı.",
                429 => "Kota veya istek sınırı aşıldı.",
                >= 500 => "Gemini hizmetinde sunucu hatası.",
                _ => "Gemini isteği reddetti."
            };
            return $"HTTP {status} — {detail}";
        }

        private async Task<(List<string> Models, string Error)> ListTextModelsAsync()
        {
            var names = new HashSet<string>(StringComparer.Ordinal);
            var tokens = new HashSet<string>(StringComparer.Ordinal);
            string? token = null;
            do
            {
                var url = ApiBase + "models?pageSize=100";
                if (!string.IsNullOrEmpty(token))
                    url += "&pageToken=" + Uri.EscapeDataString(token);
                using var request = new HttpRequestMessage(HttpMethod.Get, url);
                request.Headers.Add("x-goog-api-key", _apiKey);
                using var response = await _httpClient.SendAsync(request);
                var json = await response.Content.ReadAsStringAsync();
                if (!response.IsSuccessStatusCode)
                    return (new(), DescribeApiError((int)response.StatusCode, json));

                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;
                if (root.TryGetProperty("models", out var models))
                {
                    foreach (var entry in models.EnumerateArray())
                    {
                        if (!entry.TryGetProperty("supportedGenerationMethods", out var methods) ||
                            !methods.EnumerateArray().Any(m => m.GetString() == "generateContent"))
                            continue;
                        var name = entry.GetProperty("name").GetString();
                        if (name == null || !name.StartsWith("models/gemini-", StringComparison.Ordinal))
                            continue;
                        var id = name.Substring("models/".Length);
                        if (IsReportModel(id))
                            names.Add(id);
                    }
                }

                token = root.TryGetProperty("nextPageToken", out var next) ? next.GetString() : null;
                if (!string.IsNullOrEmpty(token) && !tokens.Add(token))
                    return (new(), "Model listesi yinelenen sayfa belirteci döndürdü.");
            } while (!string.IsNullOrEmpty(token));

            // Prefer stable Flash models for text reports; preserve Google's order within each tier.
            var ordered = names.OrderBy(n => n.Contains("preview") || n.Contains("-exp"))
                .ThenByDescending(n => n.Contains("flash"))
                .ThenByDescending(n => n.Contains("lite")).ToList();
            return (ordered, ordered.Count == 0 ? "generateContent destekleyen bir Gemini metin modeli listelenmedi." : "");
        }

        private static bool IsReportModel(string id)
        {
            string[] specializations = { "image", "audio", "tts", "robotics", "computer-use", "embedding", "deep-research", "live", "video" };
            return !specializations.Any(id.Contains);
        }

        private async Task<(AiAdviceResult? Result, string Failure)> TryCallGeminiAsync(string prompt)
        {
            List<string> models;
            try
            {
                var discovery = await ListTextModelsAsync();
                if (discovery.Error.Length != 0)
                    return (null, "Model listesi: " + discovery.Error);
                models = discovery.Models;
            }
            catch (OperationCanceledException) { return (null, "Model listesi isteği zaman aşımına uğradı."); }
            catch (HttpRequestException) { return (null, "Gemini model listesine ağ üzerinden ulaşılamadı."); }
            catch (Exception ex) when (ex is JsonException or InvalidOperationException or FormatException or KeyNotFoundException)
            {
                return (null, "Model listesi yanıtı veya istek başlığı geçersiz.");
            }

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

            var failures = new List<string>();
            foreach (var model in models.Take(3))
            {
                string reason;
                try
                {
                    var url = ApiBase + $"models/{Uri.EscapeDataString(model)}:generateContent";
                    using var request = new HttpRequestMessage(HttpMethod.Post, url);
                    request.Headers.Add("x-goog-api-key", _apiKey);
                    request.Content = new StringContent(payload, Encoding.UTF8, "application/json");
                    using var response = await _httpClient.SendAsync(request);
                    var json = await response.Content.ReadAsStringAsync();
                    if (response.IsSuccessStatusCode)
                    {
                        using var doc = JsonDocument.Parse(json);
                        var root = doc.RootElement;
                        if (root.TryGetProperty("candidates", out var candidates) &&
                            candidates.ValueKind == JsonValueKind.Array && candidates.GetArrayLength() > 0 &&
                            candidates[0].TryGetProperty("content", out var content) &&
                            content.TryGetProperty("parts", out var parts) && parts.ValueKind == JsonValueKind.Array)
                        {
                            var text = string.Join("\n", parts.EnumerateArray()
                                .Where(p => !p.TryGetProperty("thought", out var thought) || thought.ValueKind != JsonValueKind.True)
                                .Where(p => p.TryGetProperty("text", out var t) && t.ValueKind == JsonValueKind.String)
                                .Select(p => p.GetProperty("text").GetString())).Trim();
                            if (text.Length > 0)
                                return (new AiAdviceResult(text, model, null), "");
                        }
                        reason = root.TryGetProperty("promptFeedback", out var feedback) &&
                            feedback.TryGetProperty("blockReason", out _)
                            ? "İstek Gemini filtresi tarafından engellendi."
                            : "Gemini kullanılabilir bir yanıt metni döndürmedi.";
                    }
                    else
                    {
                        var status = (int)response.StatusCode;
                        reason = DescribeApiError(status, json);
                        if (status is 400 or 401)
                            return (null, $"{model}: {reason}");
                    }
                }
                catch (OperationCanceledException)
                {
                    reason = "İstek zaman aşımına uğradı.";
                }
                catch (HttpRequestException)
                {
                    reason = "Gemini ile ağ bağlantısı kurulamadı veya bağlantı kesildi.";
                }
                catch (Exception ex) when (ex is JsonException or InvalidOperationException or FormatException)
                {
                    reason = "Gemini yanıt biçimi veya istek başlığı geçersiz.";
                }
                failures.Add($"{model}: {reason}");
            }

            return (null, string.Join(Environment.NewLine, failures));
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
