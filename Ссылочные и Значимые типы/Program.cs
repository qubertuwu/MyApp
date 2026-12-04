namespace Ссылочные_и_Значимые_типы;

class Program
{
    static void Main(string[] args)
    {
        ReferenceAndVlueTypes();
    }

    static void ReferenceAndVlueTypes()
    {
        //  Ссылочные (reference type) и значимые (value types) типы
        
        //  Стек (stack) и куча (heap)
    }

    static void ReferenceAndVlueTypes2()
    {
        //  Это одно и тоже

        int a = 5; //  Стек

        System.Int32 b = 5;
    }
    static void ReferenceAndVlueTypes3()
    {
        Random rnd = new Random(); // Куча
    }

    static void ReferenceAndVlueTypes4()
    {
        int[] myArray = new int[10];
    }

    static void ReferenceAndVlueTypes5()
    {
        //ConsoleKey  Это enum
    }

    static void ReferenceAndVlueTypes6()
    {
        {
            int a = 2;
            // При выходе из области видимости память сразу очищается
        }
    }

    static void ReferenceAndVlueTypes7()
    {
        {
            int[] myArray = new int[10];
            // Память занята пока не очистит ее сборщик мусора
        }
    }

    static void ReferenceAndVlueTypes8()
    {
        //  Выведется 1
        static void Foo(int a)
        {
            a = 5;
        }
        
        int a = 1;

        Foo(a);

        Console.WriteLine(a);
    }

    static void ReferenceAndVlueTypes9()
    {
        //  Выведется 5
        static void Bar(int[] arr)
        {
            arr[0] = 5;
        }
        
        int []a = new int [1];
        
        a[0] = 1;
        
        Bar(a);
        
        Console.WriteLine(a[0]);
    }
}