using System;
using System.Security.Cryptography;
using System.Text;

// Розв'язок каті "Crack the PIN" (Codewars, 6 kyu)
// https://www.codewars.com/kata/5efae11e2d12df00331f91a6
//
// Дано MD5-хеш (рядок) від п'ятизначного PIN-коду.
// Треба повним перебором (brute force) знайти цей PIN і повернути його рядком.
public class Kata
{
    public static string Crack(string hash)
    {
        // Хеш у Codewars у нижньому регістрі — приводимо, щоб порівняння було надійним.
        hash = hash.Trim().ToLowerInvariant();

        using (MD5 md5 = MD5.Create())
        {
            // Повний перебір усіх комбінацій від "00000" до "99999".
            for (int i = 0; i <= 99999; i++)
            {
                // "D5" доповнює число нулями зліва до 5 цифр: 42 -> "00042".
                string pin = i.ToString("D5");

                // Хешуємо кандидата алгоритмом MD5.
                byte[] bytes = md5.ComputeHash(Encoding.UTF8.GetBytes(pin));

                // Перетворюємо масив байтів у hex-рядок (нижній регістр).
                if (ToHex(bytes) == hash)
                {
                    return pin; // Знайшли — PIN підійшов.
                }
            }
        }

        // Якщо дійшли сюди — жодна комбінація не підійшла (у коректних тестах не станеться).
        return null;
    }

    private static string ToHex(byte[] bytes)
    {
        var sb = new StringBuilder(bytes.Length * 2);
        foreach (byte b in bytes)
        {
            sb.Append(b.ToString("x2")); // x2 = два hex-символи в нижньому регістрі.
        }
        return sb.ToString();
    }
}
