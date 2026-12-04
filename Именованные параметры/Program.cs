namespace Именованные_параметры;

class Program
{
    static void Main(string[] args)
    {
        NamedParameters();
    }

    static void NamedParameters()
    {
        //  Именованные параметры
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
        int result = Sum(b: 5, a: 2);

        
        int firstValue = 5;
        int secondValue = 2;
        
        int resultat = Sum(b: firstValue, a: secondValue, enableLogging: true);
    }
}