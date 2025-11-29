using System;

class Program
{
    // Ввод выбора пользователя
    static int Choice()
    {
        Console.WriteLine("Выбери функцию:");
        Console.WriteLine("1 - Факториал");
        Console.WriteLine("2 - Фибоначчи");
        Console.WriteLine("3 - Максимум в массиве");
        Console.Write("Ваш выбор: ");

        string? input = Console.ReadLine();

        if (!int.TryParse(input, out int choice))
        {
            Console.WriteLine("Некорректный ввод, попробуйте ещё раз.");
            return Choice(); // спрашиваем снова
        }

        return choice;
    }

    // 1. Факториал (рекурсия)
    static long Factorial(int n)
    {
        if (n == 0 || n == 1)
            return 1;

        return n * Factorial(n - 1);
    }

    // 2. Фибоначчи (рекурсия)
    static long Fibonacci(int n)
    {
        if (n == 0) return 0;
        if (n == 1) return 1;

        return Fibonacci(n - 1) + Fibonacci(n - 2);
    }

    // 3. Максимум в массиве (рекурсия)
    static int MaxRecursive(int[] arr, int index = 0)
    {
        if (index == arr.Length - 1)
            return arr[index];

        int maxInTail = MaxRecursive(arr, index + 1);
        return arr[index] > maxInTail ? arr[index] : maxInTail;
    }

    static void Main(string[] args)
    {
        int choice = Choice();

        switch (choice)
        {
            case 1:
                Console.Write("Введите n для факториала: ");
                string? input1 = Console.ReadLine();

                if (!int.TryParse(input1, out int n1))
                {
                    Console.WriteLine("Некорректный ввод.");
                    break;
                }

                Console.WriteLine("Factorial({0}) = {1}", n1, Factorial(n1));
                break;

            case 2:
                Console.Write("Введите n для Фибоначчи: ");
                string? input2 = Console.ReadLine();

                if (!int.TryParse(input2, out int n2))
                {
                    Console.WriteLine("Некорректный ввод.");
                    break;
                }

                Console.WriteLine("Fibonacci({0}) = {1}", n2, Fibonacci(n2));
                break;

            case 3:
                int[] numbers = { 3, 1, 4, 1, 5, 9 };
                Console.WriteLine("Max = " + MaxRecursive(numbers));
                break;

            default:
                Console.WriteLine("Неизвестный выбор");
                break;
        }

        Console.WriteLine("Нажмите любую клавишу для выхода...");
        Console.ReadKey();
    }
}
