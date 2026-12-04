using System.Net;
using System.Runtime.ConstrainedExecution;

namespace ВложенныеЦиклы;

class Program
{
    static void Main(string[] args)
    {
        Vloz();
    }
    static void Vloz()
    {
        // Цикл который находится в цикле
        for (int i = 1; i < 5; i++)
        {
            System.Console.WriteLine(i);
            for (int j = 1; j <= 3; j++)
            {
                System.Console.WriteLine("\t" + j);
            }
        }
    }
    static void Vloz2()
    {
        //Создание прямоугольника
        Console.Write("Введите высоту прямоугольника: ");
        int height = int.Parse(Console.ReadLine());
        System.Console.Write("Введите длину прямоугольника: ");
        int length = int.Parse(Console.ReadLine());

        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < length; j++)
            {
                System.Console.Write("#");
            }
            System.Console.WriteLine();
        }
    }
    static void VlozDZ()
    {
        //Создание треугольника
        System.Console.Write("Выберете высоту треугольника: ");
        int height = int.Parse(Console.ReadLine());

        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j <= i; j++)
            {
                System.Console.Write("*");
            }
            System.Console.WriteLine();
        }
        System.Console.WriteLine();

        for (int i = 0; i < height; i++)
        {
            for (int j = height; j >= i; j--)
            {
                System.Console.Write("*");
            }
            System.Console.WriteLine();
        }
        System.Console.WriteLine();

        for (int i = 0; i < height; i++)
        {
            for (int j = height; j > i; j--)
            {
                System.Console.Write(" ");
            }
            for (int j = 0; j <= i; j++)
            {
                System.Console.Write("*");
            }
            System.Console.WriteLine();
        }
        System.Console.WriteLine();

        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < i; j++)
            {
                System.Console.Write(" ");
            }
            for (int j = height; j > i; j--)
            {
                System.Console.Write("*");
            }
            System.Console.WriteLine();
        }
    }
    static void VlozDZ2()
    {
        //Создание треугольника Версия 2
        //Сложнее (пробелы ставятся без цикла)
        System.Console.Write("Выберете высоту треугольника: ");
        int height = int.Parse(Console.ReadLine());
        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j <= i; j++)
            {
                System.Console.Write("*");
            }
            System.Console.WriteLine();
        }
        System.Console.WriteLine();
        for (int i = 0; i < height; i++)
        {
            for (int j = height; j > i; j--)
            {
                System.Console.Write("*");
            }
            System.Console.WriteLine();
        }
        System.Console.WriteLine();
        for (int i = 0; i < height; i++)
        {
            Console.CursorLeft = height - i - 1; // Сдвиг курсора по горизонтали
            for (int j = 0; j <= i; j++)
            {
                System.Console.Write("*");
            }
            System.Console.WriteLine();
        }
        System.Console.WriteLine();
        for (int i = 0; i < height; i++)
        {
            Console.CursorLeft = i; // Сдвигаем на 0, 1, 2... пробелов
            for (int j = height; j > i; j--)
            {
                System.Console.Write("*");
            }
            System.Console.WriteLine();
        }
    }
}
