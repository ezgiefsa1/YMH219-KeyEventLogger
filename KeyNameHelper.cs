using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace YMH219_KeyEventLogger
{
    /// <summary>
    /// Keys enum değerlerini kullanıcının anlayacağı isimlere çeviren yardımcı sınıf.
    /// Örneğin Keys.D5 yerine "5", Keys.Return yerine "Enter" gösterilir.
    /// </summary>
    public static class KeyNameHelper
    {
        // Windows API: Sanal tuş kodunu, o anki klavye düzenine (ör. Türkçe Q) göre karaktere çevirir.
        // Bu sayede "Oem7" gibi isimler yerine "Ş", "İ", "Ç" gibi gerçek harfler gösterilir.
        [DllImport("user32.dll")]
        private static extern uint MapVirtualKey(uint uCode, uint uMapType);

        private const uint MAPVK_VK_TO_CHAR = 2;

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
                default:
                    // Oem ile başlayan tuşlar (ş, ğ, ü, ö, ç, i, noktalama) klavye düzenine bağlıdır.
                    if (key.ToString().StartsWith("Oem"))
                    {
                        uint ch = MapVirtualKey((uint)key, MAPVK_VK_TO_CHAR) & 0x7FFFFFFF;
                        if (ch != 0)
                        {
                            return char.ToUpper((char)ch).ToString();
                        }
                    }
                    return key.ToString();
            }
        }
    }
}
