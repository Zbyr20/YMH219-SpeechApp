using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SpeechApp.Services;

namespace SpeechApp
{
    public partial class MainForm : Form
    {
        private TextToSpeechService _tts;
        private readonly List<ISpeechToTextService> _engines = new List<ISpeechToTextService>();
        private ISpeechToTextService _activeEngine;

        private int _highlightStart = -1;
        private int _highlightLength;

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            InitTextToSpeech();
            InitSpeechToText();
            UpdateActivity();
        }

        // ================================================================ TEXT-TO-SPEECH

        private void InitTextToSpeech()
        {
            try
            {
                _tts = new TextToSpeechService();
            }
            catch (SpeechServiceException ex)
            {
                grpTts.Enabled = false;
                SetTtsState("Metin okuma kullanılamıyor", Color.Firebrick);
                MessageBox.Show(ex.Message, "Text-to-Speech", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _tts.StateChanged += (s, state) => RunOnUi(() => OnTtsStateChanged(state));
            _tts.WordSpoken += (s, w) => RunOnUi(() => HighlightWord(w.Position, w.Length));
            _tts.SpeakCompleted += (s, cancelled) => RunOnUi(() => OnSpeakCompleted(cancelled));

            IList<VoiceItem> voices = _tts.GetVoices();
            cmbVoice.Items.Clear();
            foreach (VoiceItem v in voices) cmbVoice.Items.Add(v);

            if (voices.Count == 0)
            {
                SetTtsState("Yüklü ses bulunamadı", Color.Firebrick);
                btnSpeak.Enabled = false;
                return;
            }

            // Türkçe ses varsa onu, yoksa sistemin varsayılan sesini seç
            VoiceItem preferred = voices.FirstOrDefault(v => v.Culture.StartsWith("tr", StringComparison.OrdinalIgnoreCase))
                                  ?? voices.FirstOrDefault(v => v.Name == _tts.CurrentVoice)
                                  ?? voices[0];
            cmbVoice.SelectedItem = preferred;

            trkRate.Value = _tts.Rate;
            trkVolume.Value = _tts.Volume;
            UpdateTrackLabels();
            OnTtsStateChanged(TtsState.Ready);
        }

        private void BtnSpeak_Click(object sender, EventArgs e)
        {
            if (_tts == null) return;
            if (string.IsNullOrWhiteSpace(rtbTts.Text))
            {
                MessageBox.Show("Okunacak bir metin yazın.", "Text-to-Speech", MessageBoxButtons.OK, MessageBoxIcon.Information);
                rtbTts.Focus();
                return;
            }

            try
            {
                ClearHighlight();
                rtbTts.ReadOnly = true;   // okunurken metin değişirse vurgulama kayar
                _tts.Speak(rtbTts.Text);
            }
            catch (SpeechServiceException ex)
            {
                rtbTts.ReadOnly = false;
                ShowError(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                rtbTts.ReadOnly = false;
                ShowError("Metin okunamadı: " + ex.Message);
            }
        }

        private void BtnPause_Click(object sender, EventArgs e)
        {
            if (_tts == null) return;
            if (_tts.State == TtsState.Speaking) _tts.Pause();
            else if (_tts.State == TtsState.Paused) _tts.Resume();
        }

        private void BtnStopTts_Click(object sender, EventArgs e)
        {
            if (_tts != null) _tts.Stop();
        }

        private void BtnClearTts_Click(object sender, EventArgs e)
        {
            if (_tts != null) _tts.Stop();
            ClearHighlight();
            rtbTts.ReadOnly = false;
            rtbTts.Clear();
            rtbTts.Focus();
        }

        private void BtnOpenTxt_Click(object sender, EventArgs e)
        {
            if (openFileDialog.ShowDialog(this) != DialogResult.OK) return;
            try
            {
                // Eskiden: File.ReadAllText(..., Encoding.UTF8) → ANSI (Windows-1254) kaydedilmiş
                // Türkçe dosyalarda ç/ğ/ı/ş/ü/ö/İ harfleri '�' oluyordu.
                string encodingName;
                string text = TextFileDecoder.ReadFile(openFileDialog.FileName, out encodingName);
                rtbTts.ReadOnly = false;
                rtbTts.Text = text;
                lblActivity.Text = "Dosya açıldı (" + encodingName + "): " + Path.GetFileName(openFileDialog.FileName);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is SpeechServiceException)
            {
                ShowError("Dosya okunamadı: " + ex.Message);
            }
        }

        private void BtnSaveWav_Click(object sender, EventArgs e)
        {
            if (_tts == null || string.IsNullOrWhiteSpace(rtbTts.Text)) return;

            saveWavDialog.FileName = "okuma-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".wav";
            if (saveWavDialog.ShowDialog(this) != DialogResult.OK) return;

            Cursor = Cursors.WaitCursor;
            try
            {
                _tts.SaveToWave(rtbTts.Text, saveWavDialog.FileName);
                lblActivity.Text = "Ses dosyası kaydedildi: " + saveWavDialog.FileName;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is SpeechServiceException)
            {
                ShowError("Ses dosyası kaydedilemedi: " + ex.Message);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void CmbVoice_SelectedIndexChanged(object sender, EventArgs e)
        {
            var voice = cmbVoice.SelectedItem as VoiceItem;
            if (_tts == null || voice == null) return;
            try
            {
                _tts.SelectVoice(voice.Name);
            }
            catch (SpeechServiceException ex)
            {
                ShowError(ex.Message);
            }
        }

        private void TrkRate_Scroll(object sender, EventArgs e)
        {
            if (_tts != null) _tts.Rate = trkRate.Value;
            UpdateTrackLabels();
        }

        private void TrkVolume_Scroll(object sender, EventArgs e)
        {
            if (_tts != null) _tts.Volume = trkVolume.Value;
            UpdateTrackLabels();
        }

        private void UpdateTrackLabels()
        {
            lblRateValue.Text = trkRate.Value.ToString("+0;-0;0");
            lblVolumeValue.Text = "%" + trkVolume.Value;
        }

        private void OnTtsStateChanged(TtsState state)
        {
            switch (state)
            {
                case TtsState.Speaking:
                    SetTtsState("▶  OKUNUYOR", Color.SeaGreen);
                    btnPause.Text = "⏸ Duraklat";
                    break;
                case TtsState.Paused:
                    SetTtsState("⏸  DURAKLATILDI", Color.DarkOrange);
                    btnPause.Text = "▶ Devam";
                    break;
                default:
                    SetTtsState("Hazır", Color.DimGray);
                    btnPause.Text = "⏸ Duraklat";
                    break;
            }
            // Okurken "Oku"ya tekrar basılırsa önceki okumanın gecikmeli SpeakCompleted olayı
            // yeni okuma başladıktan sonra gelip metni düzenlenebilir yapıyor ve vurguyu siliyordu.
            btnSpeak.Enabled = state == TtsState.Ready && cmbVoice.Items.Count > 0;
            btnPause.Enabled = state != TtsState.Ready;
            btnStopTts.Enabled = state != TtsState.Ready;
            cmbVoice.Enabled = state == TtsState.Ready;
            btnSaveWav.Enabled = state == TtsState.Ready;
            UpdateActivity();
        }

        private void OnSpeakCompleted(bool cancelled)
        {
            ClearHighlight();
            rtbTts.ReadOnly = false;
            ResetTextBackground();
            lblActivity.Text = cancelled ? "Okuma durduruldu." : "Okuma tamamlandı.";
        }

        private void HighlightWord(int position, int length)
        {
            if (position < 0 || position + length > rtbTts.TextLength) return;
            ClearHighlight();
            rtbTts.Select(position, length);
            rtbTts.SelectionBackColor = Color.Gold;
            rtbTts.Select(position + length, 0);
            _highlightStart = position;
            _highlightLength = length;
        }

        private void ClearHighlight()
        {
            if (_highlightStart < 0) return;
            if (_highlightStart + _highlightLength <= rtbTts.TextLength)
            {
                rtbTts.Select(_highlightStart, _highlightLength);
                // Not: ReadOnly iken BackColor gri olur; bu yüzden sabit "pencere" rengini kullanıyoruz.
                rtbTts.SelectionBackColor = SystemColors.Window;
                rtbTts.Select(rtbTts.TextLength, 0);
            }
            _highlightStart = -1;
        }

        /// <summary>Tüm metnin arka planını beyaza döndürür (kalmış vurguları temizler).</summary>
        private void ResetTextBackground()
        {
            int caret = rtbTts.SelectionStart;
            rtbTts.SelectAll();
            rtbTts.SelectionBackColor = SystemColors.Window;
            rtbTts.Select(caret, 0);
        }

        private void SetTtsState(string text, Color color)
        {
            lblTtsState.Text = text;
            lblTtsState.BackColor = color;
        }

        // ================================================================ SPEECH-TO-TEXT

        private void InitSpeechToText()
        {
            _engines.Add(new WindowsSpeechRecognitionService());
            _engines.Add(new SystemSpeechRecognitionService());

            foreach (ISpeechToTextService engine in _engines)
            {
                engine.TextRecognized += (s, r) => RunOnUi(() => OnTextRecognized(r));
                engine.HypothesisChanged += (s, h) => RunOnUi(() => lblHypothesis.Text = "… " + h);
                engine.ListeningStopped += (s, reason) => RunOnUi(() => OnListeningStopped(reason));
                engine.AudioLevelChanged += (s, level) => RunOnUi(() => prgLevel.Value = Math.Max(0, Math.Min(100, level)));
                cmbEngine.Items.Add(engine.DisplayName);
            }
            cmbEngine.SelectedIndex = 0;   // -> CmbEngine_SelectedIndexChanged dilleri doldurur
        }

        private void CmbEngine_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbEngine.SelectedIndex < 0) return;
            ISpeechToTextService engine = _engines[cmbEngine.SelectedIndex];

            cmbLanguage.Items.Clear();
            IList<string> langs = engine.GetLanguages();
            foreach (string l in langs) cmbLanguage.Items.Add(l);

            if (langs.Count == 0)
            {
                SetSttState("Bu motor için yüklü dil bulunamadı", Color.Firebrick);
                btnListen.Enabled = false;
                return;
            }

            int tr = langs.ToList().FindIndex(l => l.StartsWith("tr", StringComparison.OrdinalIgnoreCase));
            cmbLanguage.SelectedIndex = tr >= 0 ? tr : 0;
            btnListen.Enabled = true;
            SetSttState("Hazır", Color.DimGray);
        }

        private async void BtnListen_Click(object sender, EventArgs e)
        {
            if (cmbEngine.SelectedIndex < 0 || cmbLanguage.SelectedItem == null) return;

            ISpeechToTextService engine = _engines[cmbEngine.SelectedIndex];
            string lang = (string)cmbLanguage.SelectedItem;

            btnListen.Enabled = false;
            cmbEngine.Enabled = cmbLanguage.Enabled = false;
            SetSttState("Mikrofon açılıyor...", Color.DarkOrange);

            try
            {
                await engine.StartAsync(lang);
                _activeEngine = engine;
                SetSttState("🎤  DİNLENİYOR (" + lang + ")", Color.SeaGreen);
                btnStopListen.Enabled = true;
            }
            catch (SpeechServiceException ex)
            {
                SetSttState("Dinleme başlatılamadı", Color.Firebrick);
                ResetSttButtons();
                MessageBox.Show(ex.Message, "Speech-to-Text", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            UpdateActivity();
        }

        private async void BtnStopListen_Click(object sender, EventArgs e)
        {
            if (_activeEngine == null) return;
            btnStopListen.Enabled = false;
            SetSttState("Durduruluyor...", Color.DarkOrange);
            await _activeEngine.StopAsync();
        }

        private void OnTextRecognized(RecognitionResultInfo result)
        {
            lblHypothesis.Text = "";
            if (rtbStt.TextLength > 0 && !rtbStt.Text.EndsWith(" ")) rtbStt.AppendText(" ");
            rtbStt.AppendText(result.Text);
            rtbStt.ScrollToCaret();

            lstResults.Items.Add(result);
            lstResults.TopIndex = lstResults.Items.Count - 1;
        }

        private void OnListeningStopped(string reason)
        {
            _activeEngine = null;
            prgLevel.Value = 0;
            lblHypothesis.Text = "";
            SetSttState(reason, Color.DimGray);
            ResetSttButtons();
            UpdateActivity();
        }

        private void ResetSttButtons()
        {
            btnListen.Enabled = cmbLanguage.Items.Count > 0;
            btnStopListen.Enabled = false;
            cmbEngine.Enabled = cmbLanguage.Enabled = true;
        }

        private void BtnClearStt_Click(object sender, EventArgs e)
        {
            rtbStt.Clear();
            lstResults.Items.Clear();
            lblHypothesis.Text = "";
        }

        private void BtnSaveStt_Click(object sender, EventArgs e)
        {
            if (rtbStt.TextLength == 0)
            {
                MessageBox.Show("Kaydedilecek metin yok.", "Kaydet", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            saveTxtDialog.FileName = "konusma-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".txt";
            if (saveTxtDialog.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                var sb = new StringBuilder();
                sb.AppendLine(rtbStt.Text);
                sb.AppendLine();
                sb.AppendLine("--- Zaman damgalı sonuçlar ---");
                foreach (object item in lstResults.Items) sb.AppendLine(item.ToString());
                File.WriteAllText(saveTxtDialog.FileName, sb.ToString(), new UTF8Encoding(true));
                lblActivity.Text = "Metin kaydedildi: " + saveTxtDialog.FileName;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                ShowError("Dosya kaydedilemedi: " + ex.Message);
            }
        }

        private void BtnCopyToTts_Click(object sender, EventArgs e)
        {
            if (rtbStt.TextLength == 0) return;
            rtbTts.ReadOnly = false;
            rtbTts.Text = rtbStt.Text;
        }

        private void SetSttState(string text, Color color)
        {
            lblSttState.Text = text;
            lblSttState.BackColor = color;
        }

        // ================================================================ ortak

        private void UpdateActivity()
        {
            bool speaking = _tts != null && _tts.State != TtsState.Ready;
            bool listening = _activeEngine != null && _activeEngine.IsListening;

            string text;
            if (speaking && listening) text = "Aktif işlem: Metin okuma + Konuşma tanıma";
            else if (speaking) text = "Aktif işlem: Metin okuma (Text-to-Speech)";
            else if (listening) text = "Aktif işlem: Konuşma tanıma (Speech-to-Text)";
            else text = "Aktif işlem: yok";
            lblActive.Text = text;
        }

        private void ShowError(string message)
        {
            MessageBox.Show(message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void RunOnUi(Action action)
        {
            if (IsDisposed || Disposing) return;
            if (InvokeRequired) BeginInvoke(action);
            else action();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            foreach (ISpeechToTextService engine in _engines) engine.Dispose();
            if (_tts != null) _tts.Dispose();
        }
    }
}
