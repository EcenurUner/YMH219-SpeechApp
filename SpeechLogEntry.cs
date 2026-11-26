using System;

namespace YMH219_SpeechApp;

public class SpeechLogEntry
{
    public DateTime Timestamp { get; set; }
    public string Text { get; set; }
    public float Confidence { get; set; } 
    public string OperationType { get; set; }

    public SpeechLogEntry(string text, float confidence, string operationType)
    {
        Timestamp = DateTime.Now;
        Text = text;
        Confidence = confidence;
        OperationType = operationType;
    }

    public override string ToString()
    {
        if (OperationType == "STT")
        {
            return $"[{Timestamp:HH:mm:ss}] 🎙️ \"{Text}\" (Güven: %{(int)(Confidence * 100)})";
        }
        return $"[{Timestamp:HH:mm:ss}] 🔊 Seslendirildi: \"{Text}\"";
    }

    public string ToDetailedFileFormat()
    {
        return $"[{Timestamp:dd.MM.yyyy HH:mm:ss}] Tür: {OperationType} | İçerik: {Text} | Güven: %{(int)(Confidence * 100)}";
    }
}
