namespace Оператор_присваиваия_объединения_со_знначением_NULL;

class Program
{
    static void Main(string[] args)
    {
        NullAssignmentOperator2();
    }

    static void NullAssignmentOperator()
    {
        // Оператор присваивания объединения со значением NULL ??=
        //  Это типо проверки если значение ноль то будет выводиться ошибка тип
        string str = null;
        
        str ??= string.Empty;

        Console.WriteLine("Колличество символов в строке" + str.Length);
    }

    static void NullAssignmentOperator2()
    {
        
        static int[] GetArray()
        {
            int[] myArray = null;
            
            return myArray;
        }
        int[] myArray = GetArray();

        myArray ??= new int[0];

        Console.WriteLine("Колличество элементов в массиве " + myArray.Length);
    }
}