using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using YMH219_KeyEventLogger.Models;
using YMH219_KeyEventLogger.Services;
using YMH219_KeyEventLogger.UI;

namespace YMH219_KeyEventLogger;

public partial class MainForm : Form
{
    private readonly KeyLogManager _logManager;
    private bool _filtreAktif;

    public MainForm()
    {
        InitializeComponent();
        _logManager = new KeyLogManager();
    }

    private void MainForm_Load(object? sender, EventArgs e)
    {
        splitAna.FixedPanel = FixedPanel.Panel2;
        splitAna.Panel2MinSize = 260;
        splitAna.SplitterDistance = Math.Max(480, splitAna.ClientSize.Width - 290);

        dtpBaslangic.Value = DateTime.Now.Date;
        dtpBitis.Value = DateTime.Now.Date.AddDays(1).AddSeconds(-1);
        KayitDurumunuGuncelle();
        IstatistikleriGuncelle();
    }

    private void MainForm_KeyDown(object? sender, KeyEventArgs e)
    {
        if (!_logManager.IsRecording)
        {
            return;
        }

        KayitEkle(new KeyEventRecord("KeyDown", e.KeyCode, e.Modifiers));
    }

    private void MainForm_KeyPress(object? sender, KeyPressEventArgs e)
    {
        if (!_logManager.IsRecording || !chkKeyPress.Checked)
        {
            return;
        }

        KayitEkle(new KeyEventRecord("KeyPress", Keys.None, Keys.None, e.KeyChar));
    }

    private void MainForm_KeyUp(object? sender, KeyEventArgs e)
    {
        if (!_logManager.IsRecording || !chkKeyUp.Checked)
        {
            return;
        }

        KayitEkle(new KeyEventRecord("KeyUp", e.KeyCode, e.Modifiers));
    }

    private void KayitEkle(KeyEventRecord record)
    {
        _logManager.AddRecord(record);

        if (!_filtreAktif)
        {
            lstOlaylar.Items.Add(record.ToDisplayLine());
            lstOlaylar.TopIndex = Math.Max(0, lstOlaylar.Items.Count - 1);
        }

        IstatistikleriGuncelle();
    }

    private void BtnBaslat_Click(object? sender, EventArgs e)
    {
        _logManager.Start();
        KayitDurumunuGuncelle();
        txtTestAlani.Focus();
        lblAltBilgi.Text = "Kayıt aktif — Bu pencere odaktayken basılan tüm tuşlar kaydediliyor.";
    }

    private void BtnDurdur_Click(object? sender, EventArgs e)
    {
        _logManager.Stop();
        KayitDurumunuGuncelle();
        lblAltBilgi.Text = "Kayıt durduruldu.";
    }

    private void BtnTemizle_Click(object? sender, EventArgs e)
    {
        _logManager.Clear();
        lstOlaylar.Items.Clear();
        _filtreAktif = false;
        IstatistikleriGuncelle();
        lblAltBilgi.Text = "Tüm ekran kayıtları ve istatistikler temizlendi.";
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

        if (dialog.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        try
        {
            IEnumerable<KeyEventRecord> kaynak = _filtreAktif
                ? _logManager.FilterByDateRange(dtpBaslangic.Value, dtpBitis.Value)
                : _logManager.Records;

            _logManager.ExportToTxt(dialog.FileName, kaynak);
            lblAltBilgi.Text = $"Kayıtlar dışa aktarıldı: {dialog.FileName}";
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
        List<KeyEventRecord> filtrelenen = _logManager.FilterByDateRange(dtpBaslangic.Value, dtpBitis.Value);
        ListeyiDoldur(filtrelenen);
        lblAltBilgi.Text = $"Filtre uygulandı: {filtrelenen.Count} kayıt gösteriliyor.";
    }

    private void BtnTumunuGoster_Click(object? sender, EventArgs e)
    {
        _filtreAktif = false;
        ListeyiDoldur(_logManager.Records);
        lblAltBilgi.Text = $"Tüm kayıtlar gösteriliyor ({_logManager.GetTotalCount()} olay).";
    }

    private void ListeyiDoldur(IReadOnlyList<KeyEventRecord> records)
    {
        lstOlaylar.BeginUpdate();
        try
        {
            lstOlaylar.Items.Clear();
            foreach (KeyEventRecord record in records)
            {
                lstOlaylar.Items.Add(record.ToDisplayLine());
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
            badgeKayitDurumu.BadgeBackColor = AppleTheme.SystemGreenBg;
            badgeKayitDurumu.DotColor = AppleTheme.SystemGreenDot;
            badgeKayitDurumu.BadgeTextColor = AppleTheme.SystemGreen;
            badgeKayitDurumu.Text = "KAYIT AKTİF (Pencere İçi)";
        }
        else
        {
            badgeKayitDurumu.BadgeBackColor = AppleTheme.SystemRedBg;
            badgeKayitDurumu.DotColor = AppleTheme.SystemRed;
            badgeKayitDurumu.BadgeTextColor = AppleTheme.SystemRedHover;
            badgeKayitDurumu.Text = "KAYIT DURDURULDU";
        }
    }

    private void IstatistikleriGuncelle()
    {
        lblToplamOlay.Text = $"Toplam Olay: {_logManager.GetTotalCount()}";
        lblTusBasim.Text = $"KeyDown Sayısı: {_logManager.GetKeyDownCount()}";

        lstEnSikTuslar.BeginUpdate();
        try
        {
            lstEnSikTuslar.Items.Clear();
            foreach (var (keyName, count) in _logManager.GetTopKeys(8))
            {
                lstEnSikTuslar.Items.Add($"{keyName,-14} → {count} kez");
            }
        }
        finally
        {
            lstEnSikTuslar.EndUpdate();
        }
    }
}
