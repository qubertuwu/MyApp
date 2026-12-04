namespace Continue;

class Program
{
    static void Main(string[] args)
    {
        Continue2();
    }
    static void Continue1()
    {
        //Используется для пропуска значения в циклах
        //Писать в if
        for (int i = 0; i < 10; i++)
        {
            if (i == 3)
            {
                continue;
            }
        }
    }
    static void Continue2()
    {
        int i = 0;
        while (i < 5)
        {
            i++; //Правильно 
            if (i == 3)
            {
                continue; //Ошибка! i навсегда останется равным 3, и цикл зациклится.
            }
            //i++; // Неправильно нужно писать перед Continue
            System.Console.WriteLine(i);  
        }
    
    }
}
