namespace Translator.Core.Models;

public sealed class LanguageItem
{
    public string Code { get; }
    public string DisplayName { get; }

    public LanguageItem(string code, string displayName)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("Dil kodu boş olamaz.", nameof(code));

        if (string.IsNullOrWhiteSpace(displayName))
            throw new ArgumentException("Dil adı boş olamaz.", nameof(displayName));

        Code = code.Trim().ToLowerInvariant();
        DisplayName = displayName.Trim();
    }

    public override string ToString() => DisplayName;
}