namespace ФункцииМетоды;

class Program
{
    static void Main(string[] args)
    {
        FunctionsMethods2();
    }
    static void FunctionsMethods()
    {
        //Функции и методы

        //   модификаторы тип_возвращаемого_значения название_метода(параметры)
        //   {
        //      тело метода
        //   }
    }
    static void PrintResult(int result)
    {
        System.Console.WriteLine("Результат сложения: " + result);
    }
    static int Sum(int a, int b)
    {
        return a + b;
    }

    static void FunctionsMethods2()
    {
        int a, b, c;

        a = int.Parse(Console.ReadLine());
        b = int.Parse(Console.ReadLine());

        c = Sum(a, b);

        PrintResult(c);

    }
}
