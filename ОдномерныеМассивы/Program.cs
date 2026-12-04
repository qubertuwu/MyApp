namespace ОдномерныеМассивы;

class Program
{
    static void Main(string[] args)
    {
        MassivInFact();
    }
    static void Massiv()
    {
        //Массивы
        //Одномерные массивы
        // Тип_элементов_массива [] имя_массива;

        int[] myArray;
        myArray = new int[5];//Создание массива

        myArray[1] = 3;

        myArray[0] = 10;

        int a = myArray[0];

        System.Console.WriteLine();

        Console.ReadLine();
    }
    static void Massiv2()
    {
        int[] myArray;
        myArray = new int[5];

        //myArray.Length Выводит колличество массивов

        System.Console.WriteLine(myArray.Length);
    }
    static void MassivIniс() //Способы инициализации массива
    {
        //1 способ

        // int[] myArray;
        // myArray = new int[5];
        // myArray[1] = 5;

        //2 способ

        //int[] myArray = new int[5] { 5, 6, 9, 7, 8 }; // Через запятую указываются сразу все элементы (если указать не все то будет ошибка)

        // 3 способ (имба)

        //int[] myArray = new int[] { 5, 4, 3, 5, 6, 3 }; // Будет создано сколько сколько я укажу элементов

        //int[] myArray = new [] { 5, 4, 3, 5, 6, 3 }; // Можно не указывать тип элемента

        //int[] myArray = { 5, 4, 3, 5, 6, 3 }; //Можно указывать только элементы

        // 4 способ

        //int[] myArray = Enumerable.Repeat(5, 10).ToArray(); // Создаст 10 элементов со значением 5

        int[] myArray = Enumerable.Range(4, 5).ToArray(); // 5 элементов будет считаться с 4 (0=4,1=5,2=6 и т.д)

        Console.ReadLine();
    }
    static void MassivCikl() //Массивы и циклы | Перебор массива
    {
        //Вывод массива
        int[] myArray = { 10, 3, 2, 55 };

        for (int i = 0; i < myArray.Length; i++)
        {
            System.Console.WriteLine(myArray[i]);
        }

        Console.ReadLine();
    }
    static void MassivInFact() // Как работает массив на самом деле
    {
        int[] myArray = { 111, 10, 4, 99, 111, 64, 77, 4, 10, 5 };

        // Больший или меньший элемент массива

        //Min (меньший элемент) Max (больший элемент)

        //int result = myArray.Max();

        //Можно писать сразу в CWL

        System.Console.WriteLine(myArray.Min());

        //Сумма массива

        System.Console.WriteLine(myArray.Sum());

        //Проверка четности и счет суммы

        System.Console.WriteLine(myArray.Where(i => i % 2 == 0).Sum());

        //Самое маленькое нечетное число

        System.Console.WriteLine(myArray.Where(i => i % 2 != 0).Min());

        //Найти уникальный массив и поместить его в другой

        int[] result = myArray.Distinct().ToArray();

        //Отсортировать массивы по возрастанию

        int[] result2 = myArray.OrderBy(i => i).ToArray();

        //Отсортировать массивы по убыванию

        int[] result3 = myArray.OrderByDescending(i => i).ToArray();

        //Сортировка через Array

        Array.Sort(myArray);

        //Поиск элемента через Array (к примеру меньше 70)

        Array.Find(myArray, i => i < 70); //Поиск с начала
        Array.FindLast(myArray, i => i < 70); //Поиск с конца
        int[] result4 = Array.FindAll(myArray, i => i < 70); //Выводит все элементы в другой массив (которые меньше 70)
        int result5 = Array.FindIndex(myArray, i => i == 77); //Выводит в каком элементе находится индекс

        // Элементы в обратном порядке

        Array.Reverse(myArray);

        //Поиск элемента через линкью 

        int[] result6 = myArray.Where(i => i < 70).ToArray();
        int result7 = myArray.Where(i => i < 70).First();
        int result8 = myArray.Where(i => i < 0).FirstOrDefault();

        Console.ReadLine();
    }
}