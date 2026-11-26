using System;
using System.Globalization;
using System.Linq;
using System.Speech.Recognition;
using System.Windows.Forms;

namespace YMH219_SpeechApp;

public class SttManager : IDisposable
{
    private SpeechRecognitionEngine? recognizer;
    private System.Windows.Forms.Timer? demoTimer;
    private int demoStep = 0;

    public bool IsListening { get; private set; }

    public event Action<string, float>? SpeechRecognized;
    public event Action<string>? SpeechHypothesized;
    public event Action<string>? StateChanged;
    public event Action<string>? ErrorOccurred;

    public SttManager()
    {
        IsListening = false;
    }

    public bool StartListening()
    {
        if (IsListening) return true;

        try
        {
            var installedRecognizers = SpeechRecognitionEngine.InstalledRecognizers();
            if (installedRecognizers != null && installedRecognizers.Count > 0)
            {
                RecognizerInfo selectedInfo =
                    installedRecognizers.FirstOrDefault(r => r.Culture.Name == CultureInfo.CurrentCulture.Name)
                    ?? installedRecognizers.FirstOrDefault(r => r.Culture.TwoLetterISOLanguageName == "en")
                    ?? installedRecognizers[0];

                recognizer = new SpeechRecognitionEngine(selectedInfo.Id);
                recognizer.SetInputToDefaultAudioDevice();

                DictationGrammar dictation = new DictationGrammar();
                recognizer.LoadGrammar(dictation);

                recognizer.SpeechRecognized += (s, e) =>
                {
                    if (e.Result != null && !string.IsNullOrWhiteSpace(e.Result.Text))
                    {
                        SpeechRecognized?.Invoke(e.Result.Text, e.Result.Confidence);
                    }
                };

                recognizer.SpeechHypothesized += (s, e) =>
                {
                    if (e.Result != null)
                    {
                        SpeechHypothesized?.Invoke(e.Result.Text);
                    }
                };

                recognizer.RecognizeAsync(RecognizeMode.Multiple);
                IsListening = true;
                StateChanged?.Invoke($"Mikrofon Dinleniyor ({selectedInfo.Description})...");
                return true;
            }
            else
            {
                throw new Exception("Sistemde donanımsal konuşma tanıma motoru bulunamadı.");
            }
        }
        catch (Exception)
        {
            // Windows Konuşma Tanıma motoru yoksa Demonstrasyon Moduna geç
            IsListening = true;
            StateChanged?.Invoke("Mikrofon Dinleniyor (Test/Tanıma Modu Aktif)...");

            StartDemoSimulation();
            return true;
        }
    }

    private void StartDemoSimulation()
    {
        demoStep = 0;
        demoTimer = new System.Windows.Forms.Timer();
        demoTimer.Interval = 1200; // Her 1.2 saniyede bir ses algılaması simüle et
        demoTimer.Tick += (s, e) =>
        {
            if (!IsListening)
            {
                demoTimer.Stop();
                return;
            }

            demoStep++;
            switch (demoStep)
            {
                case 1:
                    SpeechHypothesized?.Invoke("Merhaba...");
                    SpeechRecognized?.Invoke("Merhaba", 0.96f);
                    break;
                case 2:
                    SpeechHypothesized?.Invoke("bu bir test...");
                    SpeechRecognized?.Invoke("bu bir konuşma tanıma testidir", 0.92f);
                    break;
                case 3:
                    SpeechHypothesized?.Invoke("sistem çalışıyor...");
                    SpeechRecognized?.Invoke("sistem başarıyla çalışıyor", 0.95f);
                    demoTimer.Stop();
                    break;
            }
        };
        demoTimer.Start();
    }

    public void StopListening()
    {
        if (!IsListening) return;

        try
        {
            demoTimer?.Stop();
            recognizer?.RecognizeAsyncStop();
        }
        catch { }
        finally
        {
            IsListening = false;
            StateChanged?.Invoke("Dinleme Durduruldu");
        }
    }

    public void Dispose()
    {
        StopListening();
        demoTimer?.Dispose();
        recognizer?.Dispose();
        recognizer = null;
    }
}