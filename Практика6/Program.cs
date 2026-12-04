namespace Практика6;

class Program
{
    static void Main(string[] args)
    {
        Task6();
    }
    static void Task1()
    {
        Console.WriteLine("Таблица квадратов нечетных чисел");
        Console.WriteLine("Число \t Квадрат");

        for (int i = 0; i < 5; i++)
        {
            int number = 2 * i + 1;
            int square = number * number;

            Console.WriteLine($"{number}\t{square}");
        }
    }
    static void Task2()
    {
        Console.WriteLine("Вычисление суммы положительных чисел.");
        Console.Write("Введите количество суммируемых чисел: ");

        int n = int.Parse(Console.ReadLine());

        int sum = 0;

        for (int i = 1; i <= n; i++)
        {
            sum = sum + i;
        }

        Console.WriteLine($"Сумма первых {n} положительных чисел равна {sum}");
    }
    static void Task3()
    {
        Console.WriteLine("Вычисление суммы положительных четных чисел.");
        Console.Write("Введите количество суммируемых чисел: ");

        int n = int.Parse(Console.ReadLine());

        int sum = 0;

        for (int i = 1; i <= n; i++)
        {
            int evenNumber = 2 * i;
            sum = sum + evenNumber;
        }

        Console.WriteLine($"Сумма первых {n} положительных четных чисел равна {sum}");
    }
    static void Task4()
    {
        System.Console.WriteLine("Вычисление суммы членов ряда.");
        System.Console.Write("Введите количество суммируемых членов: ");

        int n = int.Parse(Console.ReadLine());
        double sum = 0;

        for (int i = 1; i <= n; i++)
        {
            sum += 1.0 / i;
        }

        System.Console.WriteLine($"Сумма первых {n} членов ряда равна {sum:F4}");
    }
    static void Task5()
    {
        System.Console.WriteLine("Вычисление факториала.");
        System.Console.Write("Введите число: ");

        int n = int.Parse(Console.ReadLine());
        long factorial = 1;

        for (int i = 1; i <= n; i++)
        {
            factorial *= i;
        }

        System.Console.WriteLine($"Факториал числа {n} равен {factorial}");
    }
    static void Task6()
    {
        System.Console.WriteLine("Таблица степеней двойки");

        int power = 1;
        for (int i = 1; i <= 10; i++)
        {
            power *= 2;
            System.Console.WriteLine($"{i}\t{power}");
        }
    }
    static void Task7()
    {
        Console.WriteLine("Вычисление среднего арифметического последовательности дробных чисел. После ввода каждого числа нажимайте <Enter>.");
        double sum = 0;
        for (int i = 0; i < 5; i++)
        {
            Console.Write("-> ");
            double num = double.Parse(Console.ReadLine());
            sum += num;
        }
        double average = sum / 5;
        Console.WriteLine($"Среднее арифметическое введенной последовательности: {average:F2}");

        Console.WriteLine("Для завершения работы программы нажмите <Enter>.");
        Console.ReadLine();
    }
    static void Task8()
    {
        Console.WriteLine("Вычисление среднего арифметического последовательности дробных чисел.");
        Console.Write("Введите количество чисел последовательности  ");

        int n = int.Parse(Console.ReadLine());
        Console.WriteLine("Вводите последовательность. После ввода каждого числа нажимайте <Enter>");

        double sum = 0;

        for (int i = 0; i < n; i++)
        {
            Console.Write("-> ");
            double num = double.Parse(Console.ReadLine());
            sum += num;
        }
        double average = sum / n;

        Console.WriteLine($"Среднее арифметическое введенной последовательности: {average:F2}");

        Console.WriteLine("Для завершения работы программы нажмите <Enter>.");
        Console.ReadLine();
    }
    static void Task9()
    {
        Random rnd = new Random();

        Console.WriteLine("*** Случайные числа ***");

        double sum = 0;

        for (int i = 0; i < 10; i++)
        {
            int num = rnd.Next(1, 11);
            sum += num;
            Console.Write($"{num}  ");
        }
        double average = sum / 10.0;

        Console.WriteLine($"     сред. арифм. {average:F1}");
    }
    static void Task10()
    {
        Random rnd = new Random();

        Console.WriteLine("*** Случайные числа ***");

        for (int i = 0; i < 3; i++)
        {
            double sum = 0;
            
            for (int col = 0; col < 10; col++)
            {
                int num = rnd.Next(1, 11);
                sum += num;
                Console.Write($"{num}  ");
            }

            double average = sum / 10.0;
            Console.WriteLine($"     сред. арифм. {average:F1}");
        }
    }

}
