using System.Diagnostics;
using System.Text.Json.Serialization;

namespace Enum;

class Program
{
    static void Main(string[] args)
    {
        Enum5();
    }

    static void Enum1()
    {
        while (true)
        {
            ConsoleKey key = Console.ReadKey().Key;
            
            int keyCode = (int)key;

            Console.WriteLine($"\tEnum {key}\tKey Code {keyCode}");

            if (key == ConsoleKey.Enter)
            {
                Console.WriteLine("Вы нажали enter!");
                break;
            }
        }
    }
    
    enum DayOfWeek : byte //    Указали тип данных который использует enum
    {
        Monday = 1,
        Tuesday,
        Wednesday,
        Thursday,
        Friday,
        Saturday,
        Sunday
    }

    static void Enum2()
    {
        // <summary>
        // получаем следующий день
        // </summary>
        // <param name = "day"></param>
        // <returns></returns>
        
        static DayOfWeek GetNextDay(DayOfWeek day)
        {
            if (day < DayOfWeek.Sunday)
                return day + 1;
            
            return DayOfWeek.Monday;
        }
        
        DayOfWeek day = DayOfWeek.Monday;

        Console.WriteLine(System.Enum.GetUnderlyingType(typeof(DayOfWeek)));
        
        Console.WriteLine(day);
        
        Console.WriteLine((int)day); // Приводим DayOfWeek к int

        Console.WriteLine((DayOfWeek)3); // приводим int к DayOfWeek
        
        DayOfWeek nextDay = GetNextDay(day);
        Console.WriteLine(nextDay);
    }

    static void Enum3()
    {
        DayOfWeek day;

        byte value = 5;
        
        day = (DayOfWeek)value;

        if (System.Enum.IsDefined(typeof(DayOfWeek), value))
            day = (DayOfWeek)value; // Приводим  int к DayOfWeek
        else
            throw new Exception("Invalid DayOfWeek value");
        
        Console.WriteLine(day);
    }
    
    enum Color
    {
        Red,
        Green,
        Blue,
        Yellow,
        Orange,
        Purple
    }

    static void Enum4()
    {
        var values = System.Enum.GetValues(typeof(Color));
        
        foreach (var value in values)
            Console.WriteLine(value);
    }

    static void Enum5()
    {
        var str = Console.ReadLine();
        Color color = (Color)System.Enum.Parse(typeof(Color), str, ignoreCase: true); // Парсинг Enum
        Console.WriteLine(color);

        switch (color)
        {
            case Color.Red:
                break;
            case Color.Blue:
                break;
            default:
                break;
        }
    }
}