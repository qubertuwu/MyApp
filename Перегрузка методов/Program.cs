namespace Перегрузка_методов;

class Program
{
    static void Main(string[] args)
    {
        Overload();
    }
    //  Описание метода
    /// <summary>
    /// Возвращает сумму двух целых чисел
    /// </summary>
    /// <param name="a"></param>
    /// <param name="b"></param>
    /// <returns></returns>
    static int Sum(int a, int b)
    {
        return a + b;
    }
    static int Sum(int a, int b, int c)
    {
        return a + b + c;
    }

    static double Sum(double a, double b)
    {
        return a + b;
    }
    
    static void Overload()
    {
        double result = Sum(2.5, 5.3);
        int result2 = Sum(2, 10);
        int result3 = Sum(4, 10, 16);
        
        Console.WriteLine(result);
        Console.WriteLine(result2);
        Console.WriteLine(result3);
    }
}