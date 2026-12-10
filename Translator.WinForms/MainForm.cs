using Translator.Core.Exceptions;
using Translator.Core.Models;
using Translator.Core.Services;

namespace Translator.WinForms;

public partial class MainForm : Form
{
    private readonly ITranslationService _translationService;

    public MainForm(ITranslationService translationService)
    {
        _translationService = translationService ?? throw new ArgumentNullException(nameof(translationService));
        InitializeComponent();
        LoadLanguages();
    }

    private void LoadLanguages()
    {
        var languages = new List<LanguageItem>
        {
            new("tr", "Türkçe (TR)"),
            new("en", "İngilizce (EN)"),
            new("de", "Almanca (DE)"),
            new("fr", "Fransızca (FR)"),
            new("es", "İspanyolca (ES)"),
            new("it", "İtalyanca (IT)"),
            new("ru", "Rusça (RU)"),
            new("ar", "Arapça (AR)"),
            new("ja", "Japonca (JA)")
        };

        cmbSourceLang.DataSource = new List<LanguageItem>(languages);
        cmbTargetLang.DataSource = new List<LanguageItem>(languages);

        cmbSourceLang.SelectedIndex = 0;
        cmbTargetLang.SelectedIndex = 1;
    }

    private async void BtnTranslate_Click(object? sender, EventArgs e)
    {
        if (cmbSourceLang.SelectedItem is not LanguageItem sourceLang ||
            cmbTargetLang.SelectedItem is not LanguageItem targetLang)
        {
            SetStatus("Lütfen kaynak ve hedef dilleri seçin.", isError: true);
            return;
        }

        string inputText = txtSource.Text;
        if (string.IsNullOrWhiteSpace(inputText))
        {
            SetStatus("Lütfen çevrilecek bir metin girin.", isError: true);
            txtSource.Focus();
            return;
        }

        SetBusyState(true, "Çeviri yapılıyor, lütfen bekleyin...");

        try
        {
            TranslationResult result = await _translationService.TranslateAsync(
                inputText,
                sourceLang.Code,
                targetLang.Code);

            txtTranslated.Text = result.TranslatedText;
            SetStatus($"Çeviri tamamlandı ({sourceLang.Code.ToUpperInvariant()} → {targetLang.Code.ToUpperInvariant()}).", isError: false);
        }
        catch (TranslationException ex)
        {
            SetStatus(ex.Message, isError: true);
            MessageBox.Show(ex.Message, "Çeviri Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            string fallbackMessage = $"Beklenmeyen bir hata oluştu: {ex.Message}";
            SetStatus(fallbackMessage, isError: true);
            MessageBox.Show(fallbackMessage, "Sistem Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            SetBusyState(false);
        }
    }

    private void BtnSwapLanguages_Click(object? sender, EventArgs e)
    {
        int sourceIndex = cmbSourceLang.SelectedIndex;
        cmbSourceLang.SelectedIndex = cmbTargetLang.SelectedIndex;
        cmbTargetLang.SelectedIndex = sourceIndex;

        if (!string.IsNullOrWhiteSpace(txtTranslated.Text))
        {
            string previousTranslation = txtTranslated.Text;
            txtTranslated.Text = txtSource.Text;
            txtSource.Text = previousTranslation;
        }

        SetStatus("Kaynak ve hedef diller değiştirildi.", isError: false);
    }

    private void BtnClear_Click(object? sender, EventArgs e)
    {
        txtSource.Clear();
        txtTranslated.Clear();
        SetStatus("Alanlar temizlendi.", isError: false);
        txtSource.Focus();
    }

    private void SetBusyState(bool isBusy, string? statusMessage = null)
    {
        btnTranslate.Enabled = !isBusy;
        btnSwapLanguages.Enabled = !isBusy;
        btnClear.Enabled = !isBusy;
        cmbSourceLang.Enabled = !isBusy;
        cmbTargetLang.Enabled = !isBusy;
        prgLoading.Visible = isBusy;

        if (!string.IsNullOrWhiteSpace(statusMessage))
            SetStatus(statusMessage, isError: false);
    }

    private void SetStatus(string message, bool isError)
    {
        lblStatus.ForeColor = isError ? Color.Firebrick : Color.DarkGreen;
        lblStatus.Text = message;
    }
}