using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace YMH219_KeyEventLogger
{
    /// <summary>
    /// Kayıt mantığını yöneten sınıf.
    /// Form sadece tuş olaylarını bu sınıfa iletir; kaydın açık/kapalı olması,
    /// kayıtların listede tutulması ve basılı tutulan tuşların takibi burada yapılır.
    /// Böylece arayüz kodu ile iş mantığı birbirinden ayrılmış olur.
    /// </summary>
    public class KeyLogger
    {
        private readonly List<KeyRecord> records = new List<KeyRecord>();

        // Şu an basılı olan tuşlar. Bir tuş basılı tutulunca Windows sürekli KeyDown gönderir;
        // bu küme sayesinde ilk basışı ve tekrarları birbirinden ayırabiliyoruz.
        private readonly HashSet<Keys> pressedKeys = new HashSet<Keys>();

        /// <summary>Yeni bir kayıt eklendiğinde formu haberdar etmek için kullanılan olay.</summary>
        public event EventHandler<KeyRecord> RecordAdded;

        /// <summary>Kayıt açılıp kapandığında tetiklenir (durum göstergesini güncellemek için).</summary>
        public event EventHandler RecordingChanged;

        public bool IsRecording { get; private set; }

        /// <summary>KeyUp olayları da listeye eklensin mi?</summary>
        public bool LogKeyUp { get; set; }

        public DateTime? StartedAt { get; private set; }

        public KeyStatistics Statistics { get; private set; }

        /// <summary>Kayıtların salt okunur kopyası. Dışarıdan listeye eleman eklenemez.</summary>
        public IReadOnlyList<KeyRecord> Records
        {
            get { return records.AsReadOnly(); }
        }

        public KeyLogger()
        {
            Statistics = new KeyStatistics();
        }

        public void Start()
        {
            if (IsRecording) return;
            IsRecording = true;
            StartedAt = DateTime.Now;
            pressedKeys.Clear();
            OnRecordingChanged();
        }

        public void Stop()
        {
            if (!IsRecording) return;
            IsRecording = false;
            pressedKeys.Clear();
            OnRecordingChanged();
        }

        public void Clear()
        {
            records.Clear();
            Statistics.Reset();
        }

        /// <summary>Formun KeyDown olayından çağrılır.</summary>
        public void HandleKeyDown(Keys keyCode, Keys modifiers)
        {
            if (!IsRecording) return;

            // Add metodu küme içinde zaten varsa false döner -> bu bir tekrar (basılı tutma).
            bool isRepeat = !pressedKeys.Add(keyCode);

            KeyRecord record = new KeyRecord(DateTime.Now, keyCode, modifiers, KeyEventKind.KeyDown, isRepeat);
            AddRecord(record);

            // İstatistiğe sadece gerçek basışları sayıyoruz, tekrarları saymıyoruz.
            if (!isRepeat)
            {
                Statistics.Count(record.KeyName);
            }
        }

        /// <summary>Formun KeyUp olayından çağrılır.</summary>
        public void HandleKeyUp(Keys keyCode, Keys modifiers)
        {
            if (!IsRecording) return;

            pressedKeys.Remove(keyCode);

            if (LogKeyUp)
            {
                AddRecord(new KeyRecord(DateTime.Now, keyCode, modifiers, KeyEventKind.KeyUp, false));
            }
        }

        private void AddRecord(KeyRecord record)
        {
            records.Add(record);
            EventHandler<KeyRecord> handler = RecordAdded;
            if (handler != null) handler(this, record);
        }

        private void OnRecordingChanged()
        {
            EventHandler handler = RecordingChanged;
            if (handler != null) handler(this, EventArgs.Empty);
        }
    }
}
