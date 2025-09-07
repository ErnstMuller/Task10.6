using System;


class Program
{
    static void Main()
    {
        Console.WriteLine("Число с максимальным количеством делителей");
        Console.Write("Введите начало интервала a: ");
        int a = int.Parse(Console.ReadLine());
        Console.Write("Введите конец интервала b: ");
        int b = int.Parse(Console.ReadLine());

        if (a >= b)
        {
            Console.WriteLine("a должно быть меньше b");
            return;
        }

        if (a <= 0 || b <= 0)
        {
            Console.WriteLine("Числа должны быть натуральными (больше 0)");
            return;
        }

        int maxDivisors = 0;
        int numberWithMaxDivisors = a;
        var numbersWithMaxDivisors = new System.Collections.Generic.List<int>();

        for (int i = a; i <= b; i++)
        {
            int divisorCount = CountDivisors(i);
            if (divisorCount > maxDivisors)
            {
                maxDivisors = divisorCount;
                numberWithMaxDivisors = i;
                numbersWithMaxDivisors.Clear();
                numbersWithMaxDivisors.Add(i);
            }
            else if (divisorCount == maxDivisors)
            {
                numbersWithMaxDivisors.Add(i);
            }
        }

        Console.WriteLine($"Число(а) с максимальным количеством делителей ({maxDivisors}):");
        foreach (var num in numbersWithMaxDivisors)
        {
            Console.WriteLine($"{num} (делители: {string.Join(", ", GetDivisors(num))})");
        }
    }

    static int CountDivisors(int number)
    {
        if (number == 1) return 1;

        int count = 2;
        for (int i = 2; i <= Math.Sqrt(number); i++)
        {
            if (number % i == 0)
            {
                count++;
                if (i != number / i)
                    count++;
            }
        }
        return count;
    }

    static int[] GetDivisors(int number)
    {
        var divisors = new System.Collections.Generic.List<int>();
        divisors.Add(1);

        for (int i = 2; i <= number; i++)
        {
            if (number % i == 0)
                divisors.Add(i);
        }

        return divisors.ToArray();
    }
}