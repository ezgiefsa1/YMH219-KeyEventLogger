using System.Windows.Forms;

namespace YMH219_KeyEventLogger
{
    /// <summary>
    /// Keys enum değerlerini kullanıcının anlayacağı isimlere çeviren yardımcı sınıf.
    /// Örneğin Keys.D5 yerine "5", Keys.Return yerine "Enter" gösterilir.
    /// </summary>
    public static class KeyNameHelper
    {
        public static bool IsModifierKey(Keys key)
        {
            return key == Keys.ShiftKey || key == Keys.LShiftKey || key == Keys.RShiftKey
                || key == Keys.ControlKey || key == Keys.LControlKey || key == Keys.RControlKey
                || key == Keys.Menu || key == Keys.LMenu || key == Keys.RMenu;
        }

        public static string GetName(Keys key)
        {
            // Üst sıradaki rakam tuşları: D0..D9
            if (key >= Keys.D0 && key <= Keys.D9)
            {
                return ((int)(key - Keys.D0)).ToString();
            }

            // Sayısal tuş takımı: NumPad0..NumPad9
            if (key >= Keys.NumPad0 && key <= Keys.NumPad9)
            {
                return "Num " + (int)(key - Keys.NumPad0);
            }

            switch (key)
            {
                case Keys.Return: return "Enter";
                case Keys.Space: return "Boşluk (Space)";
                case Keys.Back: return "Backspace";
                case Keys.Escape: return "Esc";
                case Keys.ShiftKey: return "Shift";
                case Keys.ControlKey: return "Ctrl";
                case Keys.Menu: return "Alt";
                case Keys.Capital: return "Caps Lock";
                case Keys.Left: return "Sol ok";
                case Keys.Right: return "Sağ ok";
                case Keys.Up: return "Yukarı ok";
                case Keys.Down: return "Aşağı ok";
                case Keys.Prior: return "Page Up";
                case Keys.Next: return "Page Down";
                case Keys.LWin: return "Windows (sol)";
                case Keys.RWin: return "Windows (sağ)";
                case Keys.Oemcomma: return ",";
                case Keys.OemPeriod: return ".";
                case Keys.OemMinus: return "-";
                case Keys.Oemplus: return "+";
                default: return key.ToString();
            }
        }
    }
}
