namespace YMH219_KeyEventLogger
{
    partial class MainForm
    {
        /// <summary>
        /// Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        /// <param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        /// içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.statusPanel = new System.Windows.Forms.Panel();
            this.statusLabel = new System.Windows.Forms.Label();
            this.statusDotLabel = new System.Windows.Forms.Label();
            this.startButton = new System.Windows.Forms.Button();
            this.stopButton = new System.Windows.Forms.Button();
            this.clearButton = new System.Windows.Forms.Button();
            this.saveButton = new System.Windows.Forms.Button();
            this.keyUpCheckBox = new System.Windows.Forms.CheckBox();
            this.logListBox = new System.Windows.Forms.ListBox();
            this.statsGroupBox = new System.Windows.Forms.GroupBox();
            this.topKeysListBox = new System.Windows.Forms.ListBox();
            this.topKeysTitleLabel = new System.Windows.Forms.Label();
            this.totalLabel = new System.Windows.Forms.Label();
            this.focusLabel = new System.Windows.Forms.Label();
            this.infoLabel = new System.Windows.Forms.Label();
            this.blinkTimer = new System.Windows.Forms.Timer(this.components);
            this.statusPanel.SuspendLayout();
            this.statsGroupBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // statusPanel
            // 
            this.statusPanel.BackColor = System.Drawing.Color.DimGray;
            this.statusPanel.Controls.Add(this.statusLabel);
            this.statusPanel.Controls.Add(this.statusDotLabel);
            this.statusPanel.Location = new System.Drawing.Point(12, 12);
            this.statusPanel.Name = "statusPanel";
            this.statusPanel.Size = new System.Drawing.Size(836, 48);
            this.statusPanel.TabIndex = 0;
            // 
            // statusDotLabel
            // 
            this.statusDotLabel.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.statusDotLabel.ForeColor = System.Drawing.Color.White;
            this.statusDotLabel.Location = new System.Drawing.Point(10, 4);
            this.statusDotLabel.Name = "statusDotLabel";
            this.statusDotLabel.Size = new System.Drawing.Size(36, 40);
            this.statusDotLabel.TabIndex = 0;
            this.statusDotLabel.Text = "■";
            this.statusDotLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // statusLabel
            // 
            this.statusLabel.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.statusLabel.ForeColor = System.Drawing.Color.White;
            this.statusLabel.Location = new System.Drawing.Point(50, 4);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(770, 40);
            this.statusLabel.TabIndex = 1;
            this.statusLabel.Text = "KAYIT KAPALI";
            this.statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // startButton
            // 
            this.startButton.BackColor = System.Drawing.Color.SeaGreen;
            this.startButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.startButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.startButton.ForeColor = System.Drawing.Color.White;
            this.startButton.Location = new System.Drawing.Point(12, 72);
            this.startButton.Name = "startButton";
            this.startButton.Size = new System.Drawing.Size(120, 38);
            this.startButton.TabIndex = 1;
            this.startButton.Text = "▶ Başlat";
            this.startButton.UseVisualStyleBackColor = false;
            this.startButton.Click += new System.EventHandler(this.startButton_Click);
            // 
            // stopButton
            // 
            this.stopButton.BackColor = System.Drawing.Color.Firebrick;
            this.stopButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.stopButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.stopButton.ForeColor = System.Drawing.Color.White;
            this.stopButton.Location = new System.Drawing.Point(142, 72);
            this.stopButton.Name = "stopButton";
            this.stopButton.Size = new System.Drawing.Size(120, 38);
            this.stopButton.TabIndex = 2;
            this.stopButton.Text = "■ Durdur";
            this.stopButton.UseVisualStyleBackColor = false;
            this.stopButton.Click += new System.EventHandler(this.stopButton_Click);
            // 
            // clearButton
            // 
            this.clearButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.clearButton.Location = new System.Drawing.Point(272, 72);
            this.clearButton.Name = "clearButton";
            this.clearButton.Size = new System.Drawing.Size(120, 38);
            this.clearButton.TabIndex = 3;
            this.clearButton.Text = "Temizle";
            this.clearButton.UseVisualStyleBackColor = true;
            this.clearButton.Click += new System.EventHandler(this.clearButton_Click);
            // 
            // saveButton
            // 
            this.saveButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.saveButton.Location = new System.Drawing.Point(402, 72);
            this.saveButton.Name = "saveButton";
            this.saveButton.Size = new System.Drawing.Size(150, 38);
            this.saveButton.TabIndex = 4;
            this.saveButton.Text = "Kaydet (.txt)";
            this.saveButton.UseVisualStyleBackColor = true;
            this.saveButton.Click += new System.EventHandler(this.saveButton_Click);
            // 
            // keyUpCheckBox
            // 
            this.keyUpCheckBox.AutoSize = true;
            this.keyUpCheckBox.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.keyUpCheckBox.Location = new System.Drawing.Point(570, 81);
            this.keyUpCheckBox.Name = "keyUpCheckBox";
            this.keyUpCheckBox.Size = new System.Drawing.Size(220, 21);
            this.keyUpCheckBox.TabIndex = 5;
            this.keyUpCheckBox.Text = "KeyUp (bırakma) olaylarını da göster";
            this.keyUpCheckBox.UseVisualStyleBackColor = true;
            this.keyUpCheckBox.CheckedChanged += new System.EventHandler(this.keyUpCheckBox_CheckedChanged);
            // 
            // logListBox
            // 
            this.logListBox.Font = new System.Drawing.Font("Consolas", 10F);
            this.logListBox.FormattingEnabled = true;
            this.logListBox.HorizontalScrollbar = true;
            this.logListBox.IntegralHeight = false;
            this.logListBox.ItemHeight = 15;
            this.logListBox.Location = new System.Drawing.Point(12, 122);
            this.logListBox.Name = "logListBox";
            this.logListBox.Size = new System.Drawing.Size(560, 380);
            this.logListBox.TabIndex = 6;
            // 
            // statsGroupBox
            // 
            this.statsGroupBox.Controls.Add(this.topKeysListBox);
            this.statsGroupBox.Controls.Add(this.topKeysTitleLabel);
            this.statsGroupBox.Controls.Add(this.totalLabel);
            this.statsGroupBox.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.statsGroupBox.Location = new System.Drawing.Point(584, 116);
            this.statsGroupBox.Name = "statsGroupBox";
            this.statsGroupBox.Size = new System.Drawing.Size(264, 386);
            this.statsGroupBox.TabIndex = 7;
            this.statsGroupBox.TabStop = false;
            this.statsGroupBox.Text = "İstatistik";
            // 
            // totalLabel
            // 
            this.totalLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.totalLabel.Location = new System.Drawing.Point(12, 28);
            this.totalLabel.Name = "totalLabel";
            this.totalLabel.Size = new System.Drawing.Size(240, 24);
            this.totalLabel.TabIndex = 0;
            this.totalLabel.Text = "Toplam tuş basışı: 0";
            // 
            // topKeysTitleLabel
            // 
            this.topKeysTitleLabel.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.topKeysTitleLabel.Location = new System.Drawing.Point(12, 58);
            this.topKeysTitleLabel.Name = "topKeysTitleLabel";
            this.topKeysTitleLabel.Size = new System.Drawing.Size(240, 20);
            this.topKeysTitleLabel.TabIndex = 1;
            this.topKeysTitleLabel.Text = "En sık basılan 10 tuş:";
            // 
            // topKeysListBox
            // 
            this.topKeysListBox.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.topKeysListBox.FormattingEnabled = true;
            this.topKeysListBox.IntegralHeight = false;
            this.topKeysListBox.ItemHeight = 17;
            this.topKeysListBox.Location = new System.Drawing.Point(12, 82);
            this.topKeysListBox.Name = "topKeysListBox";
            this.topKeysListBox.SelectionMode = System.Windows.Forms.SelectionMode.None;
            this.topKeysListBox.Size = new System.Drawing.Size(240, 290);
            this.topKeysListBox.TabIndex = 2;
            this.topKeysListBox.TabStop = false;
            // 
            // focusLabel
            // 
            this.focusLabel.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.focusLabel.ForeColor = System.Drawing.Color.DarkGreen;
            this.focusLabel.Location = new System.Drawing.Point(12, 510);
            this.focusLabel.Name = "focusLabel";
            this.focusLabel.Size = new System.Drawing.Size(836, 20);
            this.focusLabel.TabIndex = 8;
            this.focusLabel.Text = "Pencere aktif: tuşlar yakalanabilir.";
            // 
            // infoLabel
            // 
            this.infoLabel.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.infoLabel.ForeColor = System.Drawing.Color.DimGray;
            this.infoLabel.Location = new System.Drawing.Point(12, 532);
            this.infoLabel.Name = "infoLabel";
            this.infoLabel.Size = new System.Drawing.Size(836, 20);
            this.infoLabel.TabIndex = 9;
            this.infoLabel.Text = "Eğitsel amaçlıdır: Tuşlar yalnızca bu pencere odaktayken yakalanır. Global hook, arka plan çalışması veya ağ gönderimi yoktur.";
            // 
            // blinkTimer
            // 
            this.blinkTimer.Interval = 500;
            this.blinkTimer.Tick += new System.EventHandler(this.blinkTimer_Tick);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(860, 560);
            this.Controls.Add(this.infoLabel);
            this.Controls.Add(this.focusLabel);
            this.Controls.Add(this.statsGroupBox);
            this.Controls.Add(this.logListBox);
            this.Controls.Add(this.keyUpCheckBox);
            this.Controls.Add(this.saveButton);
            this.Controls.Add(this.clearButton);
            this.Controls.Add(this.stopButton);
            this.Controls.Add(this.startButton);
            this.Controls.Add(this.statusPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "YMH219 Key Event Logger";
            this.Activated += new System.EventHandler(this.MainForm_Activated);
            this.Deactivate += new System.EventHandler(this.MainForm_Deactivate);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.MainForm_KeyDown);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.MainForm_KeyUp);
            this.statusPanel.ResumeLayout(false);
            this.statsGroupBox.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel statusPanel;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.Label statusDotLabel;
        private System.Windows.Forms.Button startButton;
        private System.Windows.Forms.Button stopButton;
        private System.Windows.Forms.Button clearButton;
        private System.Windows.Forms.Button saveButton;
        private System.Windows.Forms.CheckBox keyUpCheckBox;
        private System.Windows.Forms.ListBox logListBox;
        private System.Windows.Forms.GroupBox statsGroupBox;
        private System.Windows.Forms.ListBox topKeysListBox;
        private System.Windows.Forms.Label topKeysTitleLabel;
        private System.Windows.Forms.Label totalLabel;
        private System.Windows.Forms.Label focusLabel;
        private System.Windows.Forms.Label infoLabel;
        private System.Windows.Forms.Timer blinkTimer;
    }
}
