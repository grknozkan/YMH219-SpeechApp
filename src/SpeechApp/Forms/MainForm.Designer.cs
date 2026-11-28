namespace SpeechApp.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.MenuStrip menuStrip;
    private System.Windows.Forms.ToolStripMenuItem menuFile;
    private System.Windows.Forms.ToolStripMenuItem menuFileOpen;
    private System.Windows.Forms.ToolStripMenuItem menuFileSaveTTS;
    private System.Windows.Forms.ToolStripMenuItem menuFileSaveSTT;
    private System.Windows.Forms.ToolStripMenuItem menuFileExportLog;
    private System.Windows.Forms.ToolStripSeparator menuFileSep;
    private System.Windows.Forms.ToolStripMenuItem menuFileExit;
    private System.Windows.Forms.ToolStripMenuItem menuEdit;
    private System.Windows.Forms.ToolStripMenuItem menuEditClearTTS;
    private System.Windows.Forms.ToolStripMenuItem menuEditClearSTT;
    private System.Windows.Forms.ToolStripMenuItem menuHelp;
    private System.Windows.Forms.ToolStripMenuItem menuHelpAbout;

    private System.Windows.Forms.Panel panelHeader;
    private System.Windows.Forms.Label lblAppTitle;
    private System.Windows.Forms.Label lblAppSubtitle;
    private System.Windows.Forms.Label lblLiveStatusBadge;

    private System.Windows.Forms.TabControl tabControl;
    private System.Windows.Forms.TabPage tabTTS;
    private System.Windows.Forms.TabPage tabSTT;
    private System.Windows.Forms.TabPage tabAbout;

    // TTS Controls
    private System.Windows.Forms.GroupBox grpTTSInput;
    private System.Windows.Forms.RichTextBox rtbTTSText;
    private System.Windows.Forms.FlowLayoutPanel pnlTTSButtons;
    private System.Windows.Forms.Button btnTTSSpeak;
    private System.Windows.Forms.Button btnTTSPause;
    private System.Windows.Forms.Button btnTTSStop;
    private System.Windows.Forms.Button btnTTSClear;
    private System.Windows.Forms.Button btnTTSLoadFile;
    private System.Windows.Forms.Button btnTTSSaveFile;
    private System.Windows.Forms.Button btnTTSSample;

    private System.Windows.Forms.GroupBox grpTTSSettings;
    private System.Windows.Forms.Label lblVoiceSelect;
    private System.Windows.Forms.ComboBox cmbVoices;
    private System.Windows.Forms.Label lblRate;
    private System.Windows.Forms.TrackBar tbRate;
    private System.Windows.Forms.Label lblRateVal;
    private System.Windows.Forms.Label lblVolume;
    private System.Windows.Forms.TrackBar tbVolume;
    private System.Windows.Forms.Label lblVolumeVal;

    private System.Windows.Forms.GroupBox grpTTSProgress;
    private System.Windows.Forms.Label lblTTSWordLabel;
    private System.Windows.Forms.Label lblTTSCurrentWord;
    private System.Windows.Forms.ProgressBar pbTTSActivity;

    // STT Controls
    private System.Windows.Forms.GroupBox grpSTTControls;
    private System.Windows.Forms.Button btnSTTStart;
    private System.Windows.Forms.Button btnSTTStop;
    private System.Windows.Forms.Button btnSTTClear;
    private System.Windows.Forms.Button btnSTTSave;
    private System.Windows.Forms.Label lblRecognizerSelect;
    private System.Windows.Forms.ComboBox cmbRecognizers;
    private System.Windows.Forms.Label lblSTTMicStatus;

    private System.Windows.Forms.GroupBox grpSTTOutput;
    private System.Windows.Forms.Label lblHypothesisHeader;
    private System.Windows.Forms.Label lblLiveHypothesis;
    private System.Windows.Forms.RichTextBox rtbSTTText;

    private System.Windows.Forms.GroupBox grpSTTHistory;
    private System.Windows.Forms.ListBox lbSTTHistory;
    private System.Windows.Forms.Button btnExportSTTLog;
    private System.Windows.Forms.Button btnClearSTTHistory;

    private System.Windows.Forms.GroupBox grpSTTDiagnostic;
    private System.Windows.Forms.Label lblDiagnosticInfo;
    private System.Windows.Forms.Button btnSimulateSTT;

    // About Controls
    private System.Windows.Forms.Panel pnlAboutContent;
    private System.Windows.Forms.Label lblAboutTitle;
    private System.Windows.Forms.Label lblAboutStudentInfo;
    private System.Windows.Forms.TextBox txtAboutDetails;

    // Status Strip
    private System.Windows.Forms.StatusStrip statusStrip;
    private System.Windows.Forms.ToolStripStatusLabel statusLabelState;
    private System.Windows.Forms.ToolStripStatusLabel statusLabelVoice;
    private System.Windows.Forms.ToolStripStatusLabel statusLabelCharCount;
    private System.Windows.Forms.ToolStripStatusLabel statusLabelStudent;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        this.SuspendLayout();

        // MenuStrip
        this.menuStrip = new System.Windows.Forms.MenuStrip();
        this.menuFile = new System.Windows.Forms.ToolStripMenuItem("Dosya");
        this.menuFileOpen = new System.Windows.Forms.ToolStripMenuItem("Metin Dosyası Aç... (Ctrl+O)");
        this.menuFileSaveTTS = new System.Windows.Forms.ToolStripMenuItem("TTS Metnini Kaydet... (Ctrl+S)");
        this.menuFileSaveSTT = new System.Windows.Forms.ToolStripMenuItem("STT Metnini Kaydet...");
        this.menuFileExportLog = new System.Windows.Forms.ToolStripMenuItem("Log / Geçmişi Dışa Aktar...");
        this.menuFileSep = new System.Windows.Forms.ToolStripSeparator();
        this.menuFileExit = new System.Windows.Forms.ToolStripMenuItem("Çıkış (Alt+F4)");

        this.menuEdit = new System.Windows.Forms.ToolStripMenuItem("Düzen");
        this.menuEditClearTTS = new System.Windows.Forms.ToolStripMenuItem("TTS Metin Kutusunu Temizle");
        this.menuEditClearSTT = new System.Windows.Forms.ToolStripMenuItem("STT Metin Kutusunu Temizle");

        this.menuHelp = new System.Windows.Forms.ToolStripMenuItem("Yardım");
        this.menuHelpAbout = new System.Windows.Forms.ToolStripMenuItem("Hakkında ve Proje Bilgisi");

        this.menuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuFileOpen,
            this.menuFileSaveTTS,
            this.menuFileSaveSTT,
            this.menuFileExportLog,
            this.menuFileSep,
            this.menuFileExit
        });
        this.menuEdit.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuEditClearTTS,
            this.menuEditClearSTT
        });
        this.menuHelp.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuHelpAbout
        });
        this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuFile,
            this.menuEdit,
            this.menuHelp
        });

        // Header Panel
        this.panelHeader = new System.Windows.Forms.Panel();
        this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
        this.panelHeader.Height = 70;
        this.panelHeader.BackColor = System.Drawing.Color.FromArgb(24, 30, 54);
        this.panelHeader.Padding = new System.Windows.Forms.Padding(15, 10, 15, 10);

        this.lblAppTitle = new System.Windows.Forms.Label();
        this.lblAppTitle.Text = "🎙 YMH219 — Speech Studio (TTS & STT)";
        this.lblAppTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
        this.lblAppTitle.ForeColor = System.Drawing.Color.White;
        this.lblAppTitle.Location = new System.Drawing.Point(15, 10);
        this.lblAppTitle.AutoSize = true;

        this.lblAppSubtitle = new System.Windows.Forms.Label();
        this.lblAppSubtitle.Text = "Nesne Tabanlı Programlama (YMH 219) · Ses-Metin Çift Yönlü Dönüşüm Sistemi";
        this.lblAppSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblAppSubtitle.ForeColor = System.Drawing.Color.FromArgb(170, 185, 210);
        this.lblAppSubtitle.Location = new System.Drawing.Point(17, 38);
        this.lblAppSubtitle.AutoSize = true;

        this.lblLiveStatusBadge = new System.Windows.Forms.Label();
        this.lblLiveStatusBadge.Text = "● HAZIR";
        this.lblLiveStatusBadge.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.lblLiveStatusBadge.ForeColor = System.Drawing.Color.FromArgb(46, 204, 113);
        this.lblLiveStatusBadge.BackColor = System.Drawing.Color.FromArgb(35, 45, 75);
        this.lblLiveStatusBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        this.lblLiveStatusBadge.Size = new System.Drawing.Size(130, 32);
        this.lblLiveStatusBadge.Location = new System.Drawing.Point(820, 18);
        this.lblLiveStatusBadge.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;

        this.panelHeader.Controls.Add(this.lblAppTitle);
        this.panelHeader.Controls.Add(this.lblAppSubtitle);
        this.panelHeader.Controls.Add(this.lblLiveStatusBadge);

        // TabControl
        this.tabControl = new System.Windows.Forms.TabControl();
        this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tabControl.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.tabControl.Padding = new System.Drawing.Point(12, 6);

        this.tabTTS = new System.Windows.Forms.TabPage("🔊 Metinden Sese (Text-to-Speech)");
        this.tabTTS.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
        this.tabTTS.Padding = new System.Windows.Forms.Padding(12);

        this.tabSTT = new System.Windows.Forms.TabPage("🎙 Sesten Metne (Speech-to-Text)");
        this.tabSTT.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
        this.tabSTT.Padding = new System.Windows.Forms.Padding(12);

        this.tabAbout = new System.Windows.Forms.TabPage("ℹ Proje & Öğrenci Bilgisi");
        this.tabAbout.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
        this.tabAbout.Padding = new System.Windows.Forms.Padding(16);

        // ==========================================
        // TAB 1: TEXT-TO-SPEECH (TTS)
        // ==========================================
        this.grpTTSInput = new System.Windows.Forms.GroupBox();
        this.grpTTSInput.Text = "Seslendirilecek Metin";
        this.grpTTSInput.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.grpTTSInput.Location = new System.Drawing.Point(12, 12);
        this.grpTTSInput.Size = new System.Drawing.Size(620, 480);
        this.grpTTSInput.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;

        this.rtbTTSText = new System.Windows.Forms.RichTextBox();
        this.rtbTTSText.Location = new System.Drawing.Point(12, 25);
        this.rtbTTSText.Size = new System.Drawing.Size(595, 395);
        this.rtbTTSText.Font = new System.Drawing.Font("Segoe UI", 11F);
        this.rtbTTSText.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.rtbTTSText.BackColor = System.Drawing.Color.White;

        this.pnlTTSButtons = new System.Windows.Forms.FlowLayoutPanel();
        this.pnlTTSButtons.Location = new System.Drawing.Point(12, 428);
        this.pnlTTSButtons.Size = new System.Drawing.Size(595, 45);
        this.pnlTTSButtons.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.pnlTTSButtons.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
        this.pnlTTSButtons.WrapContents = false;

        this.btnTTSSpeak = new System.Windows.Forms.Button();
        this.btnTTSSpeak.Text = "▶ Başlat (Seslendir)";
        this.btnTTSSpeak.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.btnTTSSpeak.Size = new System.Drawing.Size(130, 36);
        this.btnTTSSpeak.BackColor = System.Drawing.Color.FromArgb(41, 128, 185);
        this.btnTTSSpeak.ForeColor = System.Drawing.Color.White;
        this.btnTTSSpeak.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnTTSSpeak.Cursor = System.Windows.Forms.Cursors.Hand;

        this.btnTTSPause = new System.Windows.Forms.Button();
        this.btnTTSPause.Text = "⏸ Duraklat";
        this.btnTTSPause.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.btnTTSPause.Size = new System.Drawing.Size(95, 36);
        this.btnTTSPause.BackColor = System.Drawing.Color.FromArgb(243, 156, 18);
        this.btnTTSPause.ForeColor = System.Drawing.Color.White;
        this.btnTTSPause.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnTTSPause.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnTTSPause.Enabled = false;

        this.btnTTSStop = new System.Windows.Forms.Button();
        this.btnTTSStop.Text = "⏹ Durdur";
        this.btnTTSStop.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.btnTTSStop.Size = new System.Drawing.Size(85, 36);
        this.btnTTSStop.BackColor = System.Drawing.Color.FromArgb(231, 76, 60);
        this.btnTTSStop.ForeColor = System.Drawing.Color.White;
        this.btnTTSStop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnTTSStop.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnTTSStop.Enabled = false;

        this.btnTTSClear = new System.Windows.Forms.Button();
        this.btnTTSClear.Text = "🗑 Temizle";
        this.btnTTSClear.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.btnTTSClear.Size = new System.Drawing.Size(85, 36);
        this.btnTTSClear.BackColor = System.Drawing.Color.FromArgb(149, 165, 166);
        this.btnTTSClear.ForeColor = System.Drawing.Color.White;
        this.btnTTSClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnTTSClear.Cursor = System.Windows.Forms.Cursors.Hand;

        this.btnTTSLoadFile = new System.Windows.Forms.Button();
        this.btnTTSLoadFile.Text = "📂 Dosya Aç";
        this.btnTTSLoadFile.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.btnTTSLoadFile.Size = new System.Drawing.Size(90, 36);
        this.btnTTSLoadFile.BackColor = System.Drawing.Color.FromArgb(52, 73, 94);
        this.btnTTSLoadFile.ForeColor = System.Drawing.Color.White;
        this.btnTTSLoadFile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnTTSLoadFile.Cursor = System.Windows.Forms.Cursors.Hand;

        this.btnTTSSaveFile = new System.Windows.Forms.Button();
        this.btnTTSSaveFile.Text = "💾 Kaydet";
        this.btnTTSSaveFile.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.btnTTSSaveFile.Size = new System.Drawing.Size(85, 36);
        this.btnTTSSaveFile.BackColor = System.Drawing.Color.FromArgb(39, 174, 96);
        this.btnTTSSaveFile.ForeColor = System.Drawing.Color.White;
        this.btnTTSSaveFile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnTTSSaveFile.Cursor = System.Windows.Forms.Cursors.Hand;

        this.btnTTSSample = new System.Windows.Forms.Button();
        this.btnTTSSample.Text = "💡 Örnek";
        this.btnTTSSample.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.btnTTSSample.Size = new System.Drawing.Size(75, 36);
        this.btnTTSSample.BackColor = System.Drawing.Color.FromArgb(155, 89, 182);
        this.btnTTSSample.ForeColor = System.Drawing.Color.White;
        this.btnTTSSample.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnTTSSample.Cursor = System.Windows.Forms.Cursors.Hand;

        this.pnlTTSButtons.Controls.AddRange(new System.Windows.Forms.Control[] {
            this.btnTTSSpeak,
            this.btnTTSPause,
            this.btnTTSStop,
            this.btnTTSClear,
            this.btnTTSLoadFile,
            this.btnTTSSaveFile,
            this.btnTTSSample
        });

        this.grpTTSInput.Controls.Add(this.rtbTTSText);
        this.grpTTSInput.Controls.Add(this.pnlTTSButtons);

        // TTS Settings GroupBox (Right Side)
        this.grpTTSSettings = new System.Windows.Forms.GroupBox();
        this.grpTTSSettings.Text = "Ses ve Okuma Ayarları";
        this.grpTTSSettings.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.grpTTSSettings.Location = new System.Drawing.Point(642, 12);
        this.grpTTSSettings.Size = new System.Drawing.Size(305, 310);
        this.grpTTSSettings.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;

        this.lblVoiceSelect = new System.Windows.Forms.Label();
        this.lblVoiceSelect.Text = "Ses Seçimi (Voice):";
        this.lblVoiceSelect.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblVoiceSelect.Location = new System.Drawing.Point(12, 28);
        this.lblVoiceSelect.AutoSize = true;

        this.cmbVoices = new System.Windows.Forms.ComboBox();
        this.cmbVoices.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbVoices.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.cmbVoices.Location = new System.Drawing.Point(12, 50);
        this.cmbVoices.Size = new System.Drawing.Size(280, 25);

        this.lblRate = new System.Windows.Forms.Label();
        this.lblRate.Text = "Konuşma Hızı (Rate):";
        this.lblRate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblRate.Location = new System.Drawing.Point(12, 95);
        this.lblRate.AutoSize = true;

        this.lblRateVal = new System.Windows.Forms.Label();
        this.lblRateVal.Text = "Normal (0)";
        this.lblRateVal.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblRateVal.ForeColor = System.Drawing.Color.FromArgb(41, 128, 185);
        this.lblRateVal.Location = new System.Drawing.Point(210, 95);
        this.lblRateVal.Size = new System.Drawing.Size(80, 20);
        this.lblRateVal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

        this.tbRate = new System.Windows.Forms.TrackBar();
        this.tbRate.Minimum = -10;
        this.tbRate.Maximum = 10;
        this.tbRate.Value = 0;
        this.tbRate.TickFrequency = 2;
        this.tbRate.Location = new System.Drawing.Point(12, 120);
        this.tbRate.Size = new System.Drawing.Size(280, 45);

        this.lblVolume = new System.Windows.Forms.Label();
        this.lblVolume.Text = "Ses Seviyesi (Volume):";
        this.lblVolume.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblVolume.Location = new System.Drawing.Point(12, 175);
        this.lblVolume.AutoSize = true;

        this.lblVolumeVal = new System.Windows.Forms.Label();
        this.lblVolumeVal.Text = "%100";
        this.lblVolumeVal.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblVolumeVal.ForeColor = System.Drawing.Color.FromArgb(39, 174, 96);
        this.lblVolumeVal.Location = new System.Drawing.Point(220, 175);
        this.lblVolumeVal.Size = new System.Drawing.Size(70, 20);
        this.lblVolumeVal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

        this.tbVolume = new System.Windows.Forms.TrackBar();
        this.tbVolume.Minimum = 0;
        this.tbVolume.Maximum = 100;
        this.tbVolume.Value = 100;
        this.tbVolume.TickFrequency = 10;
        this.tbVolume.Location = new System.Drawing.Point(12, 200);
        this.tbVolume.Size = new System.Drawing.Size(280, 45);

        this.grpTTSSettings.Controls.Add(this.lblVoiceSelect);
        this.grpTTSSettings.Controls.Add(this.cmbVoices);
        this.grpTTSSettings.Controls.Add(this.lblRate);
        this.grpTTSSettings.Controls.Add(this.lblRateVal);
        this.grpTTSSettings.Controls.Add(this.tbRate);
        this.grpTTSSettings.Controls.Add(this.lblVolume);
        this.grpTTSSettings.Controls.Add(this.lblVolumeVal);
        this.grpTTSSettings.Controls.Add(this.tbVolume);

        // TTS Progress GroupBox (Right Side Bottom)
        this.grpTTSProgress = new System.Windows.Forms.GroupBox();
        this.grpTTSProgress.Text = "Anlık Okuma Takibi";
        this.grpTTSProgress.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.grpTTSProgress.Location = new System.Drawing.Point(642, 330);
        this.grpTTSProgress.Size = new System.Drawing.Size(305, 162);
        this.grpTTSProgress.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;

        this.lblTTSWordLabel = new System.Windows.Forms.Label();
        this.lblTTSWordLabel.Text = "Okunan Kelime:";
        this.lblTTSWordLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblTTSWordLabel.Location = new System.Drawing.Point(12, 28);
        this.lblTTSWordLabel.AutoSize = true;

        this.lblTTSCurrentWord = new System.Windows.Forms.Label();
        this.lblTTSCurrentWord.Text = "—";
        this.lblTTSCurrentWord.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        this.lblTTSCurrentWord.ForeColor = System.Drawing.Color.FromArgb(41, 128, 185);
        this.lblTTSCurrentWord.Location = new System.Drawing.Point(12, 52);
        this.lblTTSCurrentWord.Size = new System.Drawing.Size(280, 30);

        this.pbTTSActivity = new System.Windows.Forms.ProgressBar();
        this.pbTTSActivity.Location = new System.Drawing.Point(12, 95);
        this.pbTTSActivity.Size = new System.Drawing.Size(280, 20);
        this.pbTTSActivity.Style = System.Windows.Forms.ProgressBarStyle.Continuous;

        this.grpTTSProgress.Controls.Add(this.lblTTSWordLabel);
        this.grpTTSProgress.Controls.Add(this.lblTTSCurrentWord);
        this.grpTTSProgress.Controls.Add(this.pbTTSActivity);

        this.tabTTS.Controls.Add(this.grpTTSInput);
        this.tabTTS.Controls.Add(this.grpTTSSettings);
        this.tabTTS.Controls.Add(this.grpTTSProgress);

        // ==========================================
        // TAB 2: SPEECH-TO-TEXT (STT)
        // ==========================================
        // STT Controls Bar
        this.grpSTTControls = new System.Windows.Forms.GroupBox();
        this.grpSTTControls.Text = "Mikrofon ve Tanıma Yönetimi";
        this.grpSTTControls.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.grpSTTControls.Location = new System.Drawing.Point(12, 12);
        this.grpSTTControls.Size = new System.Drawing.Size(935, 80);
        this.grpSTTControls.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;

        this.btnSTTStart = new System.Windows.Forms.Button();
        this.btnSTTStart.Text = "🎙 Dinlemeyi Başlat";
        this.btnSTTStart.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.btnSTTStart.Size = new System.Drawing.Size(160, 40);
        this.btnSTTStart.Location = new System.Drawing.Point(12, 25);
        this.btnSTTStart.BackColor = System.Drawing.Color.FromArgb(46, 204, 113);
        this.btnSTTStart.ForeColor = System.Drawing.Color.White;
        this.btnSTTStart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnSTTStart.Cursor = System.Windows.Forms.Cursors.Hand;

        this.btnSTTStop = new System.Windows.Forms.Button();
        this.btnSTTStop.Text = "⏹ Dinlemeyi Durdur";
        this.btnSTTStop.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.btnSTTStop.Size = new System.Drawing.Size(160, 40);
        this.btnSTTStop.Location = new System.Drawing.Point(180, 25);
        this.btnSTTStop.BackColor = System.Drawing.Color.FromArgb(231, 76, 60);
        this.btnSTTStop.ForeColor = System.Drawing.Color.White;
        this.btnSTTStop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnSTTStop.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnSTTStop.Enabled = false;

        this.btnSTTClear = new System.Windows.Forms.Button();
        this.btnSTTClear.Text = "🗑 Temizle";
        this.btnSTTClear.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.btnSTTClear.Size = new System.Drawing.Size(90, 40);
        this.btnSTTClear.Location = new System.Drawing.Point(348, 25);
        this.btnSTTClear.BackColor = System.Drawing.Color.FromArgb(149, 165, 166);
        this.btnSTTClear.ForeColor = System.Drawing.Color.White;
        this.btnSTTClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnSTTClear.Cursor = System.Windows.Forms.Cursors.Hand;

        this.btnSTTSave = new System.Windows.Forms.Button();
        this.btnSTTSave.Text = "💾 Metni Kaydet";
        this.btnSTTSave.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.btnSTTSave.Size = new System.Drawing.Size(120, 40);
        this.btnSTTSave.Location = new System.Drawing.Point(445, 25);
        this.btnSTTSave.BackColor = System.Drawing.Color.FromArgb(39, 174, 96);
        this.btnSTTSave.ForeColor = System.Drawing.Color.White;
        this.btnSTTSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnSTTSave.Cursor = System.Windows.Forms.Cursors.Hand;

        this.lblRecognizerSelect = new System.Windows.Forms.Label();
        this.lblRecognizerSelect.Text = "Tanıma Motoru:";
        this.lblRecognizerSelect.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        this.lblRecognizerSelect.Location = new System.Drawing.Point(580, 16);
        this.lblRecognizerSelect.AutoSize = true;

        this.cmbRecognizers = new System.Windows.Forms.ComboBox();
        this.cmbRecognizers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbRecognizers.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.cmbRecognizers.Location = new System.Drawing.Point(580, 36);
        this.cmbRecognizers.Size = new System.Drawing.Size(210, 25);

        this.lblSTTMicStatus = new System.Windows.Forms.Label();
        this.lblSTTMicStatus.Text = "● Mikrofon Kapalı";
        this.lblSTTMicStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblSTTMicStatus.ForeColor = System.Drawing.Color.Gray;
        this.lblSTTMicStatus.Location = new System.Drawing.Point(800, 38);
        this.lblSTTMicStatus.AutoSize = true;

        this.grpSTTControls.Controls.Add(this.btnSTTStart);
        this.grpSTTControls.Controls.Add(this.btnSTTStop);
        this.grpSTTControls.Controls.Add(this.btnSTTClear);
        this.grpSTTControls.Controls.Add(this.btnSTTSave);
        this.grpSTTControls.Controls.Add(this.lblRecognizerSelect);
        this.grpSTTControls.Controls.Add(this.cmbRecognizers);
        this.grpSTTControls.Controls.Add(this.lblSTTMicStatus);

        // STT Output Area (Left)
        this.grpSTTOutput = new System.Windows.Forms.GroupBox();
        this.grpSTTOutput.Text = "Mikrofondan Tanınan Metin";
        this.grpSTTOutput.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.grpSTTOutput.Location = new System.Drawing.Point(12, 100);
        this.grpSTTOutput.Size = new System.Drawing.Size(520, 280);
        this.grpSTTOutput.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;

        this.lblHypothesisHeader = new System.Windows.Forms.Label();
        this.lblHypothesisHeader.Text = "Anlık Algılanan (Canlı Dinleme):";
        this.lblHypothesisHeader.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        this.lblHypothesisHeader.ForeColor = System.Drawing.Color.FromArgb(41, 128, 185);
        this.lblHypothesisHeader.Location = new System.Drawing.Point(12, 25);
        this.lblHypothesisHeader.AutoSize = true;

        this.lblLiveHypothesis = new System.Windows.Forms.Label();
        this.lblLiveHypothesis.Text = "—";
        this.lblLiveHypothesis.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Italic);
        this.lblLiveHypothesis.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);
        this.lblLiveHypothesis.Location = new System.Drawing.Point(12, 45);
        this.lblLiveHypothesis.Size = new System.Drawing.Size(495, 20);

        this.rtbSTTText = new System.Windows.Forms.RichTextBox();
        this.rtbSTTText.Location = new System.Drawing.Point(12, 75);
        this.rtbSTTText.Size = new System.Drawing.Size(495, 190);
        this.rtbSTTText.Font = new System.Drawing.Font("Segoe UI", 11F);
        this.rtbSTTText.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.rtbSTTText.BackColor = System.Drawing.Color.White;

        this.grpSTTOutput.Controls.Add(this.lblHypothesisHeader);
        this.grpSTTOutput.Controls.Add(this.lblLiveHypothesis);
        this.grpSTTOutput.Controls.Add(this.rtbSTTText);

        // STT History ListBox (Right)
        this.grpSTTHistory = new System.Windows.Forms.GroupBox();
        this.grpSTTHistory.Text = "Zaman Damgalı Tanıma Geçmişi";
        this.grpSTTHistory.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.grpSTTHistory.Location = new System.Drawing.Point(540, 100);
        this.grpSTTHistory.Size = new System.Drawing.Size(407, 280);
        this.grpSTTHistory.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;

        this.lbSTTHistory = new System.Windows.Forms.ListBox();
        this.lbSTTHistory.Location = new System.Drawing.Point(12, 25);
        this.lbSTTHistory.Size = new System.Drawing.Size(382, 200);
        this.lbSTTHistory.Font = new System.Drawing.Font("Consolas", 9F);
        this.lbSTTHistory.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.lbSTTHistory.HorizontalScrollbar = true;

        this.btnExportSTTLog = new System.Windows.Forms.Button();
        this.btnExportSTTLog.Text = "📜 Geçmişi TXT Olarak Kaydet";
        this.btnExportSTTLog.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        this.btnExportSTTLog.Size = new System.Drawing.Size(200, 30);
        this.btnExportSTTLog.Location = new System.Drawing.Point(12, 238);
        this.btnExportSTTLog.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        this.btnExportSTTLog.BackColor = System.Drawing.Color.FromArgb(52, 73, 94);
        this.btnExportSTTLog.ForeColor = System.Drawing.Color.White;
        this.btnExportSTTLog.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnExportSTTLog.Cursor = System.Windows.Forms.Cursors.Hand;

        this.btnClearSTTHistory = new System.Windows.Forms.Button();
        this.btnClearSTTHistory.Text = "Temizle";
        this.btnClearSTTHistory.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        this.btnClearSTTHistory.Size = new System.Drawing.Size(80, 30);
        this.btnClearSTTHistory.Location = new System.Drawing.Point(220, 238);
        this.btnClearSTTHistory.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        this.btnClearSTTHistory.BackColor = System.Drawing.Color.FromArgb(189, 195, 199);
        this.btnClearSTTHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnClearSTTHistory.Cursor = System.Windows.Forms.Cursors.Hand;

        this.grpSTTHistory.Controls.Add(this.lbSTTHistory);
        this.grpSTTHistory.Controls.Add(this.btnExportSTTLog);
        this.grpSTTHistory.Controls.Add(this.btnClearSTTHistory);

        // STT Diagnostics & Test Group (Bottom)
        this.grpSTTDiagnostic = new System.Windows.Forms.GroupBox();
        this.grpSTTDiagnostic.Text = "Donanım, Motor Teşhisi ve Test Simülasyonu";
        this.grpSTTDiagnostic.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.grpSTTDiagnostic.Location = new System.Drawing.Point(12, 388);
        this.grpSTTDiagnostic.Size = new System.Drawing.Size(935, 105);
        this.grpSTTDiagnostic.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;

        this.lblDiagnosticInfo = new System.Windows.Forms.Label();
        this.lblDiagnosticInfo.Text = "Bilgi: Sistemde Windows Speech Recognizer algılanamazsa veya mikrofon bağlı değilse, kullanıcıya bilgilendirici uyarı verilir ve simülasyon butonu ile test gerçekleştirilebilir.";
        this.lblDiagnosticInfo.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        this.lblDiagnosticInfo.ForeColor = System.Drawing.Color.FromArgb(100, 110, 120);
        this.lblDiagnosticInfo.Location = new System.Drawing.Point(12, 25);
        this.lblDiagnosticInfo.Size = new System.Drawing.Size(690, 65);

        this.btnSimulateSTT = new System.Windows.Forms.Button();
        this.btnSimulateSTT.Text = "🧪 Örnek Ses Girdisi Simüle Et";
        this.btnSimulateSTT.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.btnSimulateSTT.Size = new System.Drawing.Size(210, 42);
        this.btnSimulateSTT.Location = new System.Drawing.Point(710, 35);
        this.btnSimulateSTT.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
        this.btnSimulateSTT.BackColor = System.Drawing.Color.FromArgb(142, 68, 173);
        this.btnSimulateSTT.ForeColor = System.Drawing.Color.White;
        this.btnSimulateSTT.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnSimulateSTT.Cursor = System.Windows.Forms.Cursors.Hand;

        this.grpSTTDiagnostic.Controls.Add(this.lblDiagnosticInfo);
        this.grpSTTDiagnostic.Controls.Add(this.btnSimulateSTT);

        this.tabSTT.Controls.Add(this.grpSTTControls);
        this.tabSTT.Controls.Add(this.grpSTTOutput);
        this.tabSTT.Controls.Add(this.grpSTTHistory);
        this.tabSTT.Controls.Add(this.grpSTTDiagnostic);

        // ==========================================
        // TAB 3: ABOUT & STUDENT INFO
        // ==========================================
        this.pnlAboutContent = new System.Windows.Forms.Panel();
        this.pnlAboutContent.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pnlAboutContent.AutoScroll = true;

        this.lblAboutTitle = new System.Windows.Forms.Label();
        this.lblAboutTitle.Text = "Nesne Tabanlı Programlama (YMH 219) — 6. Ödev: Speech App";
        this.lblAboutTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
        this.lblAboutTitle.ForeColor = System.Drawing.Color.FromArgb(24, 30, 54);
        this.lblAboutTitle.Location = new System.Drawing.Point(15, 15);
        this.lblAboutTitle.AutoSize = true;

        this.lblAboutStudentInfo = new System.Windows.Forms.Label();
        this.lblAboutStudentInfo.Text = "Geliştirici: Gürkan Özkan  |  Öğrenci No: 250542023  |  GitHub: @grknozkan  |  Tarih: Kasım 2026";
        this.lblAboutStudentInfo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.lblAboutStudentInfo.ForeColor = System.Drawing.Color.FromArgb(41, 128, 185);
        this.lblAboutStudentInfo.Location = new System.Drawing.Point(16, 48);
        this.lblAboutStudentInfo.AutoSize = true;

        this.txtAboutDetails = new System.Windows.Forms.TextBox();
        this.txtAboutDetails.Multiline = true;
        this.txtAboutDetails.ReadOnly = true;
        this.txtAboutDetails.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.txtAboutDetails.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this.txtAboutDetails.Location = new System.Drawing.Point(18, 80);
        this.txtAboutDetails.Size = new System.Drawing.Size(915, 390);
        this.txtAboutDetails.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.txtAboutDetails.BackColor = System.Drawing.Color.White;

        this.pnlAboutContent.Controls.Add(this.lblAboutTitle);
        this.pnlAboutContent.Controls.Add(this.lblAboutStudentInfo);
        this.pnlAboutContent.Controls.Add(this.txtAboutDetails);
        this.tabAbout.Controls.Add(this.pnlAboutContent);

        // Add Tabs
        this.tabControl.TabPages.AddRange(new System.Windows.Forms.TabPage[] {
            this.tabTTS,
            this.tabSTT,
            this.tabAbout
        });

        // ==========================================
        // STATUS STRIP
        // ==========================================
        this.statusStrip = new System.Windows.Forms.StatusStrip();
        this.statusLabelState = new System.Windows.Forms.ToolStripStatusLabel("Durum: Hazır");
        this.statusLabelState.AutoSize = false;
        this.statusLabelState.Width = 220;
        this.statusLabelState.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        this.statusLabelVoice = new System.Windows.Forms.ToolStripStatusLabel("Ses: Seçilmedi");
        this.statusLabelVoice.AutoSize = false;
        this.statusLabelVoice.Width = 260;
        this.statusLabelVoice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        this.statusLabelCharCount = new System.Windows.Forms.ToolStripStatusLabel("Karakter: 0");
        this.statusLabelCharCount.AutoSize = false;
        this.statusLabelCharCount.Width = 140;
        this.statusLabelCharCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        this.statusLabelStudent = new System.Windows.Forms.ToolStripStatusLabel("Gürkan Özkan - 250542023");
        this.statusLabelStudent.Spring = true;
        this.statusLabelStudent.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        this.statusLabelStudent.ForeColor = System.Drawing.Color.DarkSlateGray;

        this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusLabelState,
            this.statusLabelVoice,
            this.statusLabelCharCount,
            this.statusLabelStudent
        });

        // Form properties
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(984, 631);
        this.MinimumSize = new System.Drawing.Size(920, 580);
        this.Text = "YMH219 Speech Studio — Speech-to-Text & Text-to-Speech";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

        this.Controls.Add(this.tabControl);
        this.Controls.Add(this.panelHeader);
        this.Controls.Add(this.statusStrip);
        this.Controls.Add(this.menuStrip);
        this.MainMenuStrip = this.menuStrip;

        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
