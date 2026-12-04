namespace Оператор_условного_NULL;

class Program
{
    static void Main(string[] args)
    {
        ConditionalNullOperator();
    }

    static void ConditionalNullOperator()
    {
        //  Оператор условного NULL ?.

        //  Если в массиве null то будет 0, а не ошибка
        
        static int[] GetArray()
        {
            int[] myArray = null;
            return myArray;
        }

        int[] myArray = GetArray();

        Console.WriteLine("Сумма элементов массива " + (myArray?.Sum() ?? 0)); // Можно использовать с объединением
    }
}