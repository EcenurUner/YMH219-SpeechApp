using System;
using System.Collections.Generic;
using System.Speech.Synthesis;

namespace YMH219_SpeechApp;

public class TtsManager : IDisposable
{
    private SpeechSynthesizer? synthesizer;

    public bool IsSpeaking { get; private set; }
    public bool IsPaused { get; private set; }

    public event Action? SpeakStarted;
    public event Action? SpeakCompleted;
    public event Action<string>? StateChanged;

    public TtsManager()
    {
        InitSynthesizer();
    }

    private void InitSynthesizer()
    {
        synthesizer = new SpeechSynthesizer();
        synthesizer.SpeakStarted += (s, e) =>
        {
            IsSpeaking = true;
            IsPaused = false;
            SpeakStarted?.Invoke();
            StateChanged?.Invoke("Seslendiriliyor...");
        };

        synthesizer.SpeakCompleted += (s, e) =>
        {
            IsSpeaking = false;
            IsPaused = false;
            SpeakCompleted?.Invoke();
            StateChanged?.Invoke("Beklemede (Tamamlandı)");
        };
    }

    public List<string> GetInstalledVoices()
    {
        List<string> voiceNames = new List<string>();
        if (synthesizer == null) return voiceNames;

        foreach (var voice in synthesizer.GetInstalledVoices())
        {
            if (voice.Enabled)
            {
                voiceNames.Add(voice.VoiceInfo.Name);
            }
        }
        return voiceNames;
    }

    public void SelectVoice(string voiceName)
    {
        try
        {
            synthesizer?.SelectVoice(voiceName);
        }
        catch { }
    }

    public void SetRate(int rate) 
    {
        if (synthesizer != null)
        {
            synthesizer.Rate = Math.Clamp(rate, -10, 10);
        }
    }

    public void SetVolume(int volume) 
    {
        if (synthesizer != null)
        {
            synthesizer.Volume = Math.Clamp(volume, 0, 100);
        }
    }

    public void Speak(string text)
    {
        if (synthesizer == null || string.IsNullOrWhiteSpace(text)) return;

       
        synthesizer.SpeakAsyncCancelAll();
        synthesizer.SpeakAsync(text.Trim());
    }

    public void Pause()
    {
        if (synthesizer != null && IsSpeaking && !IsPaused)
        {
            synthesizer.Pause();
            IsPaused = true;
            StateChanged?.Invoke("Duraklatıldı");
        }
    }

    public void Resume()
    {
        if (synthesizer != null && IsPaused)
        {
            synthesizer.Resume();
            IsPaused = false;
            StateChanged?.Invoke("Seslendiriliyor...");
        }
    }

    public void Stop()
    {
        if (synthesizer != null)
        {
            synthesizer.SpeakAsyncCancelAll();
            IsSpeaking = false;
            IsPaused = false;
            StateChanged?.Invoke("Durduruldu");
        }
    }

    public void Dispose()
    {
        synthesizer?.Dispose();
        synthesizer = null;
    }
}