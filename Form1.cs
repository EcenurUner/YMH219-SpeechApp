using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace YMH219_SpeechApp;

public partial class Form1 : Form
{
    private TtsManager ttsManager;
    private SttManager sttManager;

    private TabControl tabMain;
    private TabPage tabTts;
    private TabPage tabStt;

    private RichTextBox rtbTtsInput;
    private ComboBox cmbVoices;
    private TrackBar trkRate;
    private TrackBar trkVolume;
    private Label lblRateVal;
    private Label lblVolumeVal;
    private Label lblTtsStatus;
    private Button btnSpeak;
    private Button btnPause;
    private Button btnResume;
    private Button btnStopTts;
    private Button btnClearTts;

    private RichTextBox rtbSttOutput;
    private ListBox lstSttHistory;
    private Label lblSttStatus;
    private Button btnStartListening;
    private Button btnStopListening;
    private Button btnClearStt;
    private Button btnSaveStt;

    public Form1()
    {
        InitializeComponent();
        this.Controls.Clear();

        ttsManager = new TtsManager();
        sttManager = new SttManager();

        InitializeCustomUI();
        BindTtsEvents();
        BindSttEvents();

        this.FormClosing += (s, e) =>
        {
            ttsManager.Dispose();
            sttManager.Dispose();
        };
    }

    private void InitializeCustomUI()
    {
        this.Text = "YMH219 - Speech-to-Text ve Text-to-Speech Uygulaması";
        this.Size = new Size(960, 680);
        this.MinimumSize = new Size(880, 600);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
        this.BackColor = Color.FromArgb(245, 247, 250);

        tabMain = new TabControl
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10f, FontStyle.Bold)
        };

        tabTts = new TabPage("🔊 Metinden Sese (Text-to-Speech)");
        tabStt = new TabPage("🎙️ Sesten Metne (Speech-to-Text)");

        SetupTtsTab();
        SetupSttTab();

        tabMain.TabPages.Add(tabTts);
        tabMain.TabPages.Add(tabStt);

        this.Controls.Add(tabMain);
    }

    private void SetupTtsTab()
    {
        tabTts.BackColor = Color.FromArgb(248, 250, 252);
        tabTts.Padding = new Padding(15);

        lblTtsStatus = new Label
        {
            Text = "● DURUM: Beklemede",
            Dock = DockStyle.Top,
            Height = 35,
            BackColor = Color.FromArgb(226, 232, 240),
            ForeColor = Color.FromArgb(51, 65, 85),
            Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(10, 0, 0, 0)
        };

        Label lblTtsHint = new Label
        {
            Text = "Seslendirilecek Metni Yazın:",
            Dock = DockStyle.Top,
            Height = 28,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 41, 59),
            TextAlign = ContentAlignment.BottomLeft
        };

        rtbTtsInput = new RichTextBox
        {
            Dock = DockStyle.Top,
            Height = 180,
            Font = new Font("Segoe UI", 11f),
            Text = "Merhaba! Bu bir Nesne Tabanlı Programlama konuşma sentezi ve tanıma testi uygulamasıdır. Yazılan metinler seslendirilebilir.",
            BackColor = Color.White
        };

        GroupBox grpSettings = new GroupBox
        {
            Text = "⚙️ Ses & Konuşma Ayarları",
            Dock = DockStyle.Top,
            Height = 115,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 41, 59),
            Padding = new Padding(10)
        };

        Label lblVoice = new Label { Text = "Sistem Sesi:", Location = new Point(15, 25), AutoSize = true };
        cmbVoices = new ComboBox { Location = new Point(100, 22), Width = 230, DropDownStyle = ComboBoxStyle.DropDownList };
        var voices = ttsManager.GetInstalledVoices();
        foreach (var v in voices) cmbVoices.Items.Add(v);
        if (cmbVoices.Items.Count > 0) cmbVoices.SelectedIndex = 0;
        cmbVoices.SelectedIndexChanged += (s, e) =>
        {
            if (cmbVoices.SelectedItem != null)
                ttsManager.SelectVoice(cmbVoices.SelectedItem.ToString()!);
        };

        Label lblRate = new Label { Text = "Konuşma Hızı:", Location = new Point(360, 25), AutoSize = true };
        trkRate = new TrackBar { Location = new Point(460, 20), Width = 150, Minimum = -10, Maximum = 10, Value = 0, TickFrequency = 2 };
        lblRateVal = new Label { Text = "Normal (0)", Location = new Point(620, 25), AutoSize = true };
        trkRate.Scroll += (s, e) =>
        {
            ttsManager.SetRate(trkRate.Value);
            lblRateVal.Text = trkRate.Value == 0 ? "Normal (0)" : (trkRate.Value > 0 ? $"+{trkRate.Value}" : $"{trkRate.Value}");
        };

        Label lblVol = new Label { Text = "Ses Düzeyi:", Location = new Point(360, 65), AutoSize = true };
        trkVolume = new TrackBar { Location = new Point(460, 60), Width = 150, Minimum = 0, Maximum = 100, Value = 100, TickFrequency = 10 };
        lblVolumeVal = new Label { Text = "%100", Location = new Point(620, 65), AutoSize = true };
        trkVolume.Scroll += (s, e) =>
        {
            ttsManager.SetVolume(trkVolume.Value);
            lblVolumeVal.Text = $"%{trkVolume.Value}";
        };

        grpSettings.Controls.AddRange(new Control[] { lblVoice, cmbVoices, lblRate, trkRate, lblRateVal, lblVol, trkVolume, lblVolumeVal });

        FlowLayoutPanel flowButtons = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 60,
            Padding = new Padding(0, 10, 0, 0)
        };

        btnSpeak = CreateButton("▶ Seslendir", Color.FromArgb(16, 185, 129), 120);
        btnSpeak.Click += (s, e) => ttsManager.Speak(rtbTtsInput.Text);

        btnPause = CreateButton("⏸ Duraklat", Color.FromArgb(245, 158, 11), 110);
        btnPause.Click += (s, e) => ttsManager.Pause();

        btnResume = CreateButton("▶ Devam Et", Color.FromArgb(59, 130, 246), 110);
        btnResume.Click += (s, e) => ttsManager.Resume();

        btnStopTts = CreateButton("⏹ Durdur", Color.FromArgb(239, 68, 68), 100);
        btnStopTts.Click += (s, e) => ttsManager.Stop();

        btnClearTts = CreateButton("🗑 Temizle", Color.FromArgb(100, 116, 139), 100);
        btnClearTts.Click += (s, e) => rtbTtsInput.Clear();

        flowButtons.Controls.AddRange(new Control[] { btnSpeak, btnPause, btnResume, btnStopTts, btnClearTts });

        tabTts.Controls.Add(flowButtons);
        tabTts.Controls.Add(grpSettings);
        tabTts.Controls.Add(rtbTtsInput);
        tabTts.Controls.Add(lblTtsHint);
        tabTts.Controls.Add(lblTtsStatus);
    }

    private void SetupSttTab()
    {
        tabStt.BackColor = Color.FromArgb(248, 250, 252);
        tabStt.Padding = new Padding(15);

        lblSttStatus = new Label
        {
            Text = "■ DURUM: Dinleme Kapalı",
            Dock = DockStyle.Top,
            Height = 35,
            BackColor = Color.FromArgb(254, 226, 226),
            ForeColor = Color.FromArgb(185, 28, 28),
            Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(10, 0, 0, 0)
        };

        FlowLayoutPanel flowSttButtons = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 55,
            Padding = new Padding(0, 10, 0, 0)
        };

        btnStartListening = CreateButton("🎙️ Dinlemeyi Başlat", Color.FromArgb(16, 185, 129), 160);
        btnStartListening.Click += (s, e) =>
        {
            bool ok = sttManager.StartListening();
            if (ok)
            {
                btnStartListening.Enabled = false;
                btnStopListening.Enabled = true;
            }
        };

        btnStopListening = CreateButton("⏹ Dinlemeyi Durdur", Color.FromArgb(239, 68, 68), 160);
        btnStopListening.Enabled = false;
        btnStopListening.Click += (s, e) =>
        {
            sttManager.StopListening();
            btnStartListening.Enabled = true;
            btnStopListening.Enabled = false;
        };

        btnClearStt = CreateButton("🗑 Temizle", Color.FromArgb(100, 116, 139), 100);
        btnClearStt.Click += (s, e) =>
        {
            rtbSttOutput.Clear();
            lstSttHistory.Items.Clear();
        };

        btnSaveStt = CreateButton("💾 Metni .TXT Olarak Kaydet", Color.FromArgb(37, 99, 235), 210);
        btnSaveStt.Click += (s, e) => SaveRecognizedTextAction();

        flowSttButtons.Controls.AddRange(new Control[] { btnStartListening, btnStopListening, btnClearStt, btnSaveStt });

        SplitContainer splitStt = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Horizontal,
            SplitterDistance = 210,
            BackColor = Color.FromArgb(226, 232, 240)
        };

        Panel pnlTopText = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
        Label lblOutTitle = new Label
        {
            Text = "📝 Algılanan Canlı Metin:",
            Dock = DockStyle.Top,
            Height = 28,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 41, 59),
            TextAlign = ContentAlignment.BottomLeft
        };
        rtbSttOutput = new RichTextBox
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 11.5f),
            BackColor = Color.White
        };
        pnlTopText.Controls.Add(rtbSttOutput);
        pnlTopText.Controls.Add(lblOutTitle);
        splitStt.Panel1.Controls.Add(pnlTopText);

        Panel pnlBottomHistory = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
        Label lblHistoryTitle = new Label
        {
            Text = "⏱️ Zaman Damgalı Konuşma Kayıtları (Bonus):",
            Dock = DockStyle.Top,
            Height = 28,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 41, 59),
            TextAlign = ContentAlignment.BottomLeft
        };
        lstSttHistory = new ListBox
        {
            Dock = DockStyle.Fill,
            Font = new Font("Consolas", 10f),
            BackColor = Color.FromArgb(15, 23, 42),
            ForeColor = Color.FromArgb(226, 232, 240),
            BorderStyle = BorderStyle.None,
            IntegralHeight = false
        };
        pnlBottomHistory.Controls.Add(lstSttHistory);
        pnlBottomHistory.Controls.Add(lblHistoryTitle);
        splitStt.Panel2.Controls.Add(pnlBottomHistory);

        tabStt.Controls.Add(splitStt);
        tabStt.Controls.Add(flowSttButtons);
        tabStt.Controls.Add(lblSttStatus);
    }

    private void BindTtsEvents()
    {
        ttsManager.StateChanged += state =>
        {
            this.BeginInvoke(() =>
            {
                lblTtsStatus.Text = $"● DURUM: {state}";
                if (state.Contains("Seslendiriliyor"))
                {
                    lblTtsStatus.BackColor = Color.FromArgb(209, 250, 229);
                    lblTtsStatus.ForeColor = Color.FromArgb(4, 120, 87);
                }
                else if (state.Contains("Duraklatıldı"))
                {
                    lblTtsStatus.BackColor = Color.FromArgb(254, 243, 199);
                    lblTtsStatus.ForeColor = Color.FromArgb(180, 83, 9);
                }
                else
                {
                    lblTtsStatus.BackColor = Color.FromArgb(226, 232, 240);
                    lblTtsStatus.ForeColor = Color.FromArgb(51, 65, 85);
                }
            });
        };
    }

    private void BindSttEvents()
    {
        sttManager.StateChanged += state =>
        {
            this.BeginInvoke(() =>
            {
                lblSttStatus.Text = $"● DURUM: {state}";
                if (state.Contains("Dinleniyor"))
                {
                    lblSttStatus.BackColor = Color.FromArgb(209, 250, 229);
                    lblSttStatus.ForeColor = Color.FromArgb(4, 120, 87);
                }
                else
                {
                    lblSttStatus.BackColor = Color.FromArgb(254, 226, 226);
                    lblSttStatus.ForeColor = Color.FromArgb(185, 28, 28);
                }
            });
        };

        sttManager.SpeechRecognized += (text, confidence) =>
        {
            this.BeginInvoke(() =>
            {
                rtbSttOutput.AppendText(text + " ");
                SpeechLogEntry entry = new SpeechLogEntry(text, confidence, "STT");
                lstSttHistory.Items.Add(entry.ToString());
                lstSttHistory.SelectedIndex = lstSttHistory.Items.Count - 1;
            });
        };

        sttManager.ErrorOccurred += err =>
        {
            this.BeginInvoke(() =>
            {
                MessageBox.Show(err, "Mikrofon / Konuşma Tanıma Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                btnStartListening.Enabled = true;
                btnStopListening.Enabled = false;
            });
        };
    }

    private void SaveRecognizedTextAction()
    {
        if (string.IsNullOrWhiteSpace(rtbSttOutput.Text))
        {
            MessageBox.Show("Kaydedilecek metin bulunamadı. Lütfen önce konuşarak metin oluşturun.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using (SaveFileDialog sfd = new SaveFileDialog())
        {
            sfd.Filter = "Metin Dosyaları (*.txt)|*.txt";
            sfd.FileName = $"SesTanimaMetni_{DateTime.Now:yyyyMMdd_HHmmss}.txt";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (StreamWriter sw = new StreamWriter(sfd.FileName, false, System.Text.Encoding.UTF8))
                    {
                        sw.WriteLine("==================================================");
                        sw.WriteLine("       YMH219 SES TANIMA METİN RAPORU            ");
                        sw.WriteLine($" Tarih: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
                        sw.WriteLine("==================================================");
                        sw.WriteLine();
                        sw.WriteLine("--- DÖNÜŞTÜRÜLEN METİN ---");
                        sw.WriteLine(rtbSttOutput.Text);
                        sw.WriteLine();
                        sw.WriteLine("--- ZAMAN DAMGALI LOGLAR ---");
                        foreach (var item in lstSttHistory.Items)
                        {
                            sw.WriteLine(item.ToString());
                        }
                    }
                    MessageBox.Show("Metin başarıyla kaydedildi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Kayıt hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }

    private Button CreateButton(string text, Color bg, int width = 100)
    {
        Button btn = new Button
        {
            Text = text,
            Size = new Size(width, 36),
            BackColor = bg,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 0, 10, 0),
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
        };
        btn.FlatAppearance.BorderSize = 0;
        return btn;
    }
}
