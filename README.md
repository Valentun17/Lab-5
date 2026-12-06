# Crack the PIN — лабораторна (хеш-функції, brute force)

Розв'язок каті [Crack the PIN](https://www.codewars.com/kata/5efae11e2d12df00331f91a6) (Codewars, 6 kyu).

## Умова
Дано MD5-хеш п'ятизначного PIN-коду у вигляді рядка. Потрібно методом повного
перебору (brute force) знайти вихідний PIN і повернути його рядком.

Хешування — одностороння операція: за хешем неможливо напряму відновити вхідні дані.
Єдиний спосіб — перебрати всі можливі варіанти, захешувати кожен і порівняти з
потрібним хешем. Тут перебираються всі комбінації від `00000` до `99999`.

## Розв'язок
Файл [`Kata.cs`](Kata.cs):

```csharp
public static string Crack(string hash)
{
    using (MD5 md5 = MD5.Create())
    {
        for (int i = 0; i <= 99999; i++)
        {
            string pin = i.ToString("D5");                 // 42 -> "00042"
            byte[] bytes = md5.ComputeHash(Encoding.UTF8.GetBytes(pin));
            if (ToHex(bytes) == hash) return pin;           // збіг — PIN знайдено
        }
    }
    return null;
}
```

У .NET MD5 вже вбудований у `System.Security.Cryptography`.

## Запуск
Visual Studio: відкрити папку / `CrackThePin.csproj` і натиснути **F5**.

Термінал:
```
dotnet run -c Release
```

[`Program.cs`](Program.cs) перевіряє кілька PIN-ів: рахує їхній MD5, потім відновлює
PIN із хешу й вимірює час.

## Висновок лабораторної
Для 5 цифр — лише 100 000 варіантів, повний перебір триває частки секунди.
Кожна додана цифра множить кількість варіантів на 10, а якщо дозволити ще й літери
та символи, простір зростає експоненційно — і brute force швидко стає
непрактичним. Тому довгі паролі + захист від перебору на боці сервера критично важливі.

## Публікація на GitHub
```
git init
git add .
git commit -m "Crack the PIN kata solution"
git branch -M main
git remote add origin https://github.com/<ваш-логін>/<назва-репозиторію>.git
git push -u origin main
```
