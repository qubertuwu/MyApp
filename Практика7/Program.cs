namespace Практика7;

class Program
{
    static void Main(string[] args)
    {
        Task7();
    }
    static void Task1()
    {
        Console.WriteLine("Задание 1, практика 7.");
        Console.WriteLine("Нахождение натуральных чисел в диапазоне.");
        Console.WriteLine("Введите два числа, обозначающие начало и конец диапазона. После ввода каждого числа нажимайте <Enter>.");

        int a = int.Parse(Console.ReadLine());

        int b = int.Parse(Console.ReadLine());

        int count = 0;

        for (int i = a; i <= b; i++)
        {
            if (i < 2) continue;

            bool isPrime = true;

            for (int j = 2; j * j <= i; j++)
            {
                if (i % j == 0)
                {
                    isPrime = false;
                    break;
                }
            }
            if (isPrime)
            {
                count++;
            }
        }
        Console.WriteLine($"Количество натуральных чисел в диапазоне от {a} до {b} – {count}.");
    }
    static void Task2()
    {
        Console.WriteLine("Задание 2, практика 7.");
        Console.WriteLine("Введите число n. После ввода нажмите <Enter>.");

        int n = int.Parse(Console.ReadLine());

        int sum = 0;

        for (int i = 0; i <= n; i++)
        {
            for (int j = 0; j <= n; j++)
            {
                sum += i * i - 2 * j;
            }
        }
        Console.WriteLine($"Результат программы - {sum}");
    }
    static void Task3()
    {
        Console.WriteLine("Задание 3, практика 7.");
        Console.WriteLine("Введите число n. После ввода нажмите <Enter>.");

        int n = int.Parse(Console.ReadLine());
        double sum = 0;

        for (int i = 0; i <= n; i++)
        {
            double sign = (i % 2 == 0) ? 1.0 : -1.0;

            for (int j = i; j <= n; j++)
            {
                sum += sign * j / n;
            }
        }
        Console.WriteLine($"Результат программы – {sum:F6}");
    }
    static void Task4()
    {
        Console.WriteLine("Задание 3, практика 7.");
        Console.WriteLine("Введите число n и число x. После ввода нажмите <Enter>.");

        int n = int.Parse(Console.ReadLine());

        double x = double.Parse(Console.ReadLine());
        double sum = 0;

        for (int i = 1; i <= n; i++)
        {
            for (int j = i; j <= n; j++)
            {
                sum += (x + i) / j;
            }
        }
        Console.WriteLine($"Результат программы – {sum:F6}");
    }
    static void Task5()
    {
        Console.WriteLine("Задание 5, практика 7.");
        Console.WriteLine("Возможные варианты покупки скота:");

        for (int bulls = 0; bulls <= 10; bulls++)
        {

            for (int cows = 0; cows <= 20; cows++)
            {
                int calves = 100 - bulls - cows;

                if (calves >= 0 && (10 * bulls + 5 * cows + 0.5 * calves == 100))
                {
                    Console.WriteLine($"Быков: {bulls}, Коров: {cows}, Телят: {calves}");
                }
            }
        }
    }
    static void Task6()
    {
        Console.WriteLine("Задание 6, практика 7.");
        Console.WriteLine("Таблица умножения:");

        for (int i = 1; i <= 9; i++)
        {

            for (int j = 1; j <= 9; j++)
            {
                Console.Write($"{i * j,4}");
            }
            Console.WriteLine();
        }
    }
    static void Task7()
    {
        Console.WriteLine("Задание 7, практика 7.");
        Console.WriteLine("Норма витамина C: 90 мг.\n");
        Console.WriteLine("1. Если употреблять только один продукт:");
        Console.WriteLine($"Свекла: {90.0 / 10 * 100} г");
        Console.WriteLine($"Капуста квашеная: {90.0 / 30 * 100} г");
        Console.WriteLine($"Лимон: {90.0 / 40 * 100} г");
        Console.WriteLine($"Яблоки: {90.0 / 10 * 100} г");
        Console.WriteLine("\n2. Примеры комбинаций продуктов (порциями по 100 г) для ровно 90 мг:");
        int count = 0;
       
        for (int beets = 0; beets <= 9; beets++)             
        {
            for (int cabbage = 0; cabbage <= 3; cabbage++)   
            {
                for (int lemon = 0; lemon <= 2; lemon++)     
                {
                    for (int apples = 0; apples <= 9; apples++) 
                    {
                        if (beets * 10 + cabbage * 30 + lemon * 40 + apples * 10 == 90)
                        {
                            count++;
                            
                            if (count <= 5)
                            {
                                Console.WriteLine($"Вариант {count}: Свекла {beets * 100}г, Капуста {cabbage * 100}г, Лимон {lemon * 100}г, Яблоки {apples * 100}г");
                            }
                        }
                    }
                }
            }
        }
        Console.WriteLine($"... всего возможных комбинаций: {count}");
    }
}
