namespace Мои_плюшки;

class Program
{
    static void Main(string[] args)
    {
        Bun3();
    }

    static void Bun1()
    {
        //  Запрос ввода через try.parse + var
        
        Console.WriteLine("Введите число: ");

        int number;

        while (!int.TryParse(Console.ReadLine(), out  number))
        {
            Console.WriteLine("Это не число! Попробуйте еще раз: ");
        }

        Console.WriteLine("Вы ввели число: " + number);
    }

    static void Bun2()
    {
        // Вывод массива
        
        var numbers = new int[] { 1, 2, 3, 4, 5 };

        Console.WriteLine(string.Join(", ", numbers));
        
        // Еще вариант
        
        Array.ForEach(numbers, num => Console.WriteLine(num));
    }

    static void Bun3()
    {
        int score = 85;

        string grade = score switch
        {
            >= 90 => "Отлично",
            >= 75 => "Хорошо",
            >= 50 => "Удовлетворительно",
            _ => "Неудовлетворительно" // Знак подчеркивания — это "все остальные случаи" (default)
        };

        Console.WriteLine(grade); // Выведет: Хорошо
    }

    static void Bun4()
    {
        int[] myArray = { 1, 2, 3, 4, 5 };
        
        // Оставить только те числа x, которые делятся на 5 без остатка и сразу вернуть в int[]
        var resultArray = myArray.Where(x => x % 5 == 0).ToArray();
    }

    static void Bun5()
    {
        int[] myArray = { 1, 2, 3, 4, 5 };
        
        // Превращает двумерную матрицу int[,] в одномерный поток int
        var flatStream = myArray.Cast<int>();
    }

    static void Bun6()
    {
        int[] myArray = { 1, 2, 3, 4, 5 };
        int[,] matrix = 
                    {
                        {2,45,12,52,51},
                        {6,7,8,3,1},
                        {1,5,65,78,13}
                    };
        // Находим максимум в матрице
        var max = matrix.Cast<int>().Max();

        // Находим максимум в обычном одномерном массиве
        var maxInArray = myArray.Max();
    }

    static void Bun7()
    {
        int[,] matrix = 
        {
            {2,45,12,52,51},
            {6,7,8,3,1},
            {1,5,65,78,13}
        };
        
        // Оставить только те числа x, которые делятся на 5 без остатка и сразу вернуть в int[] в двумерном массиве
        var resultArray = matrix.Cast<int>().Where(x => x % 5 == 0).ToArray();
    }

    static void Bun8()
    {
        int[] myArray = { 1, 2, 3, 4, 5 };
        var count = 0;
        foreach (var x in myArray)
        {
            if (x < 0 && x % 1 == 0 && x % 2 != 0)
            {
                count++;
            }
        }
        
        //Тоже самое только через LINQ
        var count1 = myArray.Count(x => x < 0 && x % 1 == 0 && x % 2 != 0);
    }

    static void Bun9()
    {
        // Замена чисел массива в строчку

        int[] arr = { 1, 3, 4, 3, 2, 4 };

        for (int i = 0; i < arr.Length; i++)
        {
            for (int j = 0; j < arr.Length; j++)
            {
                (arr[i], arr[j]) = (arr[j], arr[i]);
            }
        }
    }

    static void Bun10()
    {
        // Создание массива через var
        var numbers = new[] { 10, 20, 30 }; // Обычный массив int
        
        var emptyArray = new int[5]; // Создаст int[] из 5 нулей
    }
}