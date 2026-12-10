using Translator.Core.Services;

namespace Translator.WinForms;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        // To customize application configuration such as set high DPI settings or default font,
        // see https://aka.ms/applicationconfiguration.
        ApplicationConfiguration.Initialize();
        ITranslationService translationService = new MyMemoryTranslationService();
        Application.Run(new MainForm(translationService));
    }    
}