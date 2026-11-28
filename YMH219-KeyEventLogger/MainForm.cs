#nullable enable
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;
using YMH219_KeyEventLogger.Models;
using YMH219_KeyEventLogger.Services;
using YMH219_KeyEventLogger.UI;

namespace YMH219_KeyEventLogger;

public partial class MainForm : Form
{
    private sealed record TopKeyMetric(string KeyName, int Count, int MaxCount);

    private readonly KeyLogManager _logManager;
    private bool _filtreAktif;

    public MainForm()
    {
        InitializeComponent();
        _logManager = new KeyLogManager();
    }

    private void MainForm_Load(object? sender, EventArgs e)
    {
        dtpBaslangic.Value = DateTime.Now.Date;
        dtpBitis.Value = DateTime.Now.Date.AddDays(1).AddSeconds(-1);
        KayitDurumunuGuncelle();
        IstatistikleriGuncelle();
    }

    private void MainForm_KeyDown(object? sender, KeyEventArgs e)
    {
        if (!_logManager.IsRecording) return;
        KayitEkle(new KeyEventRecord("KeyDown", e.KeyCode, e.Modifiers));
    }

    private void MainForm_KeyPress(object? sender, KeyPressEventArgs e)
    {
        if (!_logManager.IsRecording || !chkKeyPress.Checked) return;
        KayitEkle(new KeyEventRecord("KeyPress", Keys.None, Keys.None, e.KeyChar));
    }

    private void MainForm_KeyUp(object? sender, KeyEventArgs e)
    {
        if (!_logManager.IsRecording || !chkKeyUp.Checked) return;
        KayitEkle(new KeyEventRecord("KeyUp", e.KeyCode, e.Modifiers));
    }

    private void KayitEkle(KeyEventRecord record)
    {
        _logManager.AddRecord(record);

        if (!_filtreAktif)
        {
            lstOlaylar.Items.Add(record);
            lstOlaylar.TopIndex = Math.Max(0, lstOlaylar.Items.Count - 1);
        }

        IstatistikleriGuncelle();
    }

    private void BtnBaslat_Click(object? sender, EventArgs e)
    {
        _logManager.Start();
        KayitDurumunuGuncelle();
        txtTestAlani.Inner.Focus();
        lblScopeBanner.ForeColor = MatrixTheme.Emerald;
        lblScopeBanner.Text = "[KAYIT AKTIF] Bu pencere odaktayken basilan tum tus olaylari akisa kaydediliyor.";
    }

    private void BtnDurdur_Click(object? sender, EventArgs e)
    {
        _logManager.Stop();
        KayitDurumunuGuncelle();
        lblScopeBanner.ForeColor = MatrixTheme.TextMuted;
        lblScopeBanner.Text = "[DURDURULDU] Kayit beklemeye alindi. Devam etmek icin Baslat'a basin.";
    }

    private void BtnTemizle_Click(object? sender, EventArgs e)
    {
        _logManager.Clear();
        lstOlaylar.Items.Clear();
        _filtreAktif = false;
        IstatistikleriGuncelle();
        lblScopeBanner.ForeColor = MatrixTheme.CyanBright;
        lblScopeBanner.Text = "[TEMIZLENDI] Tum tus kayitlari ve frekans sayaclari sifirlandi.";
    }

    private void BtnTxtKaydet_Click(object? sender, EventArgs e)
    {
        if (_logManager.GetTotalCount() == 0)
        {
            MessageBox.Show("Kaydedilecek tuş olayı bulunmuyor.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using SaveFileDialog dialog = new()
        {
            Title = "Klavye Olaylarını .txt Olarak Kaydet",
            Filter = "Metin Dosyası (*.txt)|*.txt|Tüm Dosyalar (*.*)|*.*",
            FileName = $"keylog_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
        };

        if (dialog.ShowDialog() != DialogResult.OK) return;

        try
        {
            IEnumerable<KeyEventRecord> kaynak = _filtreAktif
                ? _logManager.FilterRecords(dtpBaslangic.Value, dtpBitis.Value, cmbOlayTuru.SelectedItem?.ToString())
                : _logManager.Records;

            _logManager.ExportToTxt(dialog.FileName, kaynak);
            lblScopeBanner.ForeColor = MatrixTheme.Emerald;
            lblScopeBanner.Text = $"[DISA AKTARILDI] {System.IO.Path.GetFileName(dialog.FileName)}";
            MessageBox.Show("Kayıtlar .txt dosyasına başarıyla kaydedildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Dosya kaydedilirken hata oluştu:\n{ex.Message}", "Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnFiltrele_Click(object? sender, EventArgs e)
    {
        _filtreAktif = true;
        string? tur = cmbOlayTuru.SelectedItem?.ToString();
        List<KeyEventRecord> filtrelenen = _logManager.FilterRecords(dtpBaslangic.Value, dtpBitis.Value, tur);
        ListeyiDoldur(filtrelenen);
        lblScopeBanner.ForeColor = MatrixTheme.CyanBright;
        lblScopeBanner.Text = $"[FILTRE: {tur}] {filtrelenen.Count} kayit gosteriliyor.";
    }

    private void BtnTumunuGoster_Click(object? sender, EventArgs e)
    {
        _filtreAktif = false;
        cmbOlayTuru.SelectedIndex = 0;
        ListeyiDoldur(_logManager.Records);
        lblScopeBanner.ForeColor = MatrixTheme.CyanBright;
        lblScopeBanner.Text = $"[TUM KAYITLAR] Toplam {_logManager.GetTotalCount()} olay listeleniyor.";
    }

    private void ListeyiDoldur(IReadOnlyList<KeyEventRecord> records)
    {
        lstOlaylar.BeginUpdate();
        try
        {
            lstOlaylar.Items.Clear();
            foreach (KeyEventRecord record in records)
            {
                lstOlaylar.Items.Add(record);
            }
        }
        finally
        {
            lstOlaylar.EndUpdate();
        }
    }

    private void KayitDurumunuGuncelle()
    {
        bool aktif = _logManager.IsRecording;
        btnBaslat.Enabled = !aktif;
        btnDurdur.Enabled = aktif;

        if (aktif)
        {
            lblStatusPill.BackColor = MatrixTheme.EmeraldSoft;
            lblStatusPill.ForeColor = Color.FromArgb(167, 243, 208);
            lblStatusPill.Text = "KAYIT AKTİF (PENCERE İÇİ)";
        }
        else
        {
            lblStatusPill.BackColor = MatrixTheme.RoseSoft;
            lblStatusPill.ForeColor = Color.FromArgb(254, 205, 211);
            lblStatusPill.Text = "KAYIT DURDURULDU";
        }
    }

    private void IstatistikleriGuncelle()
    {
        int total = _logManager.GetTotalCount();
        int keyDown = _logManager.GetKeyDownCount();
        var topKeys = _logManager.GetTopKeys(8);
        string topName = topKeys.Count > 0 ? $"{topKeys[0].KeyName} ({topKeys[0].Count})" : "-";

        tileToplam.UpdateMetric("Toplam Olay", total.ToString());
        tileKeyDown.UpdateMetric("KeyDown Sayısı", keyDown.ToString());
        tileEnSik.UpdateMetric("En Sık Tuş", topName);

        int maxCount = topKeys.Count > 0 ? Math.Max(1, topKeys[0].Count) : 1;
        lstEnSikTuslar.BeginUpdate();
        try
        {
            lstEnSikTuslar.Items.Clear();
            foreach (var (keyName, count) in topKeys)
            {
                lstEnSikTuslar.Items.Add(new TopKeyMetric(keyName, count, maxCount));
            }
        }
        finally
        {
            lstEnSikTuslar.EndUpdate();
        }
    }

    private void LstOlaylar_DrawItem(object? sender, DrawItemEventArgs e)
    {
        if (e.Index < 0 || e.Index >= lstOlaylar.Items.Count) return;
        if (lstOlaylar.Items[e.Index] is not KeyEventRecord rec) return;

        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

        using SolidBrush bg = new(e.Index % 2 == 0 ? MatrixTheme.MatrixBg : MatrixTheme.MatrixRowAlt);
        g.FillRectangle(bg, e.Bounds);

        var (pillBg, pillFg) = rec.EventType switch
        {
            "KeyDown" => (MatrixTheme.CyanSoft, MatrixTheme.CyanBright),
            "KeyPress" => (MatrixTheme.VioletSoft, MatrixTheme.VioletBright),
            _ => (MatrixTheme.AmberSoft, MatrixTheme.AmberBright)
        };

        using Font monoFont = new("Consolas", 9F, FontStyle.Regular);
        using Font pillFont = new("Segoe UI", 8F, FontStyle.Bold);
        using Font keyFont = new("Consolas", 9F, FontStyle.Bold);
        using Font detailFont = new("Segoe UI", 8.5F, FontStyle.Regular);

        TextRenderer.DrawText(g, rec.Timestamp.ToString("HH:mm:ss.fff"), monoFont,
            new Rectangle(e.Bounds.X + 8, e.Bounds.Y, 108, e.Bounds.Height), MatrixTheme.TextMuted,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

        RectangleF pillRect = new(e.Bounds.X + 120, e.Bounds.Y + 7, 76, 22);
        using GraphicsPath pillPath = MatrixTheme.CreateRoundedRect(pillRect, 6f);
        using SolidBrush pillBrush = new(pillBg);
        g.FillPath(pillBrush, pillPath);
        TextRenderer.DrawText(g, rec.EventType, pillFont, Rectangle.Round(pillRect), pillFg,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

        string keyLabel = string.IsNullOrWhiteSpace(rec.KeyName) ? "-" : rec.KeyName;
        Size keySize = TextRenderer.MeasureText(keyLabel, keyFont);
        int keyW = Math.Clamp(keySize.Width + 18, 46, 150);
        RectangleF keyRect = new(e.Bounds.X + 208, e.Bounds.Y + 6, keyW, 24);
        using GraphicsPath keyPath = MatrixTheme.CreateRoundedRect(keyRect, 5f);
        using SolidBrush keyBg = new(MatrixTheme.CardBg);
        using Pen keyBorder = new(MatrixTheme.InputBorder, 1f);
        g.FillPath(keyBg, keyPath);
        g.DrawPath(keyBorder, keyPath);
        TextRenderer.DrawText(g, keyLabel, keyFont, Rectangle.Round(keyRect), MatrixTheme.TextBright,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

        string detail = rec.KeyChar.HasValue ? $"Karakter: '{(char.IsControl(rec.KeyChar.Value) ? ' ' : rec.KeyChar.Value)}'" : string.Empty;
        if (rec.Modifiers != "-") detail = string.IsNullOrEmpty(detail) ? $"Mod: {rec.Modifiers}" : $"{detail}  |  Mod: {rec.Modifiers}";
        if (!string.IsNullOrEmpty(detail))
        {
            TextRenderer.DrawText(g, detail, detailFont,
                new Rectangle((int)keyRect.Right + 12, e.Bounds.Y, Math.Max(40, e.Bounds.Right - (int)keyRect.Right - 16), e.Bounds.Height),
                MatrixTheme.TextDim, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }
    }

    private void LstEnSikTuslar_DrawItem(object? sender, DrawItemEventArgs e)
    {
        if (e.Index < 0 || e.Index >= lstEnSikTuslar.Items.Count) return;
        if (lstEnSikTuslar.Items[e.Index] is not TopKeyMetric item) return;

        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

        using SolidBrush bg = new(MatrixTheme.RailBg);
        g.FillRectangle(bg, e.Bounds);

        using Font nameFont = new("Consolas", 9F, FontStyle.Bold);
        using Font countFont = new("Segoe UI", 8F, FontStyle.Bold);

        TextRenderer.DrawText(g, item.KeyName, nameFont,
            new Rectangle(e.Bounds.X + 2, e.Bounds.Y + 4, 150, 18), MatrixTheme.TextBright,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

        TextRenderer.DrawText(g, $"{item.Count} kez", countFont,
            new Rectangle(e.Bounds.Right - 64, e.Bounds.Y + 4, 60, 18), MatrixTheme.CyanBright,
            TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

        int trackW = Math.Max(60, e.Bounds.Width - 6);
        RectangleF track = new(e.Bounds.X + 2, e.Bounds.Y + 25, trackW, 6);
        using GraphicsPath trackPath = MatrixTheme.CreateRoundedRect(track, 3f);
        using SolidBrush trackBrush = new(MatrixTheme.InputBg);
        g.FillPath(trackBrush, trackPath);

        float ratio = item.MaxCount > 0 ? (float)item.Count / item.MaxCount : 0f;
        float fillW = Math.Max(6f, trackW * ratio);
        RectangleF fillRect = new(track.X, track.Y, fillW, track.Height);
        using GraphicsPath fillPath = MatrixTheme.CreateRoundedRect(fillRect, 3f);
        using SolidBrush fillBrush = new(MatrixTheme.Cyan);
        g.FillPath(fillBrush, fillPath);
    }
}
