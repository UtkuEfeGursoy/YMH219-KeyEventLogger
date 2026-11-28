using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Linq;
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

        Shown += (_, _) =>
        {
            int avail = splitAna.ClientSize.Width;
            if (avail > 560)
            {
                splitAna.Panel2MinSize = 260;
                splitAna.Panel1MinSize = 300;
                splitAna.FixedPanel = FixedPanel.Panel2;
                splitAna.SplitterDistance = Math.Clamp(avail - 310, 300, avail - 260);
            }
        };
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
        footerBar.SetStatus("Kayıt aktif — Bu pencere odaktayken basılan tüm tuşlar kaydediliyor.", "Pencere İçi Mod", StudioTheme.Emerald);
    }

    private void BtnDurdur_Click(object? sender, EventArgs e)
    {
        _logManager.Stop();
        KayitDurumunuGuncelle();
        footerBar.SetStatus("Kayıt durduruldu.", "Beklemede", StudioTheme.Rose);
    }

    private void BtnTemizle_Click(object? sender, EventArgs e)
    {
        _logManager.Clear();
        lstOlaylar.Items.Clear();
        _filtreAktif = false;
        IstatistikleriGuncelle();
        footerBar.SetStatus("Tüm ekran kayıtları ve istatistikler temizlendi.", null, StudioTheme.RoyalBlue);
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
            footerBar.SetStatus($"Kayıtlar dışa aktarıldı: {System.IO.Path.GetFileName(dialog.FileName)}", null, StudioTheme.Emerald);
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
        footerBar.SetStatus($"Filtre uygulandı ({tur}): {filtrelenen.Count} kayıt gösteriliyor.", $"Gösterilen: {filtrelenen.Count}", StudioTheme.RoyalBlue);
    }

    private void BtnTumunuGoster_Click(object? sender, EventArgs e)
    {
        _filtreAktif = false;
        cmbOlayTuru.SelectedIndex = 0;
        ListeyiDoldur(_logManager.Records);
        footerBar.SetStatus($"Tüm kayıtlar gösteriliyor ({_logManager.GetTotalCount()} olay).", $"Toplam: {_logManager.GetTotalCount()}", StudioTheme.RoyalBlue);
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
            headerBar.SetBadge("Kayıt Aktif (Pencere İçi)", StudioTheme.EmeraldSoft, StudioTheme.EmeraldHover, StudioTheme.Emerald);
        }
        else
        {
            headerBar.SetBadge("Kayıt Durduruldu", StudioTheme.RoseSoft, StudioTheme.RoseHover, StudioTheme.Rose);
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
        tileEnSik.UpdateMetric("En Sık Basılan Tuş", topName);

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

        using SolidBrush bg = new(e.Index % 2 == 0 ? StudioTheme.CardSurface : StudioTheme.InputSurface);
        g.FillRectangle(bg, e.Bounds);

        var (pillBg, pillFg) = rec.EventType switch
        {
            "KeyDown" => (StudioTheme.RoyalBlueSoft, StudioTheme.RoyalBlueHover),
            "KeyPress" => (StudioTheme.VioletSoft, StudioTheme.Violet),
            _ => (StudioTheme.AmberSoft, StudioTheme.Amber)
        };

        using Font monoFont = new("Consolas", 9F, FontStyle.Regular);
        using Font pillFont = new("Segoe UI", 8F, FontStyle.Bold);
        using Font keyFont = new("Segoe UI", 9F, FontStyle.Bold);

        // Timestamp
        TextRenderer.DrawText(g, rec.Timestamp.ToString("HH:mm:ss.fff"), monoFont,
            new Rectangle(e.Bounds.X + 6, e.Bounds.Y, 108, e.Bounds.Height), StudioTheme.TextMuted,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

        // Event Pill
        RectangleF pillRect = new(e.Bounds.X + 118, e.Bounds.Y + 6, 74, 22);
        using GraphicsPath pillPath = StudioTheme.CreateRoundedRect(pillRect, 11f);
        using SolidBrush pillBrush = new(pillBg);
        g.FillPath(pillBrush, pillPath);
        TextRenderer.DrawText(g, rec.EventType, pillFont, Rectangle.Round(pillRect), pillFg,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

        // Keycap badge
        string keyLabel = string.IsNullOrWhiteSpace(rec.KeyName) ? "-" : rec.KeyName;
        Size keySize = TextRenderer.MeasureText(keyLabel, keyFont);
        int keyW = Math.Clamp(keySize.Width + 16, 44, 150);
        RectangleF keyRect = new(e.Bounds.X + 202, e.Bounds.Y + 5, keyW, 24);
        using GraphicsPath keyPath = StudioTheme.CreateRoundedRect(keyRect, 6f);
        using SolidBrush keyBg = new(StudioTheme.NeutralFill);
        using Pen keyBorder = new(StudioTheme.InputBorder, 1f);
        g.FillPath(keyBg, keyPath);
        g.DrawPath(keyBorder, keyPath);
        TextRenderer.DrawText(g, keyLabel, keyFont, Rectangle.Round(keyRect), StudioTheme.TextPrimary,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

        // Modifiers / char detail
        string detail = rec.KeyChar.HasValue ? $"Karakter: '{(char.IsControl(rec.KeyChar.Value) ? ' ' : rec.KeyChar.Value)}'" : string.Empty;
        if (rec.Modifiers != "-") detail = string.IsNullOrEmpty(detail) ? $"Mod: {rec.Modifiers}" : $"{detail}  |  Mod: {rec.Modifiers}";
        if (!string.IsNullOrEmpty(detail))
        {
            TextRenderer.DrawText(g, detail, new Font("Segoe UI", 8.5F),
                new Rectangle((int)keyRect.Right + 10, e.Bounds.Y, Math.Max(40, e.Bounds.Right - (int)keyRect.Right - 14), e.Bounds.Height),
                StudioTheme.TextSecondary, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
    }

    private void LstEnSikTuslar_DrawItem(object? sender, DrawItemEventArgs e)
    {
        if (e.Index < 0 || e.Index >= lstEnSikTuslar.Items.Count) return;
        if (lstEnSikTuslar.Items[e.Index] is not TopKeyMetric item) return;

        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

        using SolidBrush bg = new(StudioTheme.CardSurface);
        g.FillRectangle(bg, e.Bounds);

        using Font nameFont = new("Segoe UI", 9F, FontStyle.Bold);
        using Font countFont = new("Segoe UI", 8.5F, FontStyle.Regular);

        TextRenderer.DrawText(g, item.KeyName, nameFont,
            new Rectangle(e.Bounds.X + 2, e.Bounds.Y + 4, 110, 18), StudioTheme.TextPrimary,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

        TextRenderer.DrawText(g, $"{item.Count} kez", countFont,
            new Rectangle(e.Bounds.Right - 64, e.Bounds.Y + 4, 60, 18), StudioTheme.TextSecondary,
            TextFormatFlags.Right | TextFormatFlags.VerticalCenter);

        int trackW = Math.Max(60, e.Bounds.Width - 6);
        RectangleF track = new(e.Bounds.X + 2, e.Bounds.Y + 24, trackW, 6);
        using GraphicsPath trackPath = StudioTheme.CreateRoundedRect(track, 3f);
        using SolidBrush trackBrush = new(StudioTheme.NeutralFill);
        g.FillPath(trackBrush, trackPath);

        float ratio = item.MaxCount > 0 ? (float)item.Count / item.MaxCount : 0f;
        float fillW = Math.Max(6f, trackW * ratio);
        RectangleF fillRect = new(track.X, track.Y, fillW, track.Height);
        using GraphicsPath fillPath = StudioTheme.CreateRoundedRect(fillRect, 3f);
        using SolidBrush fillBrush = new(StudioTheme.RoyalBlue);
        g.FillPath(fillBrush, fillPath);
    }
}
