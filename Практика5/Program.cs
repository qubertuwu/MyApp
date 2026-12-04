namespace Практика5;

class Program
{
    static void Main(string[] args)
    {
        Task10();
    }
    static void Task1()
    {
        System.Console.WriteLine("Число \t Квадрат");

        int number = 3;
        int count = 0;

        while (count <= 4)
        {
            System.Console.WriteLine($"{number} \t {number * number}");
            number += 2;
            count++;
        }
    }
    static void Task2()
    {
        Console.WriteLine("Определение максимального числа последовательности положительных чисел.");
        Console.WriteLine("Вводите после стрелки числа. Для завершения ввода введите ноль.");

        int maxNumber = 0;
        int inputNumber;

        do
        {
            Console.Write("-> ");
            inputNumber = int.Parse(Console.ReadLine());

            if (inputNumber > maxNumber)
            {
                maxNumber = inputNumber;
            }
        }
        while (inputNumber != 0);
        Console.WriteLine($"Максимальное число: {maxNumber}.");
    }
    static void Task3()
    {
        System.Console.WriteLine("Введите целое число и нажмите <Enter>");

        int integer = int.Parse(Console.ReadLine());
        int count = 0;
        int i = 1;

        while (i < integer)
        {
            if (integer % i == 0)
            {
                count++;
            }
            i++;
        }
        if (count == 0)
        {
            Console.WriteLine($"{integer} - простое число.");
        }
        else
        {
            Console.WriteLine($"{integer} - не простое число.");
        }
    }
    static void Task4()
    {
        System.Console.WriteLine("Таблица степеней двойки");
        int i = 0;
        int j = 1;

        while (i <= 10)
        {
            System.Console.WriteLine($"{i,4} {j,8}");
            i++;
            j *= 2;
        }
    }
    static void Task5()
    {
        System.Console.WriteLine("X \t Y");
        double x = -2;

        while (x <= 2)
        {
            double y = -2.4 * x * x + 5 * x - 3;
            System.Console.WriteLine($"{x:F2} \t {y:F2}");
            x += 0.5;
        }
    }
    static void Task6()
    {
        Console.WriteLine("Проверка умения складывать и вычитать числа.");
        Console.WriteLine("После примера введите ответ и нажмите <Enter>");

        Random rnd = new Random();

        int count = 0;
        int prav = 0;

        while (count < 10)
        {
            int a = rnd.Next(1, 101);
            int b = rnd.Next(1, 101);

            if (a < b)
            {
                int temp = a;
                a = b;
                b = temp;
            }
            Console.Write($"{a} - {b} = ");

            int otvet = int.Parse(Console.ReadLine());
            int pravilno = a - b;

            if (otvet == pravilno)
            {
                prav++;
            }
            else
            {
                Console.WriteLine($"Вы ошиблись! {a} - {b} = {pravilno}");
            }
            count++;
        }

        Console.WriteLine($"\nПравильных ответов: {prav}");

        if (prav == 10)
            Console.WriteLine("Оценка: Отлично.");

        else if (prav >= 8)
            Console.WriteLine("Оценка: Хорошо.");

        else if (prav >= 6)
            Console.WriteLine("Оценка: Удовлетворительно.");

        else
            Console.WriteLine("Оценка: Плохо.");
    }
    static void Task7()
    {
        for (int i = 0; i < 4; i++)
        {
            for (int k = 0; k < 4; k++)
            {
                System.Console.Write("*  ");
            }
            System.Console.WriteLine();
            for (int j = 0; j < 4; j++)
            {
                System.Console.Write("  *");
            }
            System.Console.WriteLine();
        }
    }
    static void Task8()
    {
        Console.WriteLine("X\tY");
        double x = -4;
        while (x <= 4)
        {
            double y = Math.Abs(x);
            Console.WriteLine($"{x}\t{y}");
            x += 0.5;
        }
    }
    static void Task9()
    {
        Console.WriteLine("X\tY");
        double x = -4;
        while (x <= 4)
        {
            if (x == 0)
            {
                Console.WriteLine($"{x}\tне определена");
            }
            else
            {
                double y = Math.Abs(x + 2) / (x * x);
                Console.WriteLine($"{x}\t{Math.Round(y, 2)}");
            }
            x += 0.5;
        }
    }
    static void Task10()
    {
        Console.WriteLine("Введите цену одного килограмма и нажмите <Enter>");

        double cena = double.Parse(Console.ReadLine());

        Console.WriteLine("Вес, г\tСтоимость, руб.");

        int ves = 100;

        while (ves <= 1000)
        {
            double stoimost = cena * (ves / 1000.0);

            Console.WriteLine($"{ves}\t{Math.Round(stoimost, 2)}");

            ves += 100;
        }
    }
    static void Task11()
    {
        Console.WriteLine("Вводите числа (для конца введите 0):");

        double sum = 0;
        int count = 0;
        double n;

        do
        {
            n = double.Parse(Console.ReadLine());

            if (n > 0)
            {
                sum += n;
                count++;
            }
        }
        while (n != 0);

        Console.WriteLine($"Сумма чисел: {sum}");

        if (count > 0)
        {
            double srednee = sum / count;
            Console.WriteLine($"Среднее арифметическое: {Math.Round(srednee, 2)}");
        }
    }
    static void Task12()
    {
        Console.WriteLine("*** Случайные числа ***");

        Random rnd = new Random();

        int count = 0;
        int sum = 0;

        while (count < 10)
        {
            int num = rnd.Next(1, 11);

            Console.Write(num + "  ");

            sum += num;

            count++;
        }

        double srednee = sum / 10.0;
        Console.WriteLine($"    сред. арифм. {srednee}");
    }
    static void Task13()
    {
        Console.Write("Введите целое число: ");

        int n = int.Parse(Console.ReadLine());
        long f = 1;
        int i = 1;

        while (i <= n)
        {
            f *= i;
            i++;
        }
        Console.WriteLine($"Факториал числа {n} равен {f}");
    }
    static void Task14()
    {
        Console.Write("Введите количество слагаемых: ");

        int n = int.Parse(Console.ReadLine());
        int sum = 0;
        int chislo = 1;
        int count = 0;

        while (count < n)
        {
            sum += chislo;
            chislo += 2;
            count++;
        }
        Console.WriteLine($"Сумма первых {n} членов ряда равна {sum}");
    }
    static void Task15()
    {
        Console.Write("Введите количество слагаемых: ");

        int n = int.Parse(Console.ReadLine());
        double sum = 0;
        int i = 1;
        
        while (i <= n)
        {
            sum += 1.0 / i; 
            i++;
        }
        Console.WriteLine($"Сумма первых {n} членов ряда равна {Math.Round(sum, 4)}");
    }

}
