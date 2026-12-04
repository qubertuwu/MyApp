using System.Net.Http.Headers;

namespace ЗубчатыеМассивы;

class Program
{
    static void Main(string[] args)
    {
        ZubchatMassiv();
    }
    static void ZubchatMassiv()
    {
        //Зубчатые массивы либо ступенчатые

        int[][] myArray = new int[3][];
        myArray[0] = new int[5];
        myArray[1] = new int[2];
        myArray[2] = new int[10];

        Random random = new Random();

        for (int i = 0; i < myArray.Length; i++)
        {
            for (int j = 0; j < myArray[i].Length; j++)
            {
                myArray[i][j] = random.Next(100);
            }
        }

        for (int i = 0; i < myArray.Length; i++)
        {
            for (int j = 0; j < myArray[i].Length; j++)
            {
                System.Console.Write(myArray[i][j] + "\t");
            }
            System.Console.WriteLine();
        }

        Console.ReadLine();
    }
}
