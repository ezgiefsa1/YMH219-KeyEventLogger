using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace YMH219_KeyEventLogger
{
    /// <summary>
    /// Ana pencere. Klavye olaylarını yakalar, KeyLogger sınıfına iletir
    /// ve sonuçları ekranda gösterir.
    ///
    /// GÜVENLİK SINIRI: Bu uygulama global keyboard hook KULLANMAZ.
    /// Tuşlar sadece formun kendi KeyDown/KeyUp olaylarından gelir; yani
    /// yalnızca bu pencere aktifken (odaktayken) basılan tuşlar görülebilir.
    /// </summary>
    public partial class MainForm : Form
    {
        private readonly KeyLogger logger = new KeyLogger();
        private bool blinkOn = true;

        public MainForm()
        {
            InitializeComponent();

            // KeyPreview = true: Odak bir butonda olsa bile tuş olayları önce forma gelir.
            this.KeyPreview = true;

            logger.RecordAdded += Logger_RecordAdded;
            logger.RecordingChanged += Logger_RecordingChanged;

            UpdateStatusIndicator();
            UpdateStatistics();
        }

        // ---------------- Klavye olayları ----------------

        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (!logger.IsRecording) return;

            logger.HandleKeyDown(e.KeyCode, e.Modifiers);

            // Alt + F4 ile pencerenin kapanabilmesi için bu kombinasyonu engellemiyoruz.
            if (e.Alt && e.KeyCode == Keys.F4) return;

            // Kayıt açıkken tuşlar sadece kaydedilsin; örneğin Boşluk tuşu odaktaki
            // butona "tıklamasın" diye olayı burada "işlendi" olarak işaretliyoruz.
            e.Handled = true;
            e.SuppressKeyPress = true;
        }

        private void MainForm_KeyUp(object sender, KeyEventArgs e)
        {
            if (!logger.IsRecording) return;

            logger.HandleKeyUp(e.KeyCode, e.Modifiers);
            e.Handled = true;
        }

        /// <summary>
        /// Tab ve ok tuşları normalde KeyDown olayına ulaşmaz; Windows Forms bunları
        /// kontroller arasında gezinmek için kullanır. Kayıt açıkken bu davranışı
        /// kapatıyoruz ki bu tuşlar da KeyDown olayına düşsün ve kaydedilsin.
        /// </summary>
        protected override bool ProcessDialogKey(Keys keyData)
        {
            if (logger.IsRecording)
            {
                return false;
            }
            return base.ProcessDialogKey(keyData);
        }

        // Pencere odağı kaybettiğinde artık tuş alamayız; bunu kullanıcıya gösteriyoruz.
        private void MainForm_Activated(object sender, EventArgs e)
        {
            focusLabel.Text = "Pencere aktif: tuşlar yakalanabilir.";
            focusLabel.ForeColor = Color.DarkGreen;
        }

        private void MainForm_Deactivate(object sender, EventArgs e)
        {
            focusLabel.Text = "Pencere aktif değil: başka programlardaki tuşlar kaydedilmez.";
            focusLabel.ForeColor = Color.DarkOrange;
        }

        // ---------------- Butonlar ----------------

        private void startButton_Click(object sender, EventArgs e)
        {
            logger.Start();
            // Odağı listeye veriyoruz ki kullanıcı hemen yazmaya başlayabilsin.
            logListBox.Focus();
        }

        private void stopButton_Click(object sender, EventArgs e)
        {
            logger.Stop();
        }

        private void clearButton_Click(object sender, EventArgs e)
        {
            if (logger.Records.Count == 0) return;

            DialogResult answer = MessageBox.Show(
                "Ekrandaki tüm kayıtlar silinecek. Emin misiniz?",
                "Temizle", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (answer == DialogResult.Yes)
            {
                logger.Clear();
                logListBox.Items.Clear();
                UpdateStatistics();
            }
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            if (logger.Records.Count == 0)
            {
                MessageBox.Show("Kaydedilecek bir kayıt yok.", "Kaydet",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Title = "Kayıtları .txt olarak kaydet";
                dialog.Filter = "Metin dosyası (*.txt)|*.txt";
                dialog.FileName = "keylog_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".txt";

                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                string error;
                bool ok = LogFileWriter.Save(dialog.FileName, logger.Records, logger.Statistics, out error);

                if (ok)
                {
                    MessageBox.Show(logger.Records.Count + " kayıt dosyaya yazıldı:\n" + dialog.FileName,
                        "Kaydedildi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(error, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void keyUpCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            logger.LogKeyUp = keyUpCheckBox.Checked;
        }

        // ---------------- KeyLogger olayları ----------------

        private void Logger_RecordAdded(object sender, KeyRecord record)
        {
            logListBox.Items.Add(record.ToString());
            // Listeyi otomatik olarak en alta kaydır.
            logListBox.TopIndex = logListBox.Items.Count - 1;
            UpdateStatistics();
        }

        private void Logger_RecordingChanged(object sender, EventArgs e)
        {
            UpdateStatusIndicator();
        }

        // Kayıt açıkken durum göstergesindeki nokta yanıp söner.
        private void blinkTimer_Tick(object sender, EventArgs e)
        {
            blinkOn = !blinkOn;
            statusDotLabel.ForeColor = blinkOn ? Color.White : Color.Firebrick;
        }

        // ---------------- Arayüz güncelleme ----------------

        private void UpdateStatusIndicator()
        {
            if (logger.IsRecording)
            {
                statusPanel.BackColor = Color.Firebrick;
                statusDotLabel.Text = "●";
                statusLabel.Text = "KAYIT AÇIK  (" + logger.StartedAt.Value.ToString("HH:mm:ss") + " itibarıyla)";
                blinkTimer.Start();
                this.Text = "● KAYITTA - YMH219 Key Event Logger";
            }
            else
            {
                blinkTimer.Stop();
                statusPanel.BackColor = Color.DimGray;
                statusDotLabel.Text = "■";
                statusDotLabel.ForeColor = Color.White;
                statusLabel.Text = "KAYIT KAPALI";
                this.Text = "YMH219 Key Event Logger";
            }

            startButton.Enabled = !logger.IsRecording;
            stopButton.Enabled = logger.IsRecording;
        }

        private void UpdateStatistics()
        {
            totalLabel.Text = "Toplam tuş basışı: " + logger.Statistics.TotalCount;

            topKeysListBox.Items.Clear();
            List<KeyValuePair<string, int>> top = logger.Statistics.GetTopKeys(10);
            for (int i = 0; i < top.Count; i++)
            {
                topKeysListBox.Items.Add((i + 1) + ". " + top[i].Key + "  —  " + top[i].Value + " kez");
            }
        }
    }
}
