using System;
using System.Windows.Forms;

namespace YMH219_KeyEventLogger.Models;

/// <summary>
/// Uygulama penceresi odaktayken yakalanan tek bir klavye olayını temsil eder.
/// </summary>
public class KeyEventRecord
{
    public DateTime Timestamp { get; set; }
    public string EventType { get; set; } = string.Empty;
    public Keys KeyCode { get; set; }
    public string KeyName { get; set; } = string.Empty;
    public string Modifiers { get; set; } = string.Empty;
    public char? KeyChar { get; set; }

    public KeyEventRecord()
    {
        Timestamp = DateTime.Now;
    }

    public KeyEventRecord(string eventType, Keys keyCode, Keys modifiers, char? keyChar = null)
    {
        Timestamp = DateTime.Now;
        EventType = eventType;
        KeyCode = keyCode;
        KeyName = keyCode == Keys.None && keyChar.HasValue ? FormatChar(keyChar.Value) : keyCode.ToString();
        Modifiers = modifiers == Keys.None ? "-" : modifiers.ToString();
        KeyChar = keyChar;
    }

    public string ToDisplayLine()
    {
        string charInfo = KeyChar.HasValue ? $" | Karakter: {FormatChar(KeyChar.Value)}" : string.Empty;
        string modInfo = Modifiers == "-" ? string.Empty : $" | Değiştirici: {Modifiers}";
        return $"[{Timestamp:HH:mm:ss.fff}] ({EventType,-8}) Tuş: {KeyName}{charInfo}{modInfo}";
    }

    public string ToLogFileLine()
    {
        string charInfo = KeyChar.HasValue ? FormatChar(KeyChar.Value) : "-";
        return $"{Timestamp:yyyy-MM-dd HH:mm:ss.fff}\t{EventType}\t{KeyName}\t{charInfo}\t{Modifiers}";
    }

    private static string FormatChar(char c) => c switch
    {
        '\r' => "\\r (Enter)",
        '\n' => "\\n",
        '\t' => "\\t (Tab)",
        ' ' => "' ' (Boşluk)",
        _ when char.IsControl(c) => $"CTRL(0x{(int)c:X2})",
        _ => $"'{c}'"
    };
}
