namespace Ключевое_слово_REF;

class Program
{
    static void Main(string[] args)
    {
        NewRefKeywordFeatures2();
    }
    
    //  Ключевое слово REF
    //  Передача аргументов по ссылке
    
    static void KeywordRef()
    {
        // Ref означает что данные будут копироваться по ссылке, а не по значению
        static void Foo(ref int a)
        {
            a = -5;
        }

        int a = 2;
        
        Foo(ref a); //  Выведется -5
        
        Console.WriteLine(a);
    }
    //  Модификатор ref используется для создания как бы ярлыков и уменьшает использование памяти
    
    //  Новые функции
    //  Ссылочные локальные переменные
    static void NewRefKeywordFeatures()
    {
        int[] arr = { 2, 6, 1 };
        
        ref int b = ref arr[0]; //  Обращаемся к элементу по ссылке

        b = -5; //  Теперь в массиве 0 элемент -5
    }
    // Возвращаемые ссылочные значения
    static void NewRefKeywordFeatures2()
    {
        static ref int Foo(int[] numbers)
        {
            return  ref numbers[0];
        }
        
        int[] arr = { 2, 6, 1 };
        
        ref int b = ref Foo(arr);
        
        b = -5;
    }
}