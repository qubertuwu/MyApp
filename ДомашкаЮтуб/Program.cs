using System.ComponentModel.DataAnnotations;
using System.Security;

namespace ДомашкаЮтуб;

class Program
{
    static void Main(string[] args)
    {
        Zadanie15();
    }
    static void Zadanie1()
    {
        //Среднее арифмитическое чисел
        Console.WriteLine("Напишите два числа");
        double x = double.Parse(Console.ReadLine( ));
        double y = double.Parse(Console.ReadLine());

        double average = (x + y) / 2;

        System.Console.WriteLine("Среднее арифмитическое = " + average);
    }
    static void Zadanie2()
    {
        //Сумма и произведение чисел
        System.Console.WriteLine("Введите 3 числа: ");
        int x = int.Parse(Console.ReadLine());
        int y = int.Parse(Console.ReadLine());
        int z = int.Parse(Console.ReadLine());
        
        int summ = x + y + z;
        int proiz = x * y * z;

        System.Console.WriteLine("Сумма чисел = " + summ);
        System.Console.WriteLine("Произведение чисел = " + proiz);
    }
    static void Zadanie3()
    {
        //Конвертер валют (легкий)
        double UsdToRub = 66.29;
        double UsdToUah = 27.24;

        System.Console.WriteLine("Введите сумму в USD");

        double USD = double.Parse(Console.ReadLine());

        System.Console.WriteLine(USD + " в RUB " + USD * UsdToRub);
        System.Console.WriteLine(USD + " в UAH " + USD * UsdToUah);
    }
    static void Zadanie4()
    {
        //Проверка на четность и не четность числа
        System.Console.WriteLine("Напишите число: ");
        int a = int.Parse(Console.ReadLine());

        if (a % 2 == 0)
        {
            System.Console.WriteLine($"Число {a} четное");
        }
        else
        {
            System.Console.WriteLine($"Число {a} не четное");
        }
    }
    static void Zadanie5()
    {
        //Подсчет четных и нечетных чисел
        uint x = 0; //Нечетные
        uint y = 0; //Четные

        System.Console.WriteLine("Введите диапазон чисел");

        System.Console.WriteLine("Первое число: ");
        int per = int.Parse(Console.ReadLine());

        System.Console.WriteLine("Последнее число");
        int pos = int.Parse(Console.ReadLine());

        while (per < pos)
        {
            if (per % 2 == 0)
            {
                y++;
            }
            else
            {
                x++;
            }
            per++;
        }
        System.Console.WriteLine("Колличество четных чисел: " + y);
        System.Console.WriteLine("Колличество нечетных чисел: " + x);
        Console.ReadLine();
    }
        static void Zadanie6()
    {
        //Создание треугольника
        System.Console.Write("Выберете высоту треугольника: ");
        int height = int.Parse(Console.ReadLine());

        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j <= i; j++)
            {
                System.Console.Write("*");
            }
            System.Console.WriteLine();
        }
        System.Console.WriteLine();

        for (int i = 0; i < height; i++)
        {
            for (int j = height; j >= i; j--)
            {
                System.Console.Write("*");
            }
            System.Console.WriteLine();
        }
        System.Console.WriteLine();

        for (int i = 0; i < height; i++)
        {
            for (int j = height; j > i; j--)
            {
                System.Console.Write(" ");
            }
            for (int j = 0; j <= i; j++)
            {
                System.Console.Write("*");
            }
            System.Console.WriteLine();
        }
        System.Console.WriteLine();

        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < i; j++)
            {
                System.Console.Write(" ");
            }
            for (int j = height; j > i; j--)
            {
                System.Console.Write("*");
            }
            System.Console.WriteLine();
        }
    }
    static void Zadanie6B()
    {
        //Создание треугольника Версия 2
        //Сложнее (пробелы ставятся без цикла)
        System.Console.Write("Выберете высоту треугольника: ");
        int height = int.Parse(Console.ReadLine());
        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j <= i; j++)
            {
                System.Console.Write("*");
            }
            System.Console.WriteLine();
        }
        System.Console.WriteLine();
        for (int i = 0; i < height; i++)
        {
            for (int j = height; j > i; j--)
            {
                System.Console.Write("*");
            }
            System.Console.WriteLine();
        }
        System.Console.WriteLine();
        for (int i = 0; i < height; i++)
        {
            Console.CursorLeft = height - i - 1; // Сдвиг курсора по горизонтали
            for (int j = 0; j <= i; j++)
            {
                System.Console.Write("*");
            }
            System.Console.WriteLine();
        }
        System.Console.WriteLine();
        for (int i = 0; i < height; i++)
        {
            Console.CursorLeft = i; // Сдвигаем на 0, 1, 2... пробелов
            for (int j = height; j > i; j--)
            {
                System.Console.Write("*");
            }
            System.Console.WriteLine();
        }
    }
    static void Zadanie7()
    {
        System.Console.WriteLine("Введите количество элементов");
        int elementCount = int.Parse(Console.ReadLine());

        int[] myArray = new int[elementCount];

        for (int i = 0; i < myArray.Length; i++)
        {
            System.Console.WriteLine($"Введите элемент под индексом {i}");
            myArray[i] = int.Parse(Console.ReadLine());
        }
        System.Console.WriteLine("Вывод массива в обратном порядке");
        for (int i = myArray.Length - 1; i >= 0; i--)
        {
            System.Console.WriteLine(myArray[i]);
        }
        System.Console.WriteLine("Сумма массивов");

        int result = 0;

        for (int i = 0; i < myArray.Length; i++)
        {
            if (myArray[i] % 2 == 0)
            {
                result += myArray[i];
            }
        }
        System.Console.WriteLine(result);

        System.Console.WriteLine("Наименьший элемент массива");

        int minValue = myArray[0];

        for (int i = 0; i < myArray.Length; i++)
        {
            if (myArray[i] < minValue)
            {
                minValue = myArray[i];
            }
        }
        System.Console.WriteLine(minValue);
        Console.ReadLine();
    }
    static void Zadanie8()
    {
        // Написать метод который выводит на экран строку.
        // Символы из которых состоит сторка и их количество вводятся пользователем.

        System.Console.WriteLine("Введите символ: ");
        string symbol = Console.ReadLine();

        System.Console.WriteLine("Введите колличество символов: ");
        uint SymbolsCount = uint.Parse(Console.ReadLine());

        PrintLine(symbol, SymbolsCount);

        Console.ReadLine();

        static void PrintLine(string symbol, uint SymbolsCount)
        {
            for (int i = 0; i < SymbolsCount; i++)
            {
                System.Console.Write(symbol);
            }
        }
    }
    static void Zadanie8B()
    {
        // Написать метод который выводит на экран строку.
        // Символы из которых состоит сторка и их количество вводятся пользователем.
        // Через char

        System.Console.WriteLine("Введите символ: ");
        char symbol = Console.ReadKey().KeyChar;

        System.Console.WriteLine("Введите колличество символов: ");
        uint SymbolsCount = uint.Parse(Console.ReadLine());

        PrintLine(symbol, SymbolsCount);

        Console.ReadLine();

        static void PrintLine(char symbol, uint SymbolsCount)
        {
            for (int i = 0; i < SymbolsCount; i++)
            {
                System.Console.Write(symbol);
            }
        }
    }
    static void Zadanie9()
    {
        // Написать метод для поиска индекса элемента массива (тип элементов в массиве - int)
        // Метод должен вернуть индекс первого найденного элемента (если он будет найдет)

        static int IndexOf(int [] array, int value)
        {
            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] == value)
                {
                    return i;
                }
            }
            return -1;
        }

        static int[] GetRandomArray(uint length,int minValue, int maxValue)
        {
            int[] myArray = new int[length];

            Random rnd = new Random();

            for (int i = 0; i < myArray.Length; i++)
            {
                myArray[i] = rnd.Next(minValue, maxValue);
            }

            return myArray;
        }

        System.Console.WriteLine("Введите колличество элементов: ");
        uint NumberElements = uint.Parse(Console.ReadLine());

        System.Console.WriteLine("Введите минимальное значение и максимальное: ");
        int maxValue = int.Parse(Console.ReadLine());
        int minValue = int.Parse(Console.ReadLine());

        int[] myArray = GetRandomArray(NumberElements, maxValue, minValue);

        for (int i = 0; i < myArray.Length; i++)
        {
            System.Console.Write(myArray[i]+ "\t");
        }

        System.Console.WriteLine("Введите искомое число");

        int vvod = int.Parse(Console.ReadLine());

        int result = IndexOf(myArray, vvod);

        System.Console.WriteLine(result);
    }

    static void Zadanie10()
    {
        // Метод изменяющий количество элементов в массиве
        static void Resize(ref int[] array, int size)
        {
            int[] newArray = new int[size];

            for (int i = 0; i < array.Length && i < newArray.Length; i++)
                newArray[i] = array[i];
            
            array = newArray;
        }
        int[] myArray = { 1, 4, 6 };
        
        Resize(ref myArray, 2);
    }

    static void Zadanie10B()
    {
        // Метод изменяющий колличество элементов в массиве с любым типом данных
        static void Resize<T>(ref T[] array, int size)
        {
            T[] newArray = new T[size];

            for (int i = 0; i < array.Length && i < newArray.Length; i++)
                newArray[i] = array[i];
            
            array = newArray;
        }
        int[] myArray = { 1, 4, 6 };
        
        Resize(ref myArray, 2);
    }

    static void Zadanie11()
    {
        //  Методы для добавления элемента в начало массива,
        //  в конец массива и по указаному индексу.
        static void Insert(ref int[] array, int value, int index)
        {
            int[] newArray = new int[array.Length + 1];
            
            newArray[index] = value;
            
            for (int i = 0; i < index; i++)
                newArray[i] = array[i];

            for (int i = index; i < array.Length; i++)
                newArray[i + 1] = array[i];
            
            array = newArray;
        }

        static void AddFirst(ref int[] array, int value)
        {
            Insert(ref array, value, 0);
        }

        static void AddToTheEnd(ref int[] array, int value)
        {
            Insert(ref array, value, array.Length);
        }
        int[] myArray = { 1, 4, 6, 2 };
        AddToTheEnd(ref myArray, 213);
    }

    static void Zadanie12()
    {
        // Написать метод для удаления первого элемента массива,
        // последнего элемента массива
        // и элемента по указаннмоу индексу
        static void Removal(ref int[] array, int index)
        {
            int[] newArray = new int[array.Length - 1];
            
            for (int i = 0; i < index; i++)
                newArray[i] = array[i];

            for (int i = index + 1; i < array.Length; i++)
                newArray[i - 1] = array[i];
            array = newArray;
        }
        static void AddFirst(ref int[] array)
        {
            Removal(ref array, 0);
        }

        static void AddToTheEnd(ref int[] array)
        {
            Removal(ref array, array.Length - 1);
        }

        int[] myArray = { 1, 4, 6, 2 };
        AddToTheEnd(ref myArray);
    }

    static void Zadanie13()
    {
        //  Вывод массива с помощью рекурсии

        static void ArrayOutput(int[] array, int i = 0)
        {
            if (i < array.Length)
            {
                Console.Write(array[i] + "\t");
                ArrayOutput(array, i + 1);
            }
            
        }
        int[] myArray = { 1, 4, 6, 2 };
        ArrayOutput(myArray);
    }

    static void Zadanie14()
    {
        //  Вычисление суммы элементов массива
        static int SumOfArrayElements(int[] array, int i = 0)
        {
            if (i >= array.Length)
                return 0;
            
            return array[i] + SumOfArrayElements(array, i + 1);
        }
        int[] myArray = { 1, 4, 6, 2 };
        int result = SumOfArrayElements(myArray);
        Console.WriteLine(result);
    }

    static void Zadanie15()
    {
        //  Найти сумму цифр числа с помощью рекурсии
        //  561 = 12

        static int SumOfDigits(int Number)
        {
            if (Number < 10)
                return Number;
            
            int digit = Number % 10;
            int nextNumber = Number / 10;
            
            return digit + SumOfDigits(nextNumber);
        }

        int Number = 561;
        
        int result = SumOfDigits(Number);
    }

    static void Zadanie15B()
    {
        //  Найти сумму цифр числа с помощью рекурсии 
        //  Сокращенная версия
        static int SumOfDigits(int Number)
        {
            if (Number < 10)
                return Number;
            return Number % 10 + SumOfDigits(Number / 10);
        }
        int Number = 561;
        int result = SumOfDigits(Number);
    }

    static void Zadanie15C()
    {
        //  Найти сумму цифр числа с помощью рекурсии 
        // То же самое, но через цикл
        static int SumOfDigits(int Number)
        {
            int result = 0;
            while (Number > 0)
            {
                result += Number % 10;
                Number = Number / 10;
            }
            return result;
        }
        int Number = 561;
        int result = SumOfDigits(Number);
    }
}
