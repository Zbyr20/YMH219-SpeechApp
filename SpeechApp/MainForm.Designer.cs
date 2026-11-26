namespace SpeechApp
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.grpTts = new System.Windows.Forms.GroupBox();
            this.lblTtsText = new System.Windows.Forms.Label();
            this.rtbTts = new System.Windows.Forms.RichTextBox();
            this.lblVoice = new System.Windows.Forms.Label();
            this.cmbVoice = new System.Windows.Forms.ComboBox();
            this.lblRate = new System.Windows.Forms.Label();
            this.trkRate = new System.Windows.Forms.TrackBar();
            this.lblRateValue = new System.Windows.Forms.Label();
            this.lblVolume = new System.Windows.Forms.Label();
            this.trkVolume = new System.Windows.Forms.TrackBar();
            this.lblVolumeValue = new System.Windows.Forms.Label();
            this.btnSpeak = new System.Windows.Forms.Button();
            this.btnPause = new System.Windows.Forms.Button();
            this.btnStopTts = new System.Windows.Forms.Button();
            this.btnClearTts = new System.Windows.Forms.Button();
            this.btnOpenTxt = new System.Windows.Forms.Button();
            this.btnSaveWav = new System.Windows.Forms.Button();
            this.lblTtsState = new System.Windows.Forms.Label();
            this.grpStt = new System.Windows.Forms.GroupBox();
            this.lblEngine = new System.Windows.Forms.Label();
            this.cmbEngine = new System.Windows.Forms.ComboBox();
            this.lblLanguage = new System.Windows.Forms.Label();
            this.cmbLanguage = new System.Windows.Forms.ComboBox();
            this.btnListen = new System.Windows.Forms.Button();
            this.btnStopListen = new System.Windows.Forms.Button();
            this.btnClearStt = new System.Windows.Forms.Button();
            this.prgLevel = new System.Windows.Forms.ProgressBar();
            this.lblSttState = new System.Windows.Forms.Label();
            this.lblHypothesis = new System.Windows.Forms.Label();
            this.rtbStt = new System.Windows.Forms.RichTextBox();
            this.lblResults = new System.Windows.Forms.Label();
            this.lstResults = new System.Windows.Forms.ListBox();
            this.btnSaveStt = new System.Windows.Forms.Button();
            this.btnCopyToTts = new System.Windows.Forms.Button();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblActive = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblActivity = new System.Windows.Forms.ToolStripStatusLabel();
            this.openFileDialog = new System.Windows.Forms.OpenFileDialog();
            this.saveWavDialog = new System.Windows.Forms.SaveFileDialog();
            this.saveTxtDialog = new System.Windows.Forms.SaveFileDialog();
            this.grpTts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trkRate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trkVolume)).BeginInit();
            this.grpStt.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            //
            // grpTts
            //
            this.grpTts.Controls.Add(this.lblTtsText);
            this.grpTts.Controls.Add(this.rtbTts);
            this.grpTts.Controls.Add(this.lblVoice);
            this.grpTts.Controls.Add(this.cmbVoice);
            this.grpTts.Controls.Add(this.lblRate);
            this.grpTts.Controls.Add(this.trkRate);
            this.grpTts.Controls.Add(this.lblRateValue);
            this.grpTts.Controls.Add(this.lblVolume);
            this.grpTts.Controls.Add(this.trkVolume);
            this.grpTts.Controls.Add(this.lblVolumeValue);
            this.grpTts.Controls.Add(this.btnSpeak);
            this.grpTts.Controls.Add(this.btnPause);
            this.grpTts.Controls.Add(this.btnStopTts);
            this.grpTts.Controls.Add(this.btnClearTts);
            this.grpTts.Controls.Add(this.btnOpenTxt);
            this.grpTts.Controls.Add(this.btnSaveWav);
            this.grpTts.Controls.Add(this.lblTtsState);
            this.grpTts.Location = new System.Drawing.Point(12, 12);
            this.grpTts.Name = "grpTts";
            this.grpTts.Size = new System.Drawing.Size(480, 545);
            this.grpTts.TabIndex = 0;
            this.grpTts.TabStop = false;
            this.grpTts.Text = "Text-to-Speech (Metni Sesli Oku)";
            //
            // lblTtsText
            //
            this.lblTtsText.AutoSize = true;
            this.lblTtsText.Location = new System.Drawing.Point(12, 22);
            this.lblTtsText.Name = "lblTtsText";
            this.lblTtsText.Size = new System.Drawing.Size(120, 15);
            this.lblTtsText.TabIndex = 0;
            this.lblTtsText.Text = "Okunacak metin:";
            //
            // rtbTts
            //
            this.rtbTts.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.rtbTts.HideSelection = false;
            this.rtbTts.Location = new System.Drawing.Point(12, 40);
            this.rtbTts.Name = "rtbTts";
            this.rtbTts.Size = new System.Drawing.Size(456, 230);
            this.rtbTts.TabIndex = 1;
            this.rtbTts.Text = "Merhaba! Bu uygulama Nesne Tabanlı Programlama dersi için hazırlandı.";
            //
            // lblVoice
            //
            this.lblVoice.AutoSize = true;
            this.lblVoice.Location = new System.Drawing.Point(12, 284);
            this.lblVoice.Name = "lblVoice";
            this.lblVoice.Size = new System.Drawing.Size(28, 15);
            this.lblVoice.TabIndex = 2;
            this.lblVoice.Text = "Ses:";
            //
            // cmbVoice
            //
            this.cmbVoice.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVoice.Location = new System.Drawing.Point(70, 281);
            this.cmbVoice.Name = "cmbVoice";
            this.cmbVoice.Size = new System.Drawing.Size(398, 23);
            this.cmbVoice.TabIndex = 3;
            this.cmbVoice.SelectedIndexChanged += new System.EventHandler(this.CmbVoice_SelectedIndexChanged);
            //
            // lblRate
            //
            this.lblRate.AutoSize = true;
            this.lblRate.Location = new System.Drawing.Point(12, 322);
            this.lblRate.Name = "lblRate";
            this.lblRate.Size = new System.Drawing.Size(27, 15);
            this.lblRate.TabIndex = 4;
            this.lblRate.Text = "Hız:";
            //
            // trkRate
            //
            this.trkRate.Location = new System.Drawing.Point(70, 314);
            this.trkRate.Maximum = 10;
            this.trkRate.Minimum = -10;
            this.trkRate.Name = "trkRate";
            this.trkRate.Size = new System.Drawing.Size(330, 45);
            this.trkRate.TabIndex = 5;
            this.trkRate.Scroll += new System.EventHandler(this.TrkRate_Scroll);
            //
            // lblRateValue
            //
            this.lblRateValue.AutoSize = true;
            this.lblRateValue.Location = new System.Drawing.Point(410, 322);
            this.lblRateValue.Name = "lblRateValue";
            this.lblRateValue.Size = new System.Drawing.Size(13, 15);
            this.lblRateValue.TabIndex = 6;
            this.lblRateValue.Text = "0";
            //
            // lblVolume
            //
            this.lblVolume.AutoSize = true;
            this.lblVolume.Location = new System.Drawing.Point(12, 366);
            this.lblVolume.Name = "lblVolume";
            this.lblVolume.Size = new System.Drawing.Size(55, 15);
            this.lblVolume.TabIndex = 7;
            this.lblVolume.Text = "Ses düz.:";
            //
            // trkVolume
            //
            this.trkVolume.LargeChange = 10;
            this.trkVolume.Location = new System.Drawing.Point(70, 358);
            this.trkVolume.Maximum = 100;
            this.trkVolume.Name = "trkVolume";
            this.trkVolume.Size = new System.Drawing.Size(330, 45);
            this.trkVolume.SmallChange = 5;
            this.trkVolume.TabIndex = 8;
            this.trkVolume.TickFrequency = 10;
            this.trkVolume.Value = 100;
            this.trkVolume.Scroll += new System.EventHandler(this.TrkVolume_Scroll);
            //
            // lblVolumeValue
            //
            this.lblVolumeValue.AutoSize = true;
            this.lblVolumeValue.Location = new System.Drawing.Point(410, 366);
            this.lblVolumeValue.Name = "lblVolumeValue";
            this.lblVolumeValue.Size = new System.Drawing.Size(35, 15);
            this.lblVolumeValue.TabIndex = 9;
            this.lblVolumeValue.Text = "%100";
            //
            // btnSpeak
            //
            this.btnSpeak.Location = new System.Drawing.Point(12, 408);
            this.btnSpeak.Name = "btnSpeak";
            this.btnSpeak.Size = new System.Drawing.Size(105, 34);
            this.btnSpeak.TabIndex = 10;
            this.btnSpeak.Text = "▶ Oku";
            this.btnSpeak.UseVisualStyleBackColor = true;
            this.btnSpeak.Click += new System.EventHandler(this.BtnSpeak_Click);
            //
            // btnPause
            //
            this.btnPause.Location = new System.Drawing.Point(125, 408);
            this.btnPause.Name = "btnPause";
            this.btnPause.Size = new System.Drawing.Size(110, 34);
            this.btnPause.TabIndex = 11;
            this.btnPause.Text = "⏸ Duraklat";
            this.btnPause.UseVisualStyleBackColor = true;
            this.btnPause.Click += new System.EventHandler(this.BtnPause_Click);
            //
            // btnStopTts
            //
            this.btnStopTts.Location = new System.Drawing.Point(243, 408);
            this.btnStopTts.Name = "btnStopTts";
            this.btnStopTts.Size = new System.Drawing.Size(105, 34);
            this.btnStopTts.TabIndex = 12;
            this.btnStopTts.Text = "■ Durdur";
            this.btnStopTts.UseVisualStyleBackColor = true;
            this.btnStopTts.Click += new System.EventHandler(this.BtnStopTts_Click);
            //
            // btnClearTts
            //
            this.btnClearTts.Location = new System.Drawing.Point(356, 408);
            this.btnClearTts.Name = "btnClearTts";
            this.btnClearTts.Size = new System.Drawing.Size(112, 34);
            this.btnClearTts.TabIndex = 13;
            this.btnClearTts.Text = "Temizle";
            this.btnClearTts.UseVisualStyleBackColor = true;
            this.btnClearTts.Click += new System.EventHandler(this.BtnClearTts_Click);
            //
            // btnOpenTxt
            //
            this.btnOpenTxt.Location = new System.Drawing.Point(12, 450);
            this.btnOpenTxt.Name = "btnOpenTxt";
            this.btnOpenTxt.Size = new System.Drawing.Size(222, 30);
            this.btnOpenTxt.TabIndex = 14;
            this.btnOpenTxt.Text = "Metin Dosyası Aç (.txt)";
            this.btnOpenTxt.UseVisualStyleBackColor = true;
            this.btnOpenTxt.Click += new System.EventHandler(this.BtnOpenTxt_Click);
            //
            // btnSaveWav
            //
            this.btnSaveWav.Location = new System.Drawing.Point(246, 450);
            this.btnSaveWav.Name = "btnSaveWav";
            this.btnSaveWav.Size = new System.Drawing.Size(222, 30);
            this.btnSaveWav.TabIndex = 15;
            this.btnSaveWav.Text = "Sesi .wav Olarak Kaydet";
            this.btnSaveWav.UseVisualStyleBackColor = true;
            this.btnSaveWav.Click += new System.EventHandler(this.BtnSaveWav_Click);
            //
            // lblTtsState
            //
            this.lblTtsState.BackColor = System.Drawing.Color.DimGray;
            this.lblTtsState.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTtsState.ForeColor = System.Drawing.Color.White;
            this.lblTtsState.Location = new System.Drawing.Point(12, 496);
            this.lblTtsState.Name = "lblTtsState";
            this.lblTtsState.Size = new System.Drawing.Size(456, 34);
            this.lblTtsState.TabIndex = 16;
            this.lblTtsState.Text = "Hazır";
            this.lblTtsState.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // grpStt
            //
            this.grpStt.Controls.Add(this.lblEngine);
            this.grpStt.Controls.Add(this.cmbEngine);
            this.grpStt.Controls.Add(this.lblLanguage);
            this.grpStt.Controls.Add(this.cmbLanguage);
            this.grpStt.Controls.Add(this.btnListen);
            this.grpStt.Controls.Add(this.btnStopListen);
            this.grpStt.Controls.Add(this.btnClearStt);
            this.grpStt.Controls.Add(this.prgLevel);
            this.grpStt.Controls.Add(this.lblSttState);
            this.grpStt.Controls.Add(this.lblHypothesis);
            this.grpStt.Controls.Add(this.rtbStt);
            this.grpStt.Controls.Add(this.lblResults);
            this.grpStt.Controls.Add(this.lstResults);
            this.grpStt.Controls.Add(this.btnSaveStt);
            this.grpStt.Controls.Add(this.btnCopyToTts);
            this.grpStt.Location = new System.Drawing.Point(504, 12);
            this.grpStt.Name = "grpStt";
            this.grpStt.Size = new System.Drawing.Size(484, 545);
            this.grpStt.TabIndex = 1;
            this.grpStt.TabStop = false;
            this.grpStt.Text = "Speech-to-Text (Konuşmayı Metne Çevir)";
            //
            // lblEngine
            //
            this.lblEngine.AutoSize = true;
            this.lblEngine.Location = new System.Drawing.Point(12, 28);
            this.lblEngine.Name = "lblEngine";
            this.lblEngine.Size = new System.Drawing.Size(42, 15);
            this.lblEngine.TabIndex = 0;
            this.lblEngine.Text = "Motor:";
            //
            // cmbEngine
            //
            this.cmbEngine.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEngine.Location = new System.Drawing.Point(80, 25);
            this.cmbEngine.Name = "cmbEngine";
            this.cmbEngine.Size = new System.Drawing.Size(390, 23);
            this.cmbEngine.TabIndex = 1;
            this.cmbEngine.SelectedIndexChanged += new System.EventHandler(this.CmbEngine_SelectedIndexChanged);
            //
            // lblLanguage
            //
            this.lblLanguage.AutoSize = true;
            this.lblLanguage.Location = new System.Drawing.Point(12, 62);
            this.lblLanguage.Name = "lblLanguage";
            this.lblLanguage.Size = new System.Drawing.Size(24, 15);
            this.lblLanguage.TabIndex = 2;
            this.lblLanguage.Text = "Dil:";
            //
            // cmbLanguage
            //
            this.cmbLanguage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLanguage.Location = new System.Drawing.Point(80, 59);
            this.cmbLanguage.Name = "cmbLanguage";
            this.cmbLanguage.Size = new System.Drawing.Size(190, 23);
            this.cmbLanguage.TabIndex = 3;
            //
            // btnListen
            //
            this.btnListen.Location = new System.Drawing.Point(12, 95);
            this.btnListen.Name = "btnListen";
            this.btnListen.Size = new System.Drawing.Size(150, 34);
            this.btnListen.TabIndex = 4;
            this.btnListen.Text = "🎤 Dinlemeyi Başlat";
            this.btnListen.UseVisualStyleBackColor = true;
            this.btnListen.Click += new System.EventHandler(this.BtnListen_Click);
            //
            // btnStopListen
            //
            this.btnStopListen.Enabled = false;
            this.btnStopListen.Location = new System.Drawing.Point(170, 95);
            this.btnStopListen.Name = "btnStopListen";
            this.btnStopListen.Size = new System.Drawing.Size(140, 34);
            this.btnStopListen.TabIndex = 5;
            this.btnStopListen.Text = "■ Durdur";
            this.btnStopListen.UseVisualStyleBackColor = true;
            this.btnStopListen.Click += new System.EventHandler(this.BtnStopListen_Click);
            //
            // btnClearStt
            //
            this.btnClearStt.Location = new System.Drawing.Point(318, 95);
            this.btnClearStt.Name = "btnClearStt";
            this.btnClearStt.Size = new System.Drawing.Size(152, 34);
            this.btnClearStt.TabIndex = 6;
            this.btnClearStt.Text = "Temizle";
            this.btnClearStt.UseVisualStyleBackColor = true;
            this.btnClearStt.Click += new System.EventHandler(this.BtnClearStt_Click);
            //
            // prgLevel
            //
            this.prgLevel.Location = new System.Drawing.Point(12, 138);
            this.prgLevel.Name = "prgLevel";
            this.prgLevel.Size = new System.Drawing.Size(458, 10);
            this.prgLevel.TabIndex = 7;
            //
            // lblSttState
            //
            this.lblSttState.BackColor = System.Drawing.Color.DimGray;
            this.lblSttState.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblSttState.ForeColor = System.Drawing.Color.White;
            this.lblSttState.Location = new System.Drawing.Point(12, 155);
            this.lblSttState.Name = "lblSttState";
            this.lblSttState.Size = new System.Drawing.Size(458, 32);
            this.lblSttState.TabIndex = 8;
            this.lblSttState.Text = "Hazır";
            this.lblSttState.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblHypothesis
            //
            this.lblHypothesis.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblHypothesis.ForeColor = System.Drawing.Color.Gray;
            this.lblHypothesis.Location = new System.Drawing.Point(12, 192);
            this.lblHypothesis.Name = "lblHypothesis";
            this.lblHypothesis.Size = new System.Drawing.Size(458, 34);
            this.lblHypothesis.TabIndex = 9;
            //
            // rtbStt
            //
            this.rtbStt.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.rtbStt.Location = new System.Drawing.Point(12, 230);
            this.rtbStt.Name = "rtbStt";
            this.rtbStt.Size = new System.Drawing.Size(458, 150);
            this.rtbStt.TabIndex = 10;
            this.rtbStt.Text = "";
            //
            // lblResults
            //
            this.lblResults.AutoSize = true;
            this.lblResults.Location = new System.Drawing.Point(12, 386);
            this.lblResults.Name = "lblResults";
            this.lblResults.Size = new System.Drawing.Size(200, 15);
            this.lblResults.TabIndex = 11;
            this.lblResults.Text = "Zaman damgalı sonuçlar (güven %):";
            //
            // lstResults
            //
            this.lstResults.HorizontalScrollbar = true;
            this.lstResults.IntegralHeight = false;
            this.lstResults.ItemHeight = 15;
            this.lstResults.Location = new System.Drawing.Point(12, 405);
            this.lstResults.Name = "lstResults";
            this.lstResults.Size = new System.Drawing.Size(458, 88);
            this.lstResults.TabIndex = 12;
            //
            // btnSaveStt
            //
            this.btnSaveStt.Location = new System.Drawing.Point(12, 500);
            this.btnSaveStt.Name = "btnSaveStt";
            this.btnSaveStt.Size = new System.Drawing.Size(225, 30);
            this.btnSaveStt.TabIndex = 13;
            this.btnSaveStt.Text = "Metni .txt Olarak Kaydet";
            this.btnSaveStt.UseVisualStyleBackColor = true;
            this.btnSaveStt.Click += new System.EventHandler(this.BtnSaveStt_Click);
            //
            // btnCopyToTts
            //
            this.btnCopyToTts.Location = new System.Drawing.Point(245, 500);
            this.btnCopyToTts.Name = "btnCopyToTts";
            this.btnCopyToTts.Size = new System.Drawing.Size(225, 30);
            this.btnCopyToTts.TabIndex = 14;
            this.btnCopyToTts.Text = "← Okuma Alanına Aktar";
            this.btnCopyToTts.UseVisualStyleBackColor = true;
            this.btnCopyToTts.Click += new System.EventHandler(this.BtnCopyToTts_Click);
            //
            // statusStrip
            //
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblActive,
            this.lblActivity});
            this.statusStrip.Location = new System.Drawing.Point(0, 568);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(1000, 22);
            this.statusStrip.SizingGrip = false;
            this.statusStrip.TabIndex = 2;
            //
            // lblActive
            //
            this.lblActive.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Right;
            this.lblActive.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblActive.Name = "lblActive";
            this.lblActive.Size = new System.Drawing.Size(110, 17);
            this.lblActive.Text = "Aktif işlem: yok";
            //
            // lblActivity
            //
            this.lblActivity.Name = "lblActivity";
            this.lblActivity.Size = new System.Drawing.Size(40, 17);
            this.lblActivity.Text = "Hazır";
            //
            // openFileDialog
            //
            this.openFileDialog.Filter = "Metin dosyası (*.txt)|*.txt";
            this.openFileDialog.Title = "Okunacak metni seçin";
            //
            // saveWavDialog
            //
            this.saveWavDialog.DefaultExt = "wav";
            this.saveWavDialog.Filter = "WAV ses dosyası (*.wav)|*.wav";
            //
            // saveTxtDialog
            //
            this.saveTxtDialog.DefaultExt = "txt";
            this.saveTxtDialog.Filter = "Metin dosyası (*.txt)|*.txt";
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 590);
            this.Controls.Add(this.grpTts);
            this.Controls.Add(this.grpStt);
            this.Controls.Add(this.statusStrip);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "YMH219 - Speech-to-Text & Text-to-Speech";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.grpTts.ResumeLayout(false);
            this.grpTts.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trkRate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trkVolume)).EndInit();
            this.grpStt.ResumeLayout(false);
            this.grpStt.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpTts;
        private System.Windows.Forms.Label lblTtsText;
        private System.Windows.Forms.RichTextBox rtbTts;
        private System.Windows.Forms.Label lblVoice;
        private System.Windows.Forms.ComboBox cmbVoice;
        private System.Windows.Forms.Label lblRate;
        private System.Windows.Forms.TrackBar trkRate;
        private System.Windows.Forms.Label lblRateValue;
        private System.Windows.Forms.Label lblVolume;
        private System.Windows.Forms.TrackBar trkVolume;
        private System.Windows.Forms.Label lblVolumeValue;
        private System.Windows.Forms.Button btnSpeak;
        private System.Windows.Forms.Button btnPause;
        private System.Windows.Forms.Button btnStopTts;
        private System.Windows.Forms.Button btnClearTts;
        private System.Windows.Forms.Button btnOpenTxt;
        private System.Windows.Forms.Button btnSaveWav;
        private System.Windows.Forms.Label lblTtsState;
        private System.Windows.Forms.GroupBox grpStt;
        private System.Windows.Forms.Label lblEngine;
        private System.Windows.Forms.ComboBox cmbEngine;
        private System.Windows.Forms.Label lblLanguage;
        private System.Windows.Forms.ComboBox cmbLanguage;
        private System.Windows.Forms.Button btnListen;
        private System.Windows.Forms.Button btnStopListen;
        private System.Windows.Forms.Button btnClearStt;
        private System.Windows.Forms.ProgressBar prgLevel;
        private System.Windows.Forms.Label lblSttState;
        private System.Windows.Forms.Label lblHypothesis;
        private System.Windows.Forms.RichTextBox rtbStt;
        private System.Windows.Forms.Label lblResults;
        private System.Windows.Forms.ListBox lstResults;
        private System.Windows.Forms.Button btnSaveStt;
        private System.Windows.Forms.Button btnCopyToTts;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblActive;
        private System.Windows.Forms.ToolStripStatusLabel lblActivity;
        private System.Windows.Forms.OpenFileDialog openFileDialog;
        private System.Windows.Forms.SaveFileDialog saveWavDialog;
        private System.Windows.Forms.SaveFileDialog saveTxtDialog;
    }
}
