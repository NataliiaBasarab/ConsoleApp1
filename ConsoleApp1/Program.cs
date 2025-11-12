using System;

class Program
{
    static void Main()
    {
        // 1️⃣ Перевірка, чи можуть два числа бути днем і місяцем
        Console.WriteLine("Введіть два цілих числа (number1 та number2):");
        int number1 = int.Parse(Console.ReadLine());
        int number2 = int.Parse(Console.ReadLine());

        bool isDay = number1 >= 1 && number1 <= 31;
        bool isMonth = number2 >= 1 && number2 <= 12;

        if (isDay && isMonth)
            Console.WriteLine($"{number1} та {number2} можуть бути днем і місяцем.");
        else
            Console.WriteLine($"{number1} та {number2} не можуть бути днем і місяцем.");

        // 2️⃣ Отримати перші два знаки після коми та обчислити їх суму
        Console.WriteLine("\nВведіть дійсне число:");
        double number = double.Parse(Console.ReadLine());

        int first = (int)(number * 10) % 10;
        int second = (int)(number * 100) % 10;
        int sum = first + second;

        Console.WriteLine($"{number} -> {first}+{second}={sum}");

        // 3️⃣ Привітання залежно від часу доби
        Console.WriteLine("\nВведіть годину (0-23):");
        int h = int.Parse(Console.ReadLine());

        if (h >= 5 && h < 12)
            Console.WriteLine("Доброго ранку!");
        else if (h >= 12 && h < 18)
            Console.WriteLine("Добрий день!");
        else if (h >= 18 && h < 23)
            Console.WriteLine("Добрий вечір!");
        else
            Console.WriteLine("Доброї ночі!");

        // 4️⃣ Знайти max і min з трьох чисел
        Console.WriteLine("\nВведіть три цілих числа:");
        int a = int.Parse(Console.ReadLine());
        int b = int.Parse(Console.ReadLine());
        int c = int.Parse(Console.ReadLine());

        int max = Math.Max(a, Math.Max(b, c));
        int min = Math.Min(a, Math.Min(b, c));

        Console.WriteLine($"Максимальне: {max}, Мінімальне: {min}");

        // 5️⃣ Площа прямокутника
        Console.WriteLine("\nВведіть довжину і ширину прямокутника:");
        double length = double.Parse(Console.ReadLine());
        double width = double.Parse(Console.ReadLine());
        double area = length * width;

        Console.WriteLine($"Площа прямокутника: {area}");

        // 6️⃣ Перевірка на парність
        Console.WriteLine("\nВведіть ціле число:");
        int n = int.Parse(Console.ReadLine());

        if (n % 2 == 0)
            Console.WriteLine($"{n} — парне число.");
        else
            Console.WriteLine($"{n} — непарне число.");

        // 7️⃣ Перетворення температури
        Console.WriteLine("\nВведіть температуру у градусах Цельсія:");
        double celsius = double.Parse(Console.ReadLine());
        double fahrenheit = (celsius * 9 / 5) + 32;
        Console.WriteLine($"{celsius}°C = {fahrenheit}°F");

        // 8️⃣ Сума перших n натуральних чисел
        Console.WriteLine("\nВведіть n:");
        int num = int.Parse(Console.ReadLine());
        int sumNat = num * (num + 1) / 2;
        Console.WriteLine($"Сума перших {num} натуральних чисел = {sumNat}");
    }
}

