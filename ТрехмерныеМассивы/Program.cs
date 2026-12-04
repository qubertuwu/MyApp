using System.IO.Compression;

namespace ТрехмерныеМассивы;

class Program
{
    static void Main(string[] args)
    {
        ThreeDimensionalArrays4();
    }
    static void ThreeDimensionalArrays()
    {
        //Трехмерные и более массивы
        int[,,] myArray =
        {
            {
                {2,3,5},
                {69,7,4}
            },
            {
                {4,31,24},
                {69,7,33}
            },
            {
                {4,21,5},
                {9,12,4}
            }
        };

        Console.ReadLine();
    }
    static void ThreeDimensionalArrays2()
    {
        //Заполнение трехмерного массива случайными числами

        Random rnd = new Random();

        int[,,] myArray = new int[4, 3, 5];

        for (int i = 0; i < myArray.GetLength(0); i++)
        {
            for (int j = 0; j < myArray.GetLength(1); j++)
            {
                for (int k = 0; k < myArray.GetLength(2); k++)
                {
                    myArray[i, j, k] = rnd.Next(100);
                }
            }
        }

        for (int i = 0; i < myArray.GetLength(0); i++)
        {
            for (int j = 0; j < myArray.GetLength(1); j++)
            {
                for (int k = 0; k < myArray.GetLength(2); k++)
                {
                    System.Console.Write(myArray[i, j, k] + "\t");
                }
                System.Console.WriteLine();
            }
            System.Console.WriteLine();
        }
    }
    static void ThreeDimensionalArrays3()
    {
        //Заполнение трехмерного массива с клавиатуры

        int[,,] myArray = new int[2, 3, 4];

        for (int i = 0; i < myArray.GetLength(0); i++)
        {
            for (int j = 0; j < myArray.GetLength(1); j++)
            {
                for (int k = 0; k < myArray.GetLength(2); k++)
                {
                    System.Console.WriteLine("Страницы:" + i + "Строки:" + j + "Столбцы:" + k);
                    myArray[i, j, k] = int.Parse(Console.ReadLine());
                }
            }
        }

        for (int i = 0; i < myArray.GetLength(0); i++)
        {
            for (int j = 0; j < myArray.GetLength(1); j++)
            {
                for (int k = 0; k < myArray.GetLength(2); k++)
                {
                    System.Console.Write(myArray[i, j, k] + "\t");
                }
                System.Console.WriteLine();
            }
            System.Console.WriteLine();
        }
    }
    static void ThreeDimensionalArrays4()
    {
        //Трехмерный зубчатый массив

        Random random = new Random();

        int[][][] myArray = new int[random.Next(3, 6)][][];

        for (int i = 0; i < myArray.Length; i++)
        {
            myArray[i] = new int[random.Next(2, 6)][];

            for (int j = 0; j < myArray[i].Length; j++)
            {
                myArray[i][j] = new int[random.Next(2, 6)];

                for (int k = 0; k < myArray[i][j].Length; k++)
                {
                    myArray[i][j][k] = random.Next(100);
                }
            }

        }

        for (int i = 0; i < myArray.Length; i++)
        {
            System.Console.WriteLine("Page №: " + (i + 1));

            for (int j = 0; j < myArray[i].Length; j++)
            {
                for (int k = 0; k < myArray[i][j].Length; k++)
                {
                    System.Console.Write(myArray[i][j][k] + "\t");
                }
                System.Console.WriteLine();
            }
            System.Console.WriteLine();
        }
    }
}
