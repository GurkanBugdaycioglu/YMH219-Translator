using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using Translator.Core.Exceptions;
using Translator.Core.Models;

namespace Translator.Core.Services;

public sealed class MyMemoryTranslationService : ITranslationService
{
    private const string BaseUrl = "https://api.mymemory.translated.net/get";
    private readonly HttpClient _httpClient;

    public MyMemoryTranslationService() : this(CreateDefaultHttpClient())
    {
    }

    public MyMemoryTranslationService(HttpClient httpClient)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
    }

    private static HttpClient CreateDefaultHttpClient()
    {
        var client = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(15)
        };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("YMH219-Translator/1.0");
        return client;
    }

    public async Task<TranslationResult> TranslateAsync(
        string text,
        string sourceLanguageCode,
        string targetLanguageCode,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new TranslationException("Lütfen çevrilecek bir metin girin.");

        if (string.IsNullOrWhiteSpace(sourceLanguageCode) || string.IsNullOrWhiteSpace(targetLanguageCode))
            throw new TranslationException("Kaynak ve hedef diller seçilmelidir.");

        if (string.Equals(sourceLanguageCode, targetLanguageCode, StringComparison.OrdinalIgnoreCase))
            return new TranslationResult(text.Trim(), text.Trim(), sourceLanguageCode, targetLanguageCode);

        string encodedText = Uri.EscapeDataString(text.Trim());
        string langPair = $"{Uri.EscapeDataString(sourceLanguageCode)}|{Uri.EscapeDataString(targetLanguageCode)}";
        string requestUrl = $"{BaseUrl}?q={encodedText}&langpair={langPair}";

        try
        {
            using HttpResponseMessage response = await _httpClient.GetAsync(requestUrl, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                throw new TranslationException(
                    $"Çeviri servisi HTTP {(int)response.StatusCode} ({response.ReasonPhrase}) hatası döndürdü.");
            }

            await using Stream responseStream = await response.Content.ReadAsStreamAsync(cancellationToken);
            MyMemoryApiResponse? apiResponse = await JsonSerializer.DeserializeAsync<MyMemoryApiResponse>(
                responseStream,
                cancellationToken: cancellationToken);

            if (apiResponse?.ResponseData is null)
                throw new TranslationException("Çeviri servisinden geçersiz bir yanıt alındı.");

            int statusCode = ParseResponseStatus(apiResponse.ResponseStatus);
            if (statusCode != 200)
            {
                string detail = string.IsNullOrWhiteSpace(apiResponse.ResponseDetails)
                    ? "Bilinmeyen servis hatası."
                    : apiResponse.ResponseDetails;
                throw new TranslationException($"Çeviri API hatası ({statusCode}): {detail}");
            }

            string rawTranslation = SelectBestTranslation(apiResponse);
            string translated = WebUtility.HtmlDecode(rawTranslation).Trim();

            if (string.IsNullOrWhiteSpace(translated))
                throw new TranslationException("Servis boş çeviri sonucu döndürdü.");

            return new TranslationResult(
                text.Trim(),
                translated,
                sourceLanguageCode,
                targetLanguageCode);
        }
        catch (TranslationException)
        {
            throw;
        }
        catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            throw new TranslationException("İstek zaman aşımına uğradı. İnternet bağlantınızı kontrol edin.", ex);
        }
        catch (HttpRequestException ex)
        {
            throw new TranslationException("Çeviri sunucusuna ulaşılamadı. İnternet bağlantınızı kontrol edin.", ex);
        }
        catch (JsonException ex)
        {
            throw new TranslationException("Sunucudan gelen JSON verisi çözümlenemedi.", ex);
        }
    }

    private static string SelectBestTranslation(MyMemoryApiResponse apiResponse)
    {
        MyMemoryMatch? machineMatch = apiResponse.Matches?.FirstOrDefault(m =>
            string.Equals(m.CreatedBy, "MT!", StringComparison.OrdinalIgnoreCase) &&
            !string.IsNullOrWhiteSpace(m.Translation));

        if (machineMatch?.Translation is not null)
            return machineMatch.Translation;

        return apiResponse.ResponseData?.TranslatedText ?? string.Empty;
    }

    private static int ParseResponseStatus(JsonElement statusElement)
    {
        if (statusElement.ValueKind == JsonValueKind.Number && statusElement.TryGetInt32(out int numericStatus))
            return numericStatus;

        if (statusElement.ValueKind == JsonValueKind.String && int.TryParse(statusElement.GetString(), out int parsedStatus))
            return parsedStatus;

        return 200;
    }

    private sealed class MyMemoryApiResponse
    {
        [JsonPropertyName("responseData")]
        public MyMemoryResponseData? ResponseData { get; set; }

        [JsonPropertyName("responseStatus")]
        public JsonElement ResponseStatus { get; set; }

        [JsonPropertyName("responseDetails")]
        public string? ResponseDetails { get; set; }

        [JsonPropertyName("matches")]
        public List<MyMemoryMatch>? Matches { get; set; }
    }

    private sealed class MyMemoryResponseData
    {
        [JsonPropertyName("translatedText")]
        public string? TranslatedText { get; set; }
    }

    private sealed class MyMemoryMatch
    {
        [JsonPropertyName("translation")]
        public string? Translation { get; set; }

        [JsonPropertyName("created-by")]
        public string? CreatedBy { get; set; }
    }
}