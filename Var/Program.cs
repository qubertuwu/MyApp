namespace Var;

class Program
{
    static void Main(string[] args)
    {
        Var();
    }
    
    // Ключевое слово var
    // Неявно типизированные локальные переменные
    
    static void Var()
    {
        var t = 5; // Сам заставляет компилятор узнать какой это тип данных
        
        var t2 = "Hello World!";

        var t3 = new float[10];
        
        Console.WriteLine(t3.GetType());
        
        
    }
}