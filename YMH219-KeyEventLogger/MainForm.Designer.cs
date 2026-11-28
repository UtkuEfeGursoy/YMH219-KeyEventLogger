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
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private Panel pnlUstDurum = null!;
    private Label lblUygulamaBaslik = null!;
    private AppleStatusBadge badgeKayitDurumu = null!;
    private Label lblGuvenlikNotu = null!;
    private Panel pnlHeaderBorder = null!;

    private Panel pnlIcerik = null!;
    private AppleCardPanel cardKontroller = null!;
    private AppleButton btnBaslat = null!;
    private AppleButton btnDurdur = null!;
    private AppleButton btnTemizle = null!;
    private AppleButton btnTxtKaydet = null!;
    private CheckBox chkKeyUp = null!;
    private CheckBox chkKeyPress = null!;

    private AppleCardPanel cardTestVeFiltre = null!;
    private Label lblTestBaslik = null!;
    private TextBox txtTestAlani = null!;
    private Label lblFiltre = null!;
    private DateTimePicker dtpBaslangic = null!;
    private DateTimePicker dtpBitis = null!;
    private AppleButton btnFiltrele = null!;
    private AppleButton btnTumunuGoster = null!;

    private SplitContainer splitAna = null!;
    private AppleCardPanel cardKayitlar = null!;
    private Label lblKayitlarBaslik = null!;
    private ListBox lstOlaylar = null!;
    private AppleCardPanel cardIstatistik = null!;
    private Label lblIstatistikBaslik = null!;
    private Label lblToplamOlay = null!;
    private Label lblTusBasim = null!;
    private Label lblEnSikBaslik = null!;
    private ListBox lstEnSikTuslar = null!;

    private StatusStrip statusStrip1 = null!;
    private ToolStripStatusLabel lblAltBilgi = null!;

    private void InitializeComponent()
    {
        pnlUstDurum = new Panel();
        lblUygulamaBaslik = new Label();
        badgeKayitDurumu = new AppleStatusBadge();
        lblGuvenlikNotu = new Label();
        pnlHeaderBorder = new Panel();

        pnlIcerik = new Panel();
        cardKontroller = new AppleCardPanel();
        btnBaslat = new AppleButton();
        btnDurdur = new AppleButton();
        btnTemizle = new AppleButton();
        btnTxtKaydet = new AppleButton();
        chkKeyUp = new CheckBox();
        chkKeyPress = new CheckBox();

        cardTestVeFiltre = new AppleCardPanel();
        lblTestBaslik = new Label();
        txtTestAlani = new TextBox();
        lblFiltre = new Label();
        dtpBaslangic = new DateTimePicker();
        dtpBitis = new DateTimePicker();
        btnFiltrele = new AppleButton();
        btnTumunuGoster = new AppleButton();

        splitAna = new SplitContainer();
        cardKayitlar = new AppleCardPanel();
        lblKayitlarBaslik = new Label();
        lstOlaylar = new ListBox();
        cardIstatistik = new AppleCardPanel();
        lblIstatistikBaslik = new Label();
        lblToplamOlay = new Label();
        lblTusBasim = new Label();
        lblEnSikBaslik = new Label();
        lstEnSikTuslar = new ListBox();

        statusStrip1 = new StatusStrip();
        lblAltBilgi = new ToolStripStatusLabel();

        pnlUstDurum.SuspendLayout();
        pnlIcerik.SuspendLayout();
        cardKontroller.SuspendLayout();
        cardTestVeFiltre.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitAna).BeginInit();
        splitAna.Panel1.SuspendLayout();
        splitAna.Panel2.SuspendLayout();
        splitAna.SuspendLayout();
        cardKayitlar.SuspendLayout();
        cardIstatistik.SuspendLayout();
        statusStrip1.SuspendLayout();
        SuspendLayout();

        // Top Header (Apple Console style)
        pnlUstDurum.BackColor = AppleTheme.WindowBackground;
        pnlUstDurum.Dock = DockStyle.Top;
        pnlUstDurum.Size = new Size(980, 74);
        pnlUstDurum.Padding = new Padding(16, 12, 16, 8);
        pnlUstDurum.Controls.Add(badgeKayitDurumu);
        pnlUstDurum.Controls.Add(lblUygulamaBaslik);
        pnlUstDurum.Controls.Add(lblGuvenlikNotu);

        lblUygulamaBaslik.Location = new Point(16, 12);
        lblUygulamaBaslik.Size = new Size(340, 28);
        lblUygulamaBaslik.Font = AppleTheme.FontTitle;
        lblUygulamaBaslik.ForeColor = AppleTheme.TextPrimary;
        lblUygulamaBaslik.Text = "Key Event Logger";

        badgeKayitDurumu.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        badgeKayitDurumu.Location = new Point(624, 12);
        badgeKayitDurumu.Size = new Size(340, 30);
        badgeKayitDurumu.Text = "KAYIT DURDURULDU";

        lblGuvenlikNotu.Location = new Point(16, 44);
        lblGuvenlikNotu.Size = new Size(948, 22);
        lblGuvenlikNotu.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblGuvenlikNotu.Font = AppleTheme.FontCaption;
        lblGuvenlikNotu.ForeColor = AppleTheme.TextSecondary;
        lblGuvenlikNotu.Text = "Eğitsel Kapsam: Global hook içermez. Yalnızca bu pencere odaktayken oluşan KeyDown, KeyPress ve KeyUp olaylarını yerel olarak izler.";

        pnlHeaderBorder.Dock = DockStyle.Top;
        pnlHeaderBorder.Height = 1;
        pnlHeaderBorder.BackColor = AppleTheme.HairlineBorder;

        // Main Content Wrapper
        pnlIcerik.Dock = DockStyle.Fill;
        pnlIcerik.BackColor = AppleTheme.WindowBackground;
        pnlIcerik.Padding = new Padding(16, 12, 16, 12);
        pnlIcerik.Controls.Add(splitAna);
        pnlIcerik.Controls.Add(cardTestVeFiltre);
        pnlIcerik.Controls.Add(cardKontroller);

        // Controls Card
        cardKontroller.Dock = DockStyle.Top;
        cardKontroller.Size = new Size(948, 60);
        cardKontroller.Padding = new Padding(14, 12, 14, 12);
        cardKontroller.Controls.AddRange(new Control[]
        {
            btnBaslat, btnDurdur, btnTemizle, btnTxtKaydet, chkKeyUp, chkKeyPress
        });

        btnBaslat.Variant = AppleButtonVariant.Success;
        btnBaslat.Location = new Point(14, 12);
        btnBaslat.Size = new Size(108, 36);
        btnBaslat.Text = "Başlat";
        btnBaslat.Click += BtnBaslat_Click;

        btnDurdur.Variant = AppleButtonVariant.Destructive;
        btnDurdur.Location = new Point(130, 12);
        btnDurdur.Size = new Size(108, 36);
        btnDurdur.Enabled = false;
        btnDurdur.Text = "Durdur";
        btnDurdur.Click += BtnDurdur_Click;

        btnTemizle.Variant = AppleButtonVariant.Secondary;
        btnTemizle.Location = new Point(246, 12);
        btnTemizle.Size = new Size(104, 36);
        btnTemizle.Text = "Temizle";
        btnTemizle.Click += BtnTemizle_Click;

        btnTxtKaydet.Variant = AppleButtonVariant.Primary;
        btnTxtKaydet.Location = new Point(358, 12);
        btnTxtKaydet.Size = new Size(124, 36);
        btnTxtKaydet.Text = ".txt Kaydet";
        btnTxtKaydet.Click += BtnTxtKaydet_Click;

        chkKeyUp.AutoSize = true;
        chkKeyUp.Checked = false;
        chkKeyUp.Font = AppleTheme.FontBody;
        chkKeyUp.ForeColor = AppleTheme.TextPrimary;
        chkKeyUp.Location = new Point(504, 20);
        chkKeyUp.Text = "KeyUp olayları";

        chkKeyPress.AutoSize = true;
        chkKeyPress.Checked = true;
        chkKeyPress.Font = AppleTheme.FontBody;
        chkKeyPress.ForeColor = AppleTheme.TextPrimary;
        chkKeyPress.Location = new Point(635, 20);
        chkKeyPress.Text = "KeyPress karakterleri";

        // Test & Filter Card
        cardTestVeFiltre.Dock = DockStyle.Top;
        cardTestVeFiltre.Size = new Size(948, 108);
        cardTestVeFiltre.Padding = new Padding(14, 12, 14, 12);
        cardTestVeFiltre.Margin = new Padding(0, 10, 0, 10);
        cardTestVeFiltre.Controls.AddRange(new Control[]
        {
            lblTestBaslik, txtTestAlani, lblFiltre, dtpBaslangic, dtpBitis, btnFiltrele, btnTumunuGoster
        });

        lblTestBaslik.Location = new Point(14, 14);
        lblTestBaslik.Size = new Size(135, 24);
        lblTestBaslik.Font = AppleTheme.FontSection;
        lblTestBaslik.ForeColor = AppleTheme.TextPrimary;
        lblTestBaslik.Text = "Test Yazım Alanı";

        txtTestAlani.Location = new Point(156, 12);
        txtTestAlani.Size = new Size(776, 28);
        txtTestAlani.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtTestAlani.Font = AppleTheme.FontBody;
        txtTestAlani.BackColor = AppleTheme.WindowBackground;
        txtTestAlani.ForeColor = AppleTheme.TextPrimary;
        txtTestAlani.BorderStyle = BorderStyle.FixedSingle;
        txtTestAlani.PlaceholderText = "Başlat'a bastıktan sonra klavye olaylarını test etmek için buraya yazın...";

        lblFiltre.Location = new Point(14, 60);
        lblFiltre.Size = new Size(135, 24);
        lblFiltre.Font = AppleTheme.FontBody;
        lblFiltre.ForeColor = AppleTheme.TextSecondary;
        lblFiltre.Text = "Tarih / Saat Filtresi";

        dtpBaslangic.Format = DateTimePickerFormat.Custom;
        dtpBaslangic.CustomFormat = "dd.MM.yyyy HH:mm:ss";
        dtpBaslangic.Font = AppleTheme.FontBody;
        dtpBaslangic.Location = new Point(156, 56);
        dtpBaslangic.Size = new Size(176, 26);

        dtpBitis.Format = DateTimePickerFormat.Custom;
        dtpBitis.CustomFormat = "dd.MM.yyyy HH:mm:ss";
        dtpBitis.Font = AppleTheme.FontBody;
        dtpBitis.Location = new Point(342, 56);
        dtpBitis.Size = new Size(176, 26);

        btnFiltrele.Variant = AppleButtonVariant.Secondary;
        btnFiltrele.Location = new Point(530, 53);
        btnFiltrele.Size = new Size(96, 32);
        btnFiltrele.Text = "Filtrele";
        btnFiltrele.Click += BtnFiltrele_Click;

        btnTumunuGoster.Variant = AppleButtonVariant.Secondary;
        btnTumunuGoster.Location = new Point(634, 53);
        btnTumunuGoster.Size = new Size(126, 32);
        btnTumunuGoster.Text = "Tümünü Göster";
        btnTumunuGoster.Click += BtnTumunuGoster_Click;

        // SplitContainer
        splitAna.Dock = DockStyle.Fill;
        splitAna.Location = new Point(16, 180);
        splitAna.Size = new Size(948, 370);
        splitAna.SplitterDistance = 630;
        splitAna.SplitterWidth = 10;
        splitAna.BackColor = AppleTheme.WindowBackground;
        splitAna.Panel1.BackColor = AppleTheme.WindowBackground;
        splitAna.Panel1.Padding = new Padding(0, 10, 0, 0);
        splitAna.Panel2.BackColor = AppleTheme.WindowBackground;
        splitAna.Panel2.Padding = new Padding(0, 10, 0, 0);
        splitAna.Panel1.Controls.Add(cardKayitlar);
        splitAna.Panel2.Controls.Add(cardIstatistik);

        cardKayitlar.Dock = DockStyle.Fill;
        cardKayitlar.Padding = new Padding(14, 12, 14, 12);
        cardKayitlar.Controls.Add(lstOlaylar);
        cardKayitlar.Controls.Add(lblKayitlarBaslik);

        lblKayitlarBaslik.Dock = DockStyle.Top;
        lblKayitlarBaslik.Height = 28;
        lblKayitlarBaslik.Font = AppleTheme.FontSection;
        lblKayitlarBaslik.ForeColor = AppleTheme.TextPrimary;
        lblKayitlarBaslik.Text = "Yakalanan Klavye Olayları";

        lstOlaylar.Dock = DockStyle.Fill;
        lstOlaylar.BorderStyle = BorderStyle.None;
        lstOlaylar.BackColor = AppleTheme.CardBackground;
        lstOlaylar.ForeColor = AppleTheme.TextPrimary;
        lstOlaylar.Font = new Font("Consolas", 9.5F);
        lstOlaylar.HorizontalScrollbar = true;
        lstOlaylar.IntegralHeight = false;

        cardIstatistik.Dock = DockStyle.Fill;
        cardIstatistik.Padding = new Padding(14, 12, 14, 12);
        cardIstatistik.Controls.Add(lstEnSikTuslar);
        cardIstatistik.Controls.Add(lblEnSikBaslik);
        cardIstatistik.Controls.Add(lblTusBasim);
        cardIstatistik.Controls.Add(lblToplamOlay);
        cardIstatistik.Controls.Add(lblIstatistikBaslik);

        lblIstatistikBaslik.Dock = DockStyle.Top;
        lblIstatistikBaslik.Height = 28;
        lblIstatistikBaslik.Font = AppleTheme.FontSection;
        lblIstatistikBaslik.ForeColor = AppleTheme.TextPrimary;
        lblIstatistikBaslik.Text = "Tuş İstatistikleri";

        lblToplamOlay.Dock = DockStyle.Top;
        lblToplamOlay.Height = 26;
        lblToplamOlay.Font = AppleTheme.FontBody;
        lblToplamOlay.ForeColor = AppleTheme.TextPrimary;
        lblToplamOlay.Text = "Toplam Olay: 0";

        lblTusBasim.Dock = DockStyle.Top;
        lblTusBasim.Height = 26;
        lblTusBasim.Font = AppleTheme.FontBody;
        lblTusBasim.ForeColor = AppleTheme.TextSecondary;
        lblTusBasim.Text = "KeyDown Sayısı: 0";

        lblEnSikBaslik.Dock = DockStyle.Top;
        lblEnSikBaslik.Height = 28;
        lblEnSikBaslik.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblEnSikBaslik.ForeColor = AppleTheme.TextPrimary;
        lblEnSikBaslik.Text = "En Sık Basılan Tuşlar";

        lstEnSikTuslar.Dock = DockStyle.Fill;
        lstEnSikTuslar.BorderStyle = BorderStyle.None;
        lstEnSikTuslar.BackColor = AppleTheme.CardBackground;
        lstEnSikTuslar.ForeColor = AppleTheme.TextPrimary;
        lstEnSikTuslar.Font = AppleTheme.FontBody;
        lstEnSikTuslar.IntegralHeight = false;

        // StatusStrip
        statusStrip1.BackColor = AppleTheme.WindowBackground;
        statusStrip1.ForeColor = AppleTheme.TextSecondary;
        statusStrip1.Items.Add(lblAltBilgi);
        lblAltBilgi.Spring = true;
        lblAltBilgi.TextAlign = ContentAlignment.MiddleLeft;
        lblAltBilgi.Text = "Hazır — Kaydı başlatmak için 'Başlat' butonuna basın.";

        // MainForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = AppleTheme.WindowBackground;
        ClientSize = new Size(980, 660);
        MinimumSize = new Size(840, 540);
        KeyPreview = true;
        Controls.Add(pnlIcerik);
        Controls.Add(pnlHeaderBorder);
        Controls.Add(pnlUstDurum);
        Controls.Add(statusStrip1);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH 219 — Key Event Logger (Apple Console Mimarisi)";
        Load += MainForm_Load;
        KeyDown += MainForm_KeyDown;
        KeyUp += MainForm_KeyUp;
        KeyPress += MainForm_KeyPress;

        pnlUstDurum.ResumeLayout(false);
        pnlIcerik.ResumeLayout(false);
        cardKontroller.ResumeLayout(false);
        cardKontroller.PerformLayout();
        cardTestVeFiltre.ResumeLayout(false);
        cardTestVeFiltre.PerformLayout();
        splitAna.Panel1.ResumeLayout(false);
        splitAna.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitAna).EndInit();
        splitAna.ResumeLayout(false);
        cardKayitlar.ResumeLayout(false);
        cardIstatistik.ResumeLayout(false);
        statusStrip1.ResumeLayout(false);
        statusStrip1.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
