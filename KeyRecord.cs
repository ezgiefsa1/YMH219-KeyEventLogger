using System;
using System.Windows.Forms;

namespace YMH219_KeyEventLogger
{
    /// <summary>
    /// Olay türü: tuşa basıldı mı, bırakıldı mı?
    /// </summary>
    public enum KeyEventKind
    {
        KeyDown,
        KeyUp
    }

    /// <summary>
    /// Tek bir klavye olayını temsil eden sınıf.
    /// Tuşun adı, olayın türü, zamanı ve basılı tutulan yardımcı tuşlar (Ctrl, Shift, Alt) burada saklanır.
    /// </summary>
    public class KeyRecord
    {
        public DateTime Time { get; private set; }
        public Keys Key { get; private set; }
        public Keys Modifiers { get; private set; }
        public KeyEventKind Kind { get; private set; }
        public bool IsRepeat { get; private set; }

        public KeyRecord(DateTime time, Keys key, Keys modifiers, KeyEventKind kind, bool isRepeat)
        {
            Time = time;
            Key = key;
            Modifiers = modifiers;
            Kind = kind;
            IsRepeat = isRepeat;
        }

        /// <summary>
        /// Tuşun okunabilir adı. Örnek: "A", "Ctrl + S", "Enter".
        /// </summary>
        public string KeyName
        {
            get
            {
                string name = KeyNameHelper.GetName(Key);

                // Tuşun kendisi zaten bir yardımcı tuşsa (ör. sadece Shift) başına tekrar eklemiyoruz.
                if (KeyNameHelper.IsModifierKey(Key))
                {
                    return name;
                }

                string prefix = "";
                if ((Modifiers & Keys.Control) == Keys.Control) prefix += "Ctrl + ";
                if ((Modifiers & Keys.Alt) == Keys.Alt) prefix += "Alt + ";
                if ((Modifiers & Keys.Shift) == Keys.Shift) prefix += "Shift + ";
                return prefix + name;
            }
        }

        /// <summary>
        /// Kayıt formatı: [27.11.2026 18:31:05.123] KeyDown  Ctrl + S
        /// Hem ListBox'ta hem de .txt dosyasında bu satır kullanılır.
        /// </summary>
        public override string ToString()
        {
            string kindText = Kind == KeyEventKind.KeyDown ? "KeyDown" : "KeyUp  ";
            string repeatText = IsRepeat ? "  (basılı tutuluyor)" : "";
            return string.Format("[{0:dd.MM.yyyy HH:mm:ss.fff}] {1}  {2}{3}",
                Time, kindText, KeyName, repeatText);
        }
    }
}
