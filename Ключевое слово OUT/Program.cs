namespace Ключевое_слово_OUT;

class Program
{
    static void Main(string[] args)
    {
        OutKeyword();
    }

    static void OutKeyword()
    {
        //Ключевое слово out
        //Разница между ref и out

        static void Foo(ref int value)
        {
            Console.WriteLine(value);
        }

        static void Bar(out int value)
        {
            // В out обязательно должно быть присваеивание значения к телу метода
            value = 5;
            Console.WriteLine(value);
        }
            
        //int a; // Ошибки не будет так как значение присвоено в методе
        
        Bar(out int a); //Сокращенная версия
        
        //  Применение out
        string str = Console.ReadLine();
        
        int.TryParse(str, out int result);

        Console.WriteLine(result);
    }

    static void OutKeyword2()
    {
        //Ключевое слово out в C# нужно для того, чтобы метод мог вернуть больше одного значения (или когда обычной функции не хватает одного return).
        // Обычно метод может вернуть через return только что-то одно. Но иногда нужно получить и сам результат операции, и понять, удалось ли её выполнить
        
        string text = "123";

        // Мы передаем числовую переменную 'result', которую еще даже не заполнили
        if (int.TryParse(text, out int result)) 
        {
            Console.WriteLine($"Успех! Число: {result}");
        } 
        else 
        {
            Console.WriteLine("Не получилось сделать число из текста.");
        }
    }
}