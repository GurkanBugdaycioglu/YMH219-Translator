using System.Text;
using System.Text.Json;
using Translator.Core.Exceptions;
using Translator.Core.Models;

namespace Translator.Core.Services;

public sealed class GoogleTranslationService : ITranslationService
{
    private const string BaseUrl = "https://translate.googleapis.com/translate_a/single";
    private readonly HttpClient _httpClient;

    public GoogleTranslationService() : this(CreateDefaultHttpClient())
    {
    }

    public GoogleTranslationService(HttpClient httpClient)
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
        string requestUrl =
            $"{BaseUrl}?client=gtx&sl={Uri.EscapeDataString(sourceLanguageCode)}&tl={Uri.EscapeDataString(targetLanguageCode)}&dt=t&q={encodedText}";

        try
        {
            using HttpResponseMessage response = await _httpClient.GetAsync(requestUrl, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                throw new TranslationException(
                    $"Çeviri servisi HTTP {(int)response.StatusCode} ({response.ReasonPhrase}) hatası döndürdü.");
            }

            await using Stream responseStream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using JsonDocument document = await JsonDocument.ParseAsync(responseStream, cancellationToken: cancellationToken);

            string translated = ExtractTranslatedText(document.RootElement);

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

    private static string ExtractTranslatedText(JsonElement root)
    {
        if (root.ValueKind != JsonValueKind.Array || root.GetArrayLength() == 0)
            return string.Empty;

        JsonElement sentencesArray = root[0];
        if (sentencesArray.ValueKind != JsonValueKind.Array)
            return string.Empty;

        var builder = new StringBuilder();

        foreach (JsonElement segment in sentencesArray.EnumerateArray())
        {
            if (segment.ValueKind == JsonValueKind.Array &&
                segment.GetArrayLength() > 0 &&
                segment[0].ValueKind == JsonValueKind.String)
            {
                builder.Append(segment[0].GetString());
            }
        }

        return builder.ToString().Trim();
    }
}