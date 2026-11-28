using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using YMH219_KeyEventLogger.Models;

namespace YMH219_KeyEventLogger.Services;

/// <summary>
/// Eğitsel amaçlı yerel klavye olay kayıtlarını yöneten, filtreleyen ve .txt dosyasına aktaran servis.
/// Global hook kullanmaz; yalnızca aktif pencere içi olayları tutar.
/// </summary>
public class KeyLogManager
{
    private readonly List<KeyEventRecord> _records = new();

    public bool IsRecording { get; private set; }
    public IReadOnlyList<KeyEventRecord> Records => _records.AsReadOnly();

    public void Start() => IsRecording = true;

    public void Stop() => IsRecording = false;

    public void AddRecord(KeyEventRecord record)
    {
        ArgumentNullException.ThrowIfNull(record);
        _records.Add(record);
    }

    public void Clear()
    {
        _records.Clear();
    }

    public int GetTotalCount() => _records.Count;

    public int GetKeyDownCount() => _records.Count(r => r.EventType == "KeyDown");

    public List<(string KeyName, int Count)> GetTopKeys(int topN = 5)
    {
        return _records
            .Where(r => r.EventType == "KeyDown" && !string.IsNullOrWhiteSpace(r.KeyName))
            .GroupBy(r => r.KeyName)
            .Select(g => (KeyName: g.Key, Count: g.Count()))
            .OrderByDescending(x => x.Count)
            .ThenBy(x => x.KeyName)
            .Take(topN)
            .ToList();
    }

    public List<KeyEventRecord> FilterRecords(DateTime start, DateTime end, string? eventTypeFilter = null)
    {
        if (end < start)
        {
            (start, end) = (end, start);
        }

        IEnumerable<KeyEventRecord> query = _records.Where(r => r.Timestamp >= start && r.Timestamp <= end);
        if (!string.IsNullOrWhiteSpace(eventTypeFilter) &&
            !string.Equals(eventTypeFilter, "Tüm Olaylar", StringComparison.OrdinalIgnoreCase))
        {
            query = query.Where(r => string.Equals(r.EventType, eventTypeFilter, StringComparison.OrdinalIgnoreCase));
        }

        return query.ToList();
    }

    public List<KeyEventRecord> FilterByDateRange(DateTime start, DateTime end) => FilterRecords(start, end);

    public void ExportToTxt(string filePath, IEnumerable<KeyEventRecord>? recordsToExport = null)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("Geçerli bir dosya yolu belirtilmelidir.", nameof(filePath));
        }

        List<KeyEventRecord> list = (recordsToExport ?? _records).ToList();
        using StreamWriter writer = new(filePath, append: false, Encoding.UTF8);
        writer.WriteLine("YMH 219 - Eğitsel Key Event Logger Kayıt Raporu");
        writer.WriteLine($"Oluşturma Tarihi: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
        writer.WriteLine($"Kayıt Sayısı: {list.Count}");
        writer.WriteLine("Zaman\tOlayTürü\tTuş\tKarakter\tDeğiştiriciler");
        writer.WriteLine(new string('-', 72));

        foreach (KeyEventRecord record in list)
        {
            writer.WriteLine(record.ToLogFileLine());
        }
    }
}
