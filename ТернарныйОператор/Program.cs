namespace ТернарныйОператор;

class Program
{
    static void Main(string[] args)
    {
        Ternar();
    }
    static void Unar()
    {
        //Унарный оператор = один операндум
        int a = 0;

        a++; // Операндум (инкримент)
    }
    static void Binar()
    {
        //Бинарный оператор = два операндума
        int a = 0;
        int b = 0;

        int c = a + b; // Операндум (+)
    }
    static void Ternar()
    {
        //Тернарный оператор = три операндума
        //[первый операнд - условие] ? [второй операнд if_true] : [третий операнд if_false] - синтаксис

        //Проверка пароля
        bool accessAllowed;

        string storedPassword = "qwerty";
        string enteredPassword = Console.ReadLine();

        // if (enteredPassword == storedPassword)
        // {
        //     accessAllowed = true;
        // }
        // else
        // {
        //     accessAllowed = false;
        // }

        accessAllowed = enteredPassword == storedPassword ? true : false;

        System.Console.WriteLine(accessAllowed);

        Console.ReadLine();
    }
    static void Ternar2()
    {
        int inputData = int.Parse(Console.ReadLine());

        int outputData = (inputData < 0) ? 0 : inputData;

        System.Console.WriteLine(outputData);
    }
}
