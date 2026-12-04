namespace ЦиклFor;

class Program
{
    static void Main(string[] args)
    {
        For6();
    }
    static void For()
    {
        //Пример цикла for
        for (int i = 0; i < 10; i++)
        {
            System.Console.WriteLine(i);
        }
    }
    static void For2()
    {
        //Если убрать все значения то цикл будет бесконечным
        for (; ; )
        {
            System.Console.WriteLine("for");
            System.Threading.Thread.Sleep(300);
            break;
        }
        
        Console.ReadLine();
    }
    static void For3()
    {
        //Первое значение можно убрать и так же суммировать циклы
        int i = 0;

        for (; i < 3; i++)
        {
            System.Console.WriteLine("for_1 "+i);
        }
        for (; i < 5; i++)
        {
            System.Console.WriteLine("for_2 "+i);
        }
        Console.ReadLine();
    }
    static void For4()
    {
        //Инкримент можно выносить из скобок и менять его местоположение
        for (int i = 0; i < 5;)
        {
            i++; //Будет с 1 начинаться
            System.Console.WriteLine(i);
            i++; //Будет с 0 начинаться
        }
        Console.ReadLine();
        
    }
    static void For5()
    {
        //Несколько переменных в цикле
        for (int i = 0, j = 5; i < 10 && j < 12; i++, j++)
        {
            System.Console.WriteLine("i " +i);
            System.Console.WriteLine("j "+ j);
        }
    }
    static void For6()
    {
        //Выполнение в обратную сторону
        int i = int.Parse(Console.ReadLine());
        for (; i >= 0; i--)
        {
            System.Console.WriteLine(i);
        }
        Console.ReadLine();
    }
}
