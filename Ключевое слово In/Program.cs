using System.Diagnostics;

namespace Ключевое_слово_In;

class Program
{
    static void Main(string[] args)
    {
        KeywordInBenchmark();
    }

    static void KeywordIn()
    {
        //Ключевое слово in
        static void Foo(in int value)
        {
            Console.WriteLine(value);
            //value = 5;
        }

        int a = 5;
        
        Foo(a);
    }
    // In очень быстрый и его нельзя изменять в методе
    struct Point
    {
        public float x;
        public float y;
        public float z;
    }

    static void KeywordInBenchmark()
    {
        static void Foo(Point value)
        {
            
        }

        static void Bar(in Point value)
        {
            
        }
        
        Point a = new Point();
        
        Stopwatch sw = Stopwatch.StartNew();

        for (int i = 0; i < int.MaxValue; i++) 
        {
            Foo(a);
        }
        sw.Stop();
        Console.WriteLine("Foo " + sw.ElapsedMilliseconds);
        sw.Restart();

        for (int i = 0; i < int.MaxValue; i++)
        {
            Bar(a);
        }
        
        sw.Stop();
        Console.WriteLine("Bar " + sw.ElapsedMilliseconds);
    }
}