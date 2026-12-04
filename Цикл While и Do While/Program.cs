namespace Цикл;

class Program
{
    static void Main(string[] args)
    {
        While();
    }
    static void While()
    {
        //Пример цикла While
        int count = 0;

        while (count < 10)
        {
            count++;
            System.Console.WriteLine(count);
        }
    }
    static void DoWhile()
    {
        //То же самое что и while но условие идет потом
        int count = 5;

        do
        {
            count++;
            System.Console.WriteLine(count);
        } while (count < 5);
    }

}
