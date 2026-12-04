namespace Оператор_объединения_с_NULL;

class Program
{
    static void Main(string[] args)
    {
        NullCoalescingOperator();
    }

    static void NullCoalescingOperator()
    {
        string str = null;

        string result;

        if (str == null)
        {
            result = "Нет данных";
        }
        else
        {
            result = str;
        }

        Console.WriteLine(result);
    }

    static void NullCoalescingOperator2()
    {
        // Оператор объединения ??
        // Замена тому что выше
        
        // Проверяет на null и возвращает значение из правой части
        
        string str = null;

        Console.WriteLine(str ?? "Нет данных ");
    }

    static void NullCoalescingOperator3()
    {
        string str = "Test";
        
        string result = str ?? string.Empty;

        Console.WriteLine("Количество символов в строке" + result.Length);
    }
}