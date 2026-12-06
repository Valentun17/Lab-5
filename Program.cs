using System;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;

// Демонстрація / ручна перевірка розв'язку каті "Crack the PIN".
// Запуск у Visual Studio (F5) або в терміналі: dotnet run
public static class Program
{
    public static void Main()
    {
        // Кілька PIN-ів для перевірки: беремо PIN, рахуємо його MD5,
        // а потім перевіряємо, що Kata.Crack відновлює вихідний PIN із хешу.
        string[] samplePins = { "00000", "00042", "12345", "54321", "99999" };

        Console.WriteLine("=== Crack the PIN — перевірка brute force (MD5) ===\n");

        foreach (string pin in samplePins)
        {
            string hash = Md5(pin);

            var sw = Stopwatch.StartNew();
            string cracked = Kata.Crack(hash);
            sw.Stop();

            bool ok = cracked == pin;
            Console.WriteLine($"PIN={pin}  hash={hash}");
            Console.WriteLine($"  -> знайдено: {cracked}  [{(ok ? "OK" : "ПОМИЛКА")}]  за {sw.ElapsedMilliseconds} мс\n");
        }

        Console.WriteLine("Готово.");
    }

    // Допоміжна функція: MD5 рядка у вигляді hex (нижній регістр).
    private static string Md5(string text)
    {
        using (MD5 md5 = MD5.Create())
        {
            byte[] bytes = md5.ComputeHash(Encoding.UTF8.GetBytes(text));
            var sb = new StringBuilder(bytes.Length * 2);
            foreach (byte b in bytes)
            {
                sb.Append(b.ToString("x2"));
            }
            return sb.ToString();
        }
    }
}
