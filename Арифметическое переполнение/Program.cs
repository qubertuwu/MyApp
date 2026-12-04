using System.Globalization;

namespace Арифметическое_переполнение;

class Program
{
    static void Main(string[] args)
    {
        ArithmeticOverflow();
    }

    static void ArithmeticOverflow()
    {
        byte aggression = 1;

        byte denocracyModifier = 2;

        checked //проверка на переполнение
        {
            aggression = (byte)(aggression + denocracyModifier); //сужающее преобразование данных
        }

        Console.WriteLine(aggression);
    }

    static void ArithmeticB()
    {
        byte aggression = 1;
        
        byte denocracyModifier = 2;

        try
        {
            aggression = (byte)(aggression + denocracyModifier);
            Console.WriteLine(aggression);
        }
        catch (OverflowException)
        {
            Console.WriteLine("Ошибка переполения");
        }
    }
}