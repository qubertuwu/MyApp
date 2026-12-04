namespace Область_Видимости;

class Program
{
    static void Main(string[] args)
    {
        Score();
    }

    static void Score()
    {
        //Область видимости, или контекст переменной
        //Конфликты областей видимости
        
        for (int i = 0; i < 10; i++)
        {
            i++;
        }
         
    }
}