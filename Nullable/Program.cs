namespace Nullable;

class Program
{
    static void Main(string[] args)
    {
        // Null-совместимые значимые типы (Nullable)
        Nullabe3();
    }

    static void Nullabe()
    {
        string str = null;

        //int a = null;

        DateTime? dateTime = null; // Значимый тип может хранить null
    }

    static void Nullabe2()
    {
        int? i = null;

        Console.WriteLine(i == null); //True

        Console.WriteLine(i.HasValue); //False потому что не было присвоено значение

        Console.WriteLine(i.GetValueOrDefault()); // 0; Возвращается дефолтное значение

        Console.WriteLine(i.GetValueOrDefault(3)); // 3; Указали значение которое должно вернуться

        Console.WriteLine(i ?? 55); // 55; оператор объединения с null (проверяет на null и возвращает значение из правой части)

        Console.WriteLine(i.Value); // InvalidOperationException; Перед обращением надо проверять чтоб не было равно null
    }

    static void Nullabe3()
    {
        int a = 5;
        
        int? b = 22; // Если будет null то в результате будет null
        
        int? result = a + b;
        
        Console.WriteLine(result);

        Console.WriteLine(a == b);

        Console.WriteLine(a > b);
        
        Console.WriteLine(a < b);
    }
}