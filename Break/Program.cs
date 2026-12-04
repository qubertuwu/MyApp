namespace Break;

class Program
{
    static void Main(string[] args)
    {
        Break();
    }
    static void Break()
    {
        //Ключевое слово Break
        //Можно прерывать действие любого цикла 
        for (int i = 0; i < 1000; i++)
        {
            //Можно сделать завершение консоли
            string msg = Console.ReadLine();
            if (msg == "exit")
            {
                break;
            }
            System.Console.WriteLine(i);
            // if (i == 10)
            // {
            //     break;
            // }
        }
        
        Console.ReadLine();
    }
}
