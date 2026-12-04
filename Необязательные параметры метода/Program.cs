namespace Необязательные_параметры_метода;

class Program
{
    static void Main(string[] args)
    {
        OptionalMethodParameters();
    }

    static void OptionalMethodParameters()
    {
        //  Необязательные параметры методов

        static int Sum(int a, int b, bool enableLogging = false)
        {
            int result = a + b;

            if (enableLogging)
            {
                Console.WriteLine("Значение переменной а = " + a);
                Console.WriteLine("Значение переменной b = " + b);
                Console.WriteLine("Результат сложения = "  + result);
            }
            return result;
        }

        int result = Sum(5, 2);
    }
}