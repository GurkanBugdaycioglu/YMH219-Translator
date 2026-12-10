namespace Translator.Core.Models;

public sealed class TranslationResult
{
    public string SourceText { get; }
    public string TranslatedText { get; }
    public string SourceLanguageCode { get; }
    public string TargetLanguageCode { get; }
    public DateTime Timestamp { get; }

    public TranslationResult(
        string sourceText,
        string translatedText,
        string sourceLanguageCode,
        string targetLanguageCode,
        DateTime? timestamp = null)
    {
        SourceText = sourceText;
        TranslatedText = translatedText;
        SourceLanguageCode = sourceLanguageCode;
        TargetLanguageCode = targetLanguageCode;
        Timestamp = timestamp ?? DateTime.Now;
    }
}