using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace YMH219_KeyEventLogger
{
    /// <summary>
    /// Kayıtları yerel bir .txt dosyasına yazan sınıf.
    /// Dosya sadece kullanıcı "Kaydet" butonuna basıp yer seçtiğinde oluşturulur;
    /// uygulama kendi kendine hiçbir yere dosya yazmaz ya da veri göndermez.
    /// </summary>
    public static class LogFileWriter
    {
        /// <summary>
        /// Kayıtları dosyaya yazar. Başarılıysa true döner;
        /// hata olursa false döner ve hata mesajını errorMessage'a koyar.
        /// </summary>
        public static bool Save(string path, IEnumerable<KeyRecord> records, KeyStatistics stats, out string errorMessage)
        {
            errorMessage = null;
            try
            {
                // using bloğu, iş bitince (hata olsa bile) dosyanın kapatılmasını garanti eder.
                using (StreamWriter writer = new StreamWriter(path, false, Encoding.UTF8))
                {
                    writer.WriteLine("YMH219 - Key Event Logger kayıtları");
                    writer.WriteLine("Kaydedilme zamanı: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss"));
                    writer.WriteLine("Toplam tuş basışı: " + stats.TotalCount);
                    writer.WriteLine(new string('-', 50));

                    foreach (KeyRecord record in records)
                    {
                        writer.WriteLine(record.ToString());
                    }
                }
                return true;
            }
            catch (UnauthorizedAccessException)
            {
                errorMessage = "Bu klasöre yazma izniniz yok. Lütfen başka bir klasör seçin.";
            }
            catch (DirectoryNotFoundException)
            {
                errorMessage = "Seçilen klasör bulunamadı.";
            }
            catch (IOException ex)
            {
                errorMessage = "Dosya yazılırken hata oluştu (dosya başka bir programda açık olabilir):\n" + ex.Message;
            }
            return false;
        }
    }
}
