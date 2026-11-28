#nullable enable
using System.Drawing;
using System.Windows.Forms;
using YMH219_KeyEventLogger.UI;

namespace YMH219_KeyEventLogger;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    // Left Command & Telemetry Rail (Zero horizontal top bar!)
    private Panel pnlRail = null!;
    private Label lblBrand = null!;
    private Label lblSubBrand = null!;
    private Label lblStatusPill = null!;
    private MatrixButton btnBaslat = null!;
    private MatrixButton btnDurdur = null!;
    private MatrixButton btnTxtKaydet = null!;
    private MatrixButton btnTemizle = null!;
    private CheckBox chkKeyPress = null!;
    private CheckBox chkKeyUp = null!;
    private MatrixKpiTile tileToplam = null!;
    private MatrixKpiTile tileKeyDown = null!;
    private MatrixKpiTile tileEnSik = null!;
    private Label lblIstatistikBaslik = null!;
    private ListBox lstEnSikTuslar = null!;

    // Right Dark Matrix Stream Stage
    private Panel pnlRight = null!;
    private Panel pnlSandboxStrip = null!;
    private Label lblTest = null!;
    private MatrixTextInput txtTestAlani = null!;
    private Label lblFiltre = null!;
    private DateTimePicker dtpBaslangic = null!;
    private DateTimePicker dtpBitis = null!;
    private ComboBox cmbOlayTuru = null!;
    private MatrixButton btnFiltrele = null!;
    private MatrixButton btnTumunuGoster = null!;
    private Panel pnlStreamContainer = null!;
    private Label lblStreamHeader = null!;
    private ListBox lstOlaylar = null!;
    private Label lblScopeBanner = null!;

    private void InitializeComponent()
    {
        pnlRail = new Panel();
        lblBrand = new Label();
        lblSubBrand = new Label();
        lblStatusPill = new Label();
        btnBaslat = new MatrixButton();
        btnDurdur = new MatrixButton();
        btnTxtKaydet = new MatrixButton();
        btnTemizle = new MatrixButton();
        chkKeyPress = new CheckBox();
        chkKeyUp = new CheckBox();
        tileToplam = new MatrixKpiTile();
        tileKeyDown = new MatrixKpiTile();
        tileEnSik = new MatrixKpiTile();
        lblIstatistikBaslik = new Label();
        lstEnSikTuslar = new ListBox();

        pnlRight = new Panel();
        pnlSandboxStrip = new Panel();
        lblTest = new Label();
        txtTestAlani = new MatrixTextInput();
        lblFiltre = new Label();
        dtpBaslangic = new DateTimePicker();
        dtpBitis = new DateTimePicker();
        cmbOlayTuru = new ComboBox();
        btnFiltrele = new MatrixButton();
        btnTumunuGoster = new MatrixButton();
        pnlStreamContainer = new Panel();
        lblStreamHeader = new Label();
        lstOlaylar = new ListBox();
        lblScopeBanner = new Label();

        pnlRail.SuspendLayout();
        pnlRight.SuspendLayout();
        pnlSandboxStrip.SuspendLayout();
        pnlStreamContainer.SuspendLayout();
        SuspendLayout();

        // Left Command Rail (310px dark obsidian sidebar)
        pnlRail.Dock = DockStyle.Left;
        pnlRail.Width = 310;
        pnlRail.BackColor = MatrixTheme.RailBg;
        pnlRail.Padding = new Padding(16);
        pnlRail.Controls.AddRange(new Control[]
        {
            lblBrand, lblSubBrand, lblStatusPill,
            btnBaslat, btnDurdur, btnTxtKaydet, btnTemizle,
            chkKeyPress, chkKeyUp,
            tileToplam, tileKeyDown, tileEnSik,
            lblIstatistikBaslik, lstEnSikTuslar
        });
        pnlRail.Resize += (_, _) =>
        {
            lstEnSikTuslar.Height = Math.Max(100, pnlRail.ClientSize.Height - lstEnSikTuslar.Top - 14);
        };

        lblBrand.Location = new Point(16, 14);
        lblBrand.Size = new Size(278, 24);
        lblBrand.Font = new Font("Consolas", 12F, FontStyle.Bold);
        lblBrand.ForeColor = MatrixTheme.CyanBright;
        lblBrand.Text = "KEYMATRIX // TELEMETRY";

        lblSubBrand.Location = new Point(16, 38);
        lblSubBrand.Size = new Size(278, 18);
        lblSubBrand.Font = new Font("Segoe UI", 8.2F);
        lblSubBrand.ForeColor = MatrixTheme.TextMuted;
        lblSubBrand.Text = "Yalnızca Aktif Pencere Odaklı İzleme";

        lblStatusPill.Location = new Point(16, 62);
        lblStatusPill.Size = new Size(278, 28);
        lblStatusPill.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblStatusPill.BackColor = MatrixTheme.RoseSoft;
        lblStatusPill.ForeColor = Color.FromArgb(254, 205, 211);
        lblStatusPill.TextAlign = ContentAlignment.MiddleCenter;
        lblStatusPill.Text = "KAYIT DURDURULDU";

        btnBaslat.Variant = MatrixVariant.Emerald;
        btnBaslat.Glyph = MatrixGlyph.Play;
        btnBaslat.Location = new Point(16, 100);
        btnBaslat.Size = new Size(134, 36);
        btnBaslat.Text = "Başlat";
        btnBaslat.Click += BtnBaslat_Click;

        btnDurdur.Variant = MatrixVariant.Rose;
        btnDurdur.Glyph = MatrixGlyph.Stop;
        btnDurdur.Location = new Point(158, 100);
        btnDurdur.Size = new Size(136, 36);
        btnDurdur.Enabled = false;
        btnDurdur.Text = "Durdur";
        btnDurdur.Click += BtnDurdur_Click;

        btnTxtKaydet.Variant = MatrixVariant.Cyan;
        btnTxtKaydet.Glyph = MatrixGlyph.Export;
        btnTxtKaydet.Location = new Point(16, 144);
        btnTxtKaydet.Size = new Size(156, 34);
        btnTxtKaydet.Text = ".txt Dışa Aktar";
        btnTxtKaydet.Click += BtnTxtKaydet_Click;

        btnTemizle.Variant = MatrixVariant.Ghost;
        btnTemizle.Glyph = MatrixGlyph.Trash;
        btnTemizle.Location = new Point(180, 144);
        btnTemizle.Size = new Size(114, 34);
        btnTemizle.Text = "Temizle";
        btnTemizle.Click += BtnTemizle_Click;

        chkKeyPress.AutoSize = true;
        chkKeyPress.Checked = true;
        chkKeyPress.TabStop = false;
        chkKeyPress.Font = new Font("Segoe UI", 8.5F);
        chkKeyPress.ForeColor = MatrixTheme.TextDim;
        chkKeyPress.Location = new Point(16, 188);
        chkKeyPress.Text = "KeyPress yakala";

        chkKeyUp.AutoSize = true;
        chkKeyUp.Checked = false;
        chkKeyUp.TabStop = false;
        chkKeyUp.Font = new Font("Segoe UI", 8.5F);
        chkKeyUp.ForeColor = MatrixTheme.TextDim;
        chkKeyUp.Location = new Point(158, 188);
        chkKeyUp.Text = "KeyUp yakala";

        tileToplam.Location = new Point(16, 218);
        tileToplam.Size = new Size(278, 54);
        tileToplam.AccentColor = MatrixTheme.Cyan;
        tileToplam.Caption = "Toplam Olay";
        tileToplam.ValueText = "0";

        tileKeyDown.Location = new Point(16, 278);
        tileKeyDown.Size = new Size(278, 54);
        tileKeyDown.AccentColor = MatrixTheme.Emerald;
        tileKeyDown.Caption = "KeyDown Sayısı";
        tileKeyDown.ValueText = "0";

        tileEnSik.Location = new Point(16, 338);
        tileEnSik.Size = new Size(278, 54);
        tileEnSik.AccentColor = MatrixTheme.Violet;
        tileEnSik.Caption = "En Sık Basılan Tuş";
        tileEnSik.ValueText = "-";

        lblIstatistikBaslik.Location = new Point(16, 404);
        lblIstatistikBaslik.Size = new Size(278, 20);
        lblIstatistikBaslik.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblIstatistikBaslik.ForeColor = MatrixTheme.CyanBright;
        lblIstatistikBaslik.Text = "TUŞ FREKANS ANALİZİ";

        lstEnSikTuslar.Location = new Point(16, 428);
        lstEnSikTuslar.Size = new Size(278, 250);
        lstEnSikTuslar.BorderStyle = BorderStyle.None;
        lstEnSikTuslar.BackColor = MatrixTheme.RailBg;
        lstEnSikTuslar.DrawMode = DrawMode.OwnerDrawFixed;
        lstEnSikTuslar.ItemHeight = 36;
        lstEnSikTuslar.IntegralHeight = false;
        lstEnSikTuslar.TabStop = false;
        lstEnSikTuslar.DrawItem += LstEnSikTuslar_DrawItem;

        // Right Matrix Stream Stage
        pnlRight.Dock = DockStyle.Fill;
        pnlRight.BackColor = MatrixTheme.MatrixBg;
        pnlRight.Padding = new Padding(16);
        pnlRight.Controls.Add(pnlStreamContainer);
        pnlRight.Controls.Add(pnlSandboxStrip);
        pnlRight.Controls.Add(lblScopeBanner);

        // Top inline Test + Filter strip inside right pane (no app-wide banner bar)
        pnlSandboxStrip.Dock = DockStyle.Top;
        pnlSandboxStrip.Height = 92;
        pnlSandboxStrip.BackColor = MatrixTheme.RailBg;
        pnlSandboxStrip.Padding = new Padding(14);
        pnlSandboxStrip.Controls.AddRange(new Control[]
        {
            lblTest, txtTestAlani, lblFiltre, dtpBaslangic, dtpBitis, cmbOlayTuru, btnFiltrele, btnTumunuGoster
        });
        pnlSandboxStrip.Resize += (_, _) =>
        {
            int w = pnlSandboxStrip.ClientSize.Width;
            txtTestAlani.Width = Math.Max(180, w - 128);
            btnTumunuGoster.Left = Math.Max(540, w - btnTumunuGoster.Width - 14);
            btnFiltrele.Left = btnTumunuGoster.Left - btnFiltrele.Width - 8;
        };

        lblTest.Location = new Point(14, 15);
        lblTest.Size = new Size(100, 20);
        lblTest.Font = new Font("Segoe UI", 8.8F, FontStyle.Bold);
        lblTest.ForeColor = MatrixTheme.TextDim;
        lblTest.Text = "Test Alanı";

        txtTestAlani.Location = new Point(116, 10);
        txtTestAlani.Size = new Size(580, 32);
        txtTestAlani.PlaceholderText = "Başlat'a bastıktan sonra klavye olaylarını üretmek için buraya yazın...";

        lblFiltre.Location = new Point(14, 55);
        lblFiltre.Size = new Size(100, 20);
        lblFiltre.Font = new Font("Segoe UI", 8.8F, FontStyle.Bold);
        lblFiltre.ForeColor = MatrixTheme.TextDim;
        lblFiltre.Text = "Zaman / Tür";

        dtpBaslangic.Format = DateTimePickerFormat.Custom;
        dtpBaslangic.CustomFormat = "dd.MM HH:mm:ss";
        dtpBaslangic.Font = new Font("Segoe UI", 8.5F);
        dtpBaslangic.TabStop = false;
        dtpBaslangic.Location = new Point(116, 52);
        dtpBaslangic.Size = new Size(124, 24);

        dtpBitis.Format = DateTimePickerFormat.Custom;
        dtpBitis.CustomFormat = "dd.MM HH:mm:ss";
        dtpBitis.Font = new Font("Segoe UI", 8.5F);
        dtpBitis.TabStop = false;
        dtpBitis.Location = new Point(246, 52);
        dtpBitis.Size = new Size(124, 24);

        cmbOlayTuru.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbOlayTuru.BackColor = MatrixTheme.InputBg;
        cmbOlayTuru.ForeColor = MatrixTheme.TextBright;
        cmbOlayTuru.Font = new Font("Segoe UI", 8.8F);
        cmbOlayTuru.TabStop = false;
        cmbOlayTuru.Location = new Point(378, 52);
        cmbOlayTuru.Size = new Size(116, 26);
        cmbOlayTuru.Items.AddRange(new object[] { "Tüm Olaylar", "KeyDown", "KeyPress", "KeyUp" });
        cmbOlayTuru.SelectedIndex = 0;

        btnFiltrele.Variant = MatrixVariant.Secondary;
        btnFiltrele.Glyph = MatrixGlyph.Filter;
        btnFiltrele.Location = new Point(504, 48);
        btnFiltrele.Size = new Size(92, 32);
        btnFiltrele.Text = "Filtrele";
        btnFiltrele.Click += BtnFiltrele_Click;

        btnTumunuGoster.Variant = MatrixVariant.Ghost;
        btnTumunuGoster.Glyph = MatrixGlyph.Refresh;
        btnTumunuGoster.Location = new Point(602, 48);
        btnTumunuGoster.Size = new Size(96, 32);
        btnTumunuGoster.Text = "Tümü";
        btnTumunuGoster.Click += BtnTumunuGoster_Click;

        // Live Log Matrix Stream
        pnlStreamContainer.Dock = DockStyle.Fill;
        pnlStreamContainer.BackColor = MatrixTheme.MatrixBg;
        pnlStreamContainer.Padding = new Padding(0, 12, 0, 8);
        pnlStreamContainer.Controls.Add(lstOlaylar);
        pnlStreamContainer.Controls.Add(lblStreamHeader);

        lblStreamHeader.Dock = DockStyle.Top;
        lblStreamHeader.Height = 26;
        lblStreamHeader.Font = new Font("Consolas", 9.5F, FontStyle.Bold);
        lblStreamHeader.ForeColor = MatrixTheme.CyanBright;
        lblStreamHeader.Text = ">> CANLI KLAVYE OLAY AKISI (TIMESTAMP  |  EVENT  |  KEYCAP  |  DETAIL)";

        lstOlaylar.Dock = DockStyle.Fill;
        lstOlaylar.BorderStyle = BorderStyle.None;
        lstOlaylar.BackColor = MatrixTheme.MatrixBg;
        lstOlaylar.DrawMode = DrawMode.OwnerDrawFixed;
        lstOlaylar.ItemHeight = 36;
        lstOlaylar.IntegralHeight = false;
        lstOlaylar.TabStop = false;
        lstOlaylar.DrawItem += LstOlaylar_DrawItem;

        lblScopeBanner.Dock = DockStyle.Bottom;
        lblScopeBanner.Height = 24;
        lblScopeBanner.Font = new Font("Consolas", 8.5F);
        lblScopeBanner.ForeColor = MatrixTheme.TextMuted;
        lblScopeBanner.TextAlign = ContentAlignment.MiddleLeft;
        lblScopeBanner.Text = "[GUVENLI MOD] Global sistem hook'u yoktur; yalnizca bu pencere odakliyken tus kaydi yapilir.";

        // MainForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = MatrixTheme.MatrixBg;
        ClientSize = new Size(1060, 700);
        MinimumSize = new Size(900, 560);
        KeyPreview = true;
        Controls.Add(pnlRight);
        Controls.Add(pnlRail);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH 219 — KeyMatrix Event Telemetry (Eğitsel)";
        Load += MainForm_Load;
        KeyDown += MainForm_KeyDown;
        KeyUp += MainForm_KeyUp;
        KeyPress += MainForm_KeyPress;

        pnlRail.ResumeLayout(false);
        pnlRail.PerformLayout();
        pnlRight.ResumeLayout(false);
        pnlSandboxStrip.ResumeLayout(false);
        pnlStreamContainer.ResumeLayout(false);
        ResumeLayout(false);
    }
}
