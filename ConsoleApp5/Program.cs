using System;
using System.Collections.Generic;

class RandomNumberGenerator
{
    static void Main(string[] args)
    {
        Random random = new Random();
        List<int> history = new List<int>();

        Console.WriteLine("Генератор случайных чисел с историей.");

        // Ввод минимального и максимального значения
        Console.Write("Введите минимальное значение: ");
        int minValue = Convert.ToInt32(Console.ReadLine());

        Console.Write("Введите максимальное значение: ");
        int maxValue = Convert.ToInt32(Console.ReadLine());

        // Проверка корректности диапазона
        if (minValue >= maxValue)
        {
            Console.WriteLine("Ошибка: Минимальное значение должно быть меньше максимального.");
            return;
        }

        while (true)
        {
            // Генерация случайного числа
            int randomNumber = random.Next(minValue, maxValue + 1);
            history.Add(randomNumber);

            // Вывод результата
            Console.WriteLine($"Сгенерированное число: {randomNumber}");
            Console.WriteLine("История генераций: " + string.Join(", ", history));

            // Запрос на продолжение
            Console.Write("Хотите сгенерировать еще одно число? (да/нет): ");
            string response = Console.ReadLine().ToLower();

            if (response != "да")
            {
                break;
            }
        }

        Console.WriteLine("Спасибо за использование генератора случайных чисел!");
    }
}
