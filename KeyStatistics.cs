using System.Collections.Generic;
using System.Linq;

namespace YMH219_KeyEventLogger
{
    /// <summary>
    /// Toplam tuş sayısını ve hangi tuşa kaç kez basıldığını tutan sınıf.
    /// (Föydeki isteğe bağlı geliştirme: "en sık kullanılan tuşlar")
    /// </summary>
    public class KeyStatistics
    {
        // Anahtar: tuş adı, Değer: kaç kez basıldığı
        private readonly Dictionary<string, int> counts = new Dictionary<string, int>();

        public int TotalCount { get; private set; }

        public void Count(string keyName)
        {
            TotalCount++;
            int current;
            counts.TryGetValue(keyName, out current);
            counts[keyName] = current + 1;
        }

        public void Reset()
        {
            TotalCount = 0;
            counts.Clear();
        }

        /// <summary>En çok basılan tuşları büyükten küçüğe sıralı döndürür.</summary>
        public List<KeyValuePair<string, int>> GetTopKeys(int count)
        {
            return counts.OrderByDescending(pair => pair.Value)
                         .ThenBy(pair => pair.Key)
                         .Take(count)
                         .ToList();
        }
    }
}
