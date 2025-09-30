using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Сокращение дроби");

        Console.Write("Введите числитель (неотрицательное число): ");
        int numerator = int.Parse(Console.ReadLine());

        Console.Write("Введите знаменатель (положительное число): ");
        int denominator = int.Parse(Console.ReadLine());

        if (numerator < 0 || denominator <= 0)
        {
            Console.WriteLine("Ошибка: числитель должен быть неотрицательным, знаменатель - положительным");
            return;
        }

        int gcd = GCD(numerator, denominator);
        int simplifiedNumerator = numerator / gcd;
        int simplifiedDenominator = denominator / gcd;

        Console.WriteLine($"Исходная дробь: {numerator}/{denominator}");
        Console.WriteLine($"Сокращенная дробь: {simplifiedNumerator}/{simplifiedDenominator}");

        if (simplifiedNumerator == 0)
            Console.WriteLine("Дробь равна 0");
        else if (simplifiedNumerator == simplifiedDenominator)
            Console.WriteLine("Дробь равна 1");
        else if (simplifiedNumerator > simplifiedDenominator)
        {
            int wholePart = simplifiedNumerator / simplifiedDenominator;
            int remainder = simplifiedNumerator % simplifiedDenominator;
            Console.WriteLine($"В виде смешанной дроби: {wholePart} {remainder}/{simplifiedDenominator}");
        }
    }

    // Функция для вычисления НОД (алгоритм Евклида)
    static int GCD(int a, int b)
    {
        while (b != 0)
        {
            int temp = b;
            b = a % b;
            a = temp;
        }
        return a;
    }
}