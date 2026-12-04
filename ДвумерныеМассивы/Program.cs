namespace ДвумерныеМассивы;

class Program
{
    static void Main(string[] args)
    {
        FillingDvuMassivRnd2();
    }
    static void DvuMassivTeor()
    {
        //Многомерные массивы

        //Двумерный Прямоугольный массив

        //Аналогия с морским боем только вместо а1,б3 и т.д индексы (0,0) (3,5) и т.д
    }
    static void DvuMassiv()
    {
        //Инициализация

        //Обращение к элементам двумерного массива

        //тип_данных [,] имя_массива;

        int[,] myArray = new int[3, 5];

        myArray[0, 2] = 99;

        System.Console.WriteLine(myArray[0, 2]);
    }
    static void DvuMassivInic()
    {
        //Способы инициализации

        int[,] myArray =
        {
            {2,45,12,52,51},
            {6,7,8,3,1},
            {1,5,65,78,13}
        };

        System.Console.WriteLine(myArray[0, 2]);
    }
    static void DvuMassivСonclusion()
    {
        //Вывод двумерного массива

        int[,] myArray =
        {
            {2,45,12,52,51},
            {6,7,8,3,1},
            {1,5,65,78,13},
            {6,3,151,5,65}
        };

        foreach (var item in myArray)
        {
            System.Console.WriteLine(item);
        }

    }
    static void DvuMassivСonclusion2()
    {
        //Вывод двумерного массива Матрицей

        int[,] myArray =
        {
            {2,45,12,52,51},
            {6,7,8,3,1},
            {1,5,65,78,13},
            {6,3,151,5,65},
            {5,1,3,54,65,}
        };

        //System.Console.WriteLine(myArray.GetLength(0)); Колличество элементов в выбранном измерении
        //System.Console.WriteLine(myArray.Rank); Колличество измерений в массиве

        //int height = myArray.GetLength(0);
        //int width = myArray.GetLength(1);

        for (int y = 0; y < myArray.GetLength(0); y++)
        {
            for (int x = 0; x < myArray.GetLength(1); x++)
            {
                System.Console.Write(myArray[y, x] + "\t");
            }
            System.Console.WriteLine();
        }
    }
    static void FillingDvuMassiv()
    {
        //Заполнение двумерного массива случайными числами

        int[,] myArray = new int[10, 6];

        Random random = new Random();

        for (int y = 0; y < myArray.GetLength(0); y++)
        {
            for (int x = 0; x < myArray.GetLength(1); x++)
            {
                myArray[y, x] = random.Next(100);
            }
        }

        for (int y = 0; y < myArray.GetLength(0); y++)
        {
            for (int x = 0; x < myArray.GetLength(1); x++)
            {
                System.Console.Write(myArray[y, x] + "\t");
            }
            System.Console.WriteLine();
        }
    }
    static void FillingDvuMassivRnd()
    {
        //Заполнение двумерного массива с клавиатуры

        int[,] myArray = new int[2, 3];


        for (int y = 0; y < myArray.GetLength(0); y++)
        {
            for (int x = 0; x < myArray.GetLength(1); x++)
            {
                System.Console.WriteLine("Y: " + y + " X: " + x);
                myArray[y, x] = int.Parse(Console.ReadLine());
            }
        }
        System.Console.WriteLine();
        for (int y = 0; y < myArray.GetLength(0); y++)
        {
            for (int x = 0; x < myArray.GetLength(1); x++)
            {
                System.Console.Write(myArray[y, x] + "\t");
            }
            System.Console.WriteLine();
        }
        Console.ReadLine();
    }
        static void FillingDvuMassivRnd2()
    {
        //Заполнения массива буквами с клавиатуры

        String[,] myArray = new string[2, 3];


        for (int y = 0; y < myArray.GetLength(0); y++)
        {
            for (int x = 0; x < myArray.GetLength(1); x++)
            {
                System.Console.WriteLine("Y: " + y + " X: " + x);
                myArray[y, x] = Console.ReadLine();
            }
        }
        System.Console.WriteLine();
        for (int y = 0; y < myArray.GetLength(0); y++)
        {
            for (int x = 0; x < myArray.GetLength(1); x++)
            {
                System.Console.Write(myArray[y, x] + "\t");
            }
            System.Console.WriteLine();
        }
        Console.ReadLine();
    }
    
}
