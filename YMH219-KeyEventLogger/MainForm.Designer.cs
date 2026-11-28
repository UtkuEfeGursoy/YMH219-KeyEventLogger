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

    private StudioHeaderBar headerBar = null!;
    private StudioFooterBar footerBar = null!;
    private Panel pnlWorkspace = null!;

    private Panel pnlStatsRow = null!;
    private StudioStatTile tileToplam = null!;
    private StudioStatTile tileKeyDown = null!;
    private StudioStatTile tileEnSik = null!;

    private StudioCard cardKontrol = null!;
    private StudioButton btnBaslat = null!;
    private StudioButton btnDurdur = null!;
    private StudioButton btnTemizle = null!;
    private StudioButton btnTxtKaydet = null!;
    private CheckBox chkKeyUp = null!;
    private CheckBox chkKeyPress = null!;

    private StudioCard cardTestFiltre = null!;
    private Label lblTest = null!;
    private StudioTextBox txtTestAlani = null!;
    private Label lblFiltre = null!;
    private DateTimePicker dtpBaslangic = null!;
    private DateTimePicker dtpBitis = null!;
    private ComboBox cmbOlayTuru = null!;
    private StudioButton btnFiltrele = null!;
    private StudioButton btnTumunuGoster = null!;

    private SplitContainer splitAna = null!;
    private StudioCard cardKayitlar = null!;
    private Label lblKayitlarBaslik = null!;
    private ListBox lstOlaylar = null!;
    private StudioCard cardIstatistik = null!;
    private Label lblIstatistikBaslik = null!;
    private ListBox lstEnSikTuslar = null!;

    private void InitializeComponent()
    {
        headerBar = new StudioHeaderBar();
        footerBar = new StudioFooterBar();
        pnlWorkspace = new Panel();

        pnlStatsRow = new Panel();
        tileToplam = new StudioStatTile();
        tileKeyDown = new StudioStatTile();
        tileEnSik = new StudioStatTile();

        cardKontrol = new StudioCard();
        btnBaslat = new StudioButton();
        btnDurdur = new StudioButton();
        btnTemizle = new StudioButton();
        btnTxtKaydet = new StudioButton();
        chkKeyUp = new CheckBox();
        chkKeyPress = new CheckBox();

        cardTestFiltre = new StudioCard();
        lblTest = new Label();
        txtTestAlani = new StudioTextBox();
        lblFiltre = new Label();
        dtpBaslangic = new DateTimePicker();
        dtpBitis = new DateTimePicker();
        cmbOlayTuru = new ComboBox();
        btnFiltrele = new StudioButton();
        btnTumunuGoster = new StudioButton();

        splitAna = new SplitContainer();
        cardKayitlar = new StudioCard();
        lblKayitlarBaslik = new Label();
        lstOlaylar = new ListBox();
        cardIstatistik = new StudioCard();
        lblIstatistikBaslik = new Label();
        lstEnSikTuslar = new ListBox();

        pnlWorkspace.SuspendLayout();
        pnlStatsRow.SuspendLayout();
        cardKontrol.SuspendLayout();
        cardTestFiltre.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitAna).BeginInit();
        splitAna.Panel1.SuspendLayout();
        splitAna.Panel2.SuspendLayout();
        splitAna.SuspendLayout();
        cardKayitlar.SuspendLayout();
        cardIstatistik.SuspendLayout();
        SuspendLayout();

        // Hero Header
        headerBar.IconKind = StudioIconKind.Keyboard;
        headerBar.IconAccent = StudioTheme.Violet;
        headerBar.Title = "Key Event Telemetry";
        headerBar.Subtitle = "Eğitsel Kapsam: Global hook içermez — yalnızca bu pencere odaktayken yerel olayları izler";
        headerBar.BadgeText = "Kayıt Durduruldu";

        // Workspace
        pnlWorkspace.Dock = DockStyle.Fill;
        pnlWorkspace.BackColor = StudioTheme.AppCanvas;
        pnlWorkspace.Padding = new Padding(18, 14, 18, 14);
        pnlWorkspace.Controls.Add(splitAna);
        pnlWorkspace.Controls.Add(cardTestFiltre);
        pnlWorkspace.Controls.Add(cardKontrol);
        pnlWorkspace.Controls.Add(pnlStatsRow);

        // KPI Row
        pnlStatsRow.Dock = DockStyle.Top;
        pnlStatsRow.BackColor = StudioTheme.AppCanvas;
        pnlStatsRow.Height = 78;
        pnlStatsRow.Padding = new Padding(0, 0, 0, 10);
        pnlStatsRow.Controls.AddRange(new Control[] { tileToplam, tileKeyDown, tileEnSik });
        pnlStatsRow.Resize += (_, _) =>
        {
            int w = pnlStatsRow.ClientSize.Width;
            int tileW = (w - 24) / 3;
            tileToplam.Width = tileW;
            tileKeyDown.Left = tileW + 12;
            tileKeyDown.Width = tileW;
            tileEnSik.Left = (tileW + 12) * 2;
            tileEnSik.Width = w - tileEnSik.Left;
        };

        tileToplam.Location = new Point(0, 0);
        tileToplam.Size = new Size(320, 68);
        tileToplam.AccentColor = StudioTheme.RoyalBlue;
        tileToplam.Caption = "Toplam Olay";
        tileToplam.ValueText = "0";

        tileKeyDown.Location = new Point(332, 0);
        tileKeyDown.Size = new Size(320, 68);
        tileKeyDown.AccentColor = StudioTheme.Emerald;
        tileKeyDown.Caption = "KeyDown Sayısı";
        tileKeyDown.ValueText = "0";

        tileEnSik.Location = new Point(664, 0);
        tileEnSik.Size = new Size(320, 68);
        tileEnSik.AccentColor = StudioTheme.Violet;
        tileEnSik.Caption = "En Sık Basılan Tuş";
        tileEnSik.ValueText = "-";

        // Control Card (TabStop = false so Space/Enter never trigger buttons while logging)
        cardKontrol.Dock = DockStyle.Top;
        cardKontrol.Height = 64;
        cardKontrol.Padding = new Padding(14, 12, 14, 12);
        cardKontrol.Controls.AddRange(new Control[]
        {
            btnBaslat, btnDurdur, btnTemizle, btnTxtKaydet, chkKeyUp, chkKeyPress
        });

        btnBaslat.Variant = StudioButtonVariant.Success;
        btnBaslat.Glyph = StudioGlyph.Play;
        btnBaslat.Location = new Point(14, 13);
        btnBaslat.Size = new Size(116, 38);
        btnBaslat.TabStop = false;
        btnBaslat.Text = "Başlat";
        btnBaslat.Click += BtnBaslat_Click;

        btnDurdur.Variant = StudioButtonVariant.Destructive;
        btnDurdur.Glyph = StudioGlyph.Stop;
        btnDurdur.Location = new Point(138, 13);
        btnDurdur.Size = new Size(116, 38);
        btnDurdur.Enabled = false;
        btnDurdur.TabStop = false;
        btnDurdur.Text = "Durdur";
        btnDurdur.Click += BtnDurdur_Click;

        btnTemizle.Variant = StudioButtonVariant.Secondary;
        btnTemizle.Glyph = StudioGlyph.Trash;
        btnTemizle.Location = new Point(262, 13);
        btnTemizle.Size = new Size(112, 38);
        btnTemizle.TabStop = false;
        btnTemizle.Text = "Temizle";
        btnTemizle.Click += BtnTemizle_Click;

        btnTxtKaydet.Variant = StudioButtonVariant.Primary;
        btnTxtKaydet.Glyph = StudioGlyph.Export;
        btnTxtKaydet.Location = new Point(382, 13);
        btnTxtKaydet.Size = new Size(134, 38);
        btnTxtKaydet.TabStop = false;
        btnTxtKaydet.Text = ".txt Kaydet";
        btnTxtKaydet.Click += BtnTxtKaydet_Click;

        chkKeyUp.AutoSize = true;
        chkKeyUp.Checked = false;
        chkKeyUp.TabStop = false;
        chkKeyUp.Font = new Font("Segoe UI", 9.5F);
        chkKeyUp.ForeColor = StudioTheme.TextPrimary;
        chkKeyUp.Location = new Point(540, 22);
        chkKeyUp.Text = "KeyUp olaylarını yakala";

        chkKeyPress.AutoSize = true;
        chkKeyPress.Checked = true;
        chkKeyPress.TabStop = false;
        chkKeyPress.Font = new Font("Segoe UI", 9.5F);
        chkKeyPress.ForeColor = StudioTheme.TextPrimary;
        chkKeyPress.Location = new Point(718, 22);
        chkKeyPress.Text = "KeyPress karakterlerini yakala";

        // Test & Filter Card
        cardTestFiltre.Dock = DockStyle.Top;
        cardTestFiltre.Height = 112;
        cardTestFiltre.Padding = new Padding(14, 12, 14, 12);
        cardTestFiltre.Controls.AddRange(new Control[]
        {
            lblTest, txtTestAlani, lblFiltre, dtpBaslangic, dtpBitis, cmbOlayTuru, btnFiltrele, btnTumunuGoster
        });
        cardTestFiltre.Resize += (_, _) =>
        {
            int w = Math.Max(400, cardTestFiltre.ClientSize.Width - 28);
            txtTestAlani.Width = Math.Max(200, w - 134);
        };

        lblTest.Location = new Point(14, 18);
        lblTest.Size = new Size(126, 22);
        lblTest.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblTest.ForeColor = StudioTheme.TextSecondary;
        lblTest.Text = "Test Yazım Alanı";

        txtTestAlani.Location = new Point(146, 10);
        txtTestAlani.Size = new Size(824, 38);
        txtTestAlani.PlaceholderText = "Başlat'a bastıktan sonra klavye olaylarını görmek için buraya yazın...";

        lblFiltre.Location = new Point(14, 66);
        lblFiltre.Size = new Size(126, 22);
        lblFiltre.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblFiltre.ForeColor = StudioTheme.TextSecondary;
        lblFiltre.Text = "Zaman ve Tür";

        dtpBaslangic.Format = DateTimePickerFormat.Custom;
        dtpBaslangic.CustomFormat = "dd.MM.yyyy HH:mm:ss";
        dtpBaslangic.Font = new Font("Segoe UI", 9F);
        dtpBaslangic.TabStop = false;
        dtpBaslangic.Location = new Point(146, 62);
        dtpBaslangic.Size = new Size(168, 26);

        dtpBitis.Format = DateTimePickerFormat.Custom;
        dtpBitis.CustomFormat = "dd.MM.yyyy HH:mm:ss";
        dtpBitis.Font = new Font("Segoe UI", 9F);
        dtpBitis.TabStop = false;
        dtpBitis.Location = new Point(322, 62);
        dtpBitis.Size = new Size(168, 26);

        cmbOlayTuru.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbOlayTuru.Font = new Font("Segoe UI", 9F);
        cmbOlayTuru.TabStop = false;
        cmbOlayTuru.Location = new Point(498, 62);
        cmbOlayTuru.Size = new Size(146, 26);
        cmbOlayTuru.Items.AddRange(new object[] { "Tüm Olaylar", "KeyDown", "KeyPress", "KeyUp" });
        cmbOlayTuru.SelectedIndex = 0;

        btnFiltrele.Variant = StudioButtonVariant.Secondary;
        btnFiltrele.Glyph = StudioGlyph.Filter;
        btnFiltrele.Location = new Point(654, 58);
        btnFiltrele.Size = new Size(106, 34);
        btnFiltrele.TabStop = false;
        btnFiltrele.Text = "Filtrele";
        btnFiltrele.Click += BtnFiltrele_Click;

        btnTumunuGoster.Variant = StudioButtonVariant.Ghost;
        btnTumunuGoster.Glyph = StudioGlyph.Refresh;
        btnTumunuGoster.Location = new Point(768, 58);
        btnTumunuGoster.Size = new Size(156, 34);
        btnTumunuGoster.TabStop = false;
        btnTumunuGoster.Text = "Tümünü Göster";
        btnTumunuGoster.Click += BtnTumunuGoster_Click;

        // SplitContainer
        splitAna.Dock = DockStyle.Fill;
        splitAna.BackColor = StudioTheme.AppCanvas;
        splitAna.SplitterDistance = 640;
        splitAna.SplitterWidth = 14;
        splitAna.Panel1.BackColor = StudioTheme.AppCanvas;
        splitAna.Panel1.Padding = new Padding(0, 12, 0, 0);
        splitAna.Panel2.BackColor = StudioTheme.AppCanvas;
        splitAna.Panel2.Padding = new Padding(0, 12, 0, 0);
        splitAna.Panel1.Controls.Add(cardKayitlar);
        splitAna.Panel2.Controls.Add(cardIstatistik);

        cardKayitlar.Dock = DockStyle.Fill;
        cardKayitlar.Padding = new Padding(16, 14, 16, 14);
        cardKayitlar.Controls.Add(lstOlaylar);
        cardKayitlar.Controls.Add(lblKayitlarBaslik);

        lblKayitlarBaslik.Dock = DockStyle.Top;
        lblKayitlarBaslik.Height = 28;
        lblKayitlarBaslik.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblKayitlarBaslik.ForeColor = StudioTheme.TextPrimary;
        lblKayitlarBaslik.Text = "Canlı Tuş Olayı Akışı";

        lstOlaylar.Dock = DockStyle.Fill;
        lstOlaylar.BorderStyle = BorderStyle.None;
        lstOlaylar.BackColor = StudioTheme.CardSurface;
        lstOlaylar.DrawMode = DrawMode.OwnerDrawFixed;
        lstOlaylar.ItemHeight = 34;
        lstOlaylar.IntegralHeight = false;
        lstOlaylar.DrawItem += LstOlaylar_DrawItem;

        cardIstatistik.Dock = DockStyle.Fill;
        cardIstatistik.Padding = new Padding(16, 14, 16, 14);
        cardIstatistik.Controls.Add(lstEnSikTuslar);
        cardIstatistik.Controls.Add(lblIstatistikBaslik);

        lblIstatistikBaslik.Dock = DockStyle.Top;
        lblIstatistikBaslik.Height = 28;
        lblIstatistikBaslik.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblIstatistikBaslik.ForeColor = StudioTheme.TextPrimary;
        lblIstatistikBaslik.Text = "En Sık Basılan Tuşlar (Frekans)";

        lstEnSikTuslar.Dock = DockStyle.Fill;
        lstEnSikTuslar.BorderStyle = BorderStyle.None;
        lstEnSikTuslar.BackColor = StudioTheme.CardSurface;
        lstEnSikTuslar.DrawMode = DrawMode.OwnerDrawFixed;
        lstEnSikTuslar.ItemHeight = 36;
        lstEnSikTuslar.IntegralHeight = false;
        lstEnSikTuslar.DrawItem += LstEnSikTuslar_DrawItem;

        // MainForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = StudioTheme.AppCanvas;
        ClientSize = new Size(1020, 700);
        MinimumSize = new Size(880, 560);
        KeyPreview = true;
        Controls.Add(pnlWorkspace);
        Controls.Add(footerBar);
        Controls.Add(headerBar);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH 219 — Key Event Telemetry (Eğitsel)";
        Load += MainForm_Load;
        KeyDown += MainForm_KeyDown;
        KeyUp += MainForm_KeyUp;
        KeyPress += MainForm_KeyPress;

        pnlWorkspace.ResumeLayout(false);
        pnlStatsRow.ResumeLayout(false);
        cardKontrol.ResumeLayout(false);
        cardKontrol.PerformLayout();
        cardTestFiltre.ResumeLayout(false);
        splitAna.Panel1.ResumeLayout(false);
        splitAna.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitAna).EndInit();
        splitAna.ResumeLayout(false);
        cardKayitlar.ResumeLayout(false);
        cardIstatistik.ResumeLayout(false);
        ResumeLayout(false);
    }
}
