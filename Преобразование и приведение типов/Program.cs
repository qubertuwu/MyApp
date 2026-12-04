namespace Преобразование_и_приведение_типов;

class Program
{
    static void Main(string[] args)
    {
        ConversionAndCasting();
    }

    static void ConversionAndCasting()
    {
        //  Преобразование и приведение примитивных типов
        static void Foo(float value)
        {
            Console.WriteLine(value);
        }

        double a = 5.3;
        
        float b = (float) a;
        
        Foo((float)a);
    }
}