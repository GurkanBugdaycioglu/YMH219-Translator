using static System.Net.Mime.MediaTypeNames;
using Font = System.Drawing.Font;

namespace Translator.WinForms;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;

    private Label lblSourceLang = null!;
    private Label lblTargetLang = null!;
    private Label lblSourceText = null!;
    private Label lblTranslatedText = null!;
    private Label lblStatus = null!;

    private ComboBox cmbSourceLang = null!;
    private ComboBox cmbTargetLang = null!;
    private Button btnSwapLanguages = null!;
    private Button btnTranslate = null!;
    private Button btnClear = null!;

    private TextBox txtSource = null!;
    private TextBox txtTranslated = null!;
    private ProgressBar prgLoading = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblSourceLang = new Label();
        lblTargetLang = new Label();
        lblSourceText = new Label();
        lblTranslatedText = new Label();
        lblStatus = new Label();

        cmbSourceLang = new ComboBox();
        cmbTargetLang = new ComboBox();
        btnSwapLanguages = new Button();
        btnTranslate = new Button();
        btnClear = new Button();

        txtSource = new TextBox();
        txtTranslated = new TextBox();
        prgLoading = new ProgressBar();

        SuspendLayout();

        Text = "Translator";
        ClientSize = new Size(760, 460);
        MinimumSize = new Size(680, 420);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 10F, FontStyle.Regular);

        lblSourceLang.AutoSize = true;
        lblSourceLang.Location = new Point(24, 20);
        lblSourceLang.Text = "Kaynak Dil:";

        cmbSourceLang.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbSourceLang.Location = new Point(24, 46);
        cmbSourceLang.Size = new Size(280, 28);

        btnSwapLanguages.Location = new Point(324, 45);
        btnSwapLanguages.Size = new Size(92, 30);
        btnSwapLanguages.Text = "Değiştir";
        btnSwapLanguages.UseVisualStyleBackColor = true;
        btnSwapLanguages.Click += BtnSwapLanguages_Click;

        lblTargetLang.AutoSize = true;
        lblTargetLang.Location = new Point(436, 20);
        lblTargetLang.Text = "Hedef Dil:";

        cmbTargetLang.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTargetLang.Location = new Point(436, 46);
        cmbTargetLang.Size = new Size(300, 28);

        lblSourceText.AutoSize = true;
        lblSourceText.Location = new Point(24, 92);
        lblSourceText.Text = "Çevrilecek Metin:";

        txtSource.Location = new Point(24, 118);
        txtSource.Multiline = true;
        txtSource.ScrollBars = ScrollBars.Vertical;
        txtSource.Size = new Size(344, 220);
        txtSource.PlaceholderText = "Çevirmek istediğiniz kelime veya cümleyi buraya yazın...";

        lblTranslatedText.AutoSize = true;
        lblTranslatedText.Location = new Point(392, 92);
        lblTranslatedText.Text = "Çeviri Sonucu:";

        txtTranslated.Location = new Point(392, 118);
        txtTranslated.Multiline = true;
        txtTranslated.ReadOnly = true;
        txtTranslated.BackColor = SystemColors.Window;
        txtTranslated.ScrollBars = ScrollBars.Vertical;
        txtTranslated.Size = new Size(344, 220);

        btnTranslate.Location = new Point(24, 356);
        btnTranslate.Size = new Size(160, 38);
        btnTranslate.Text = "Çevir";
        btnTranslate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnTranslate.UseVisualStyleBackColor = true;
        btnTranslate.Click += BtnTranslate_Click;

        btnClear.Location = new Point(196, 356);
        btnClear.Size = new Size(110, 38);
        btnClear.Text = "Temizle";
        btnClear.UseVisualStyleBackColor = true;
        btnClear.Click += BtnClear_Click;

        prgLoading.Location = new Point(392, 363);
        prgLoading.Size = new Size(344, 22);
        prgLoading.Style = ProgressBarStyle.Marquee;
        prgLoading.Visible = false;

        lblStatus.AutoSize = false;
        lblStatus.Location = new Point(24, 410);
        lblStatus.Size = new Size(712, 32);
        lblStatus.ForeColor = Color.DimGray;
        lblStatus.Text = "Hazır.";

        Controls.Add(lblSourceLang);
        Controls.Add(cmbSourceLang);
        Controls.Add(btnSwapLanguages);
        Controls.Add(lblTargetLang);
        Controls.Add(cmbTargetLang);
        Controls.Add(lblSourceText);
        Controls.Add(txtSource);
        Controls.Add(lblTranslatedText);
        Controls.Add(txtTranslated);
        Controls.Add(btnTranslate);
        Controls.Add(btnClear);
        Controls.Add(prgLoading);
        Controls.Add(lblStatus);

        ResumeLayout(false);
        PerformLayout();
    }
}