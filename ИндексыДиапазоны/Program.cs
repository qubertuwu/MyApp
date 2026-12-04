using System.Globalization;

namespace ИндексыДиапазоны;

class Program
{
    static void Main(string[] args)
    {
        IndexDiapazString();
    }
    static void IndexDiapaz()
    {
        // Индексы и диапазоны
        int[] myArray = { 2, 10, 5, 6, 77, 89, 1 };

        System.Console.WriteLine(myArray[^1]); //Первый элемент с конца

        int[] myArray2 = myArray[1..4]; //Вывод диапазона элементов
    }
    static void Index()
    {
        int[] myArray = { 2, 10, 5, 6, 77, 89, 1 };

        Index myIndex = new System.Index(3, true); //^3

        System.Console.WriteLine(myArray[myIndex]);
        System.Console.WriteLine($"value {myIndex.Value} isFgomEnd {myIndex.IsFromEnd}");
    }
    static void Range()
    {
        int[] myArray = { 2, 10, 5, 6, 77, 89, 1 };

        Range myRange = new Range(1, 4); //1..4
        Range myRange3 = ^4..^1;

        int[] myArray2 = myArray[myRange];
    }
    static void IndexDiapazString()
    {
        //Индексы и диапазоны в строках
        string str = "Hello World !!! =)";

        System.Console.WriteLine(str[^1]);
    }

    static void Foreach()
    {
        //Конвертация и др. цикла Foreach

        int[] myArray = { 2, 8, 22, 53, 13, 55, 77, 123 };

        //Извлечение второго элемента с конца
        System.Console.WriteLine(myArray[^2]);
        System.Console.WriteLine();

        //Примеры извлечений диапазонов элементов массива с выводом на консоль
        foreach (var item in myArray[..4])
            System.Console.Write($"{item}");

        System.Console.WriteLine("\n");

        foreach (var item in myArray[4..])
            System.Console.Write($"{item}");
        System.Console.WriteLine("\n");

        foreach (var item in myArray[5..7])
            System.Console.Write($"{item}");
        System.Console.WriteLine("\n");
    }
}
