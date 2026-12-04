
using System.Globalization;
using System.Reflection;

namespace Разбор;

class Program
{
    static void Main(string[] args)
    {
        Main9B(); 
    }
    static void Main2()
    {
        //Конвертация точки в запятую через Parse
        string str = "5";

        NumberFormatInfo numberFormatInfo = new NumberFormatInfo()
        {
          NumberDecimalSeparator = "."  
        };

        double a = double.Parse(str, numberFormatInfo);
    }
    static void Main3()
    {
        //Конвертация через Convert.(Тип в который конвертировать) 
        //Так же конвертация точки в запятую
        string str = "1.9";

        NumberFormatInfo numberFormatInfo = new NumberFormatInfo()
        {
          NumberDecimalSeparator = "."  
        };

        double a = Convert.ToInt32(str, numberFormatInfo);
    }
    static void Main4()
    {
        //Конвертация Convert.(Тип в который конвертировать) + try,catch (Ошибка при неправильном наборе)
        string str = "5,9fsdfjsdkf";
        try
        {
            int a = Convert.ToInt32(str);
            System.Console.WriteLine("Успешная конвертация");
        }
        catch (Exception)
        {
            System.Console.WriteLine("Ошибка при ковертации");
        }
    }    
    static void Main4A()
    {
        //Конвертация Parse + try,catch (Ошибка при неправильном наборе)
        string str = "5,9fsdfjsdkf";
        try
        {
            int a = int.Parse(str);
            System.Console.WriteLine("Успешная конвертация");
        }
        catch (Exception)
        {
            System.Console.WriteLine("Ошибка при ковертации");
        }
    }
    static void Main4B()
    {
        //Конвертация TryParse + if,else (Ошибка при неправильном наборе)
        string str = "1";

        int a;

        bool result = int.TryParse(str, out a);

        if (result)
        {
            System.Console.WriteLine("Операция успешна, значение = " + a);
        }
        else
        {
            System.Console.WriteLine("Не удалось конвертировать!");
        }
    }
    static void Main5()
    {
        //Возможность преобразование "а" из int в double
       int a = 2;

       int b = 5;

       double result = (double) a / b; //Само преобразование
       System.Console.WriteLine(result); 
    }
    static void Main6()
    {
        //Операция инкримента (увеличивает на 1)
        int a = 0;
        
        ++a; //Префиксная (стоит до переменной)
        a++; //Инкримент; Постфиксная (стоит после переменой)
        
        System.Console.WriteLine(a);
    }
    static void Main6A()
    {
        //Операция декримента (уменьшает на 1)
        int a = 0;

        a--; //Декримент
        a--; //Операции можно сумировать
        
        System.Console.WriteLine(a);
    }
    static void MainB()
    {
        int a = 0;
        //Постфиксная и префиксная форма нужна для приоритета операции
        System.Console.WriteLine(a++); //Не выведется 1
        System.Console.WriteLine(++a); //Выведется 1
    }
    static void Main7()
    {
        //Конструкция логического выбора if else

        bool isInfected = false; 

        if (isInfected)
        {
            System.Console.WriteLine("Персонаж инфицирован!");
        }
        else
        {
            System.Console.WriteLine("Персонаж здоров!");
        }
    }
    static void Main7A()
    {
        int a = int.Parse(Console.ReadLine());

        if (a >= 10)
        {
            System.Console.WriteLine(a + " Больше 10");
        }
        else
        {
            System.Console.WriteLine(a + " Меньше 10");
        }
    }
    static void Main8()
    {
        //Логические оператор "!" - не
        bool isInfected = false; 

        if (!isInfected) //Из за ! получается не False, а true
        {
            System.Console.WriteLine("Персонаж здоров!");
        }
        else
        {
            System.Console.WriteLine("");
        }
    }
    static void Main8A()
    {
        //Логический оператор "&&"(сокращенный и); "||"(сокращенный или)
        int fanSpeed = 3000;

        bool isHighTemperature = true;

        bool hasNoCooling = fanSpeed<=0; 

         /*if (isHighTemperature && hasNoCooling) //Если и то и то, будет вывод Угрозы
        {
            System.Console.WriteLine("Угроза повреждения процессора!!!");
        }*/
        if (isHighTemperature || hasNoCooling) //Если или то или то, будет вывод Угрозы
        {
            System.Console.WriteLine("Угроза повреждения процессора!!!");
        }
    }
    static void Main8B()
    {
        //Не сокращенные логические операторы "&" и "|" (Они бесполезны в логике if else)
        //Работает так же но медленнее
        bool isHighTemperature = false;

        bool hasNoCooling = false; 

        if (isHighTemperature & hasNoCooling) 
        {
            System.Console.WriteLine("Угроза повреждения процессора!!!");
        }
    }
    static void Main9()
    {
        //Условный оператор switch
        int a = int.Parse(Console.ReadLine());

        switch (a)
        {
            case 1: //Если 1 кейс пустой то выполняется второй и т.д
            case 2:
                System.Console.WriteLine("Вы ввели число 1 или 2");
                break;
            default:
                System.Console.WriteLine("Ошибка");
                break;
        }
    }
    static void Main9A()
    {
        //Switch с символами
        string a = Console.ReadLine(); //При символьном типе не нужно парсить, сразу ввод просить

        switch (a)
        {
            case "+": //Символы и слова всегда пишутся в ковычках
                System.Console.WriteLine("Вы ввели плюс");
                break;
            case "-":
                System.Console.WriteLine("Вы ввели минус");
                break;
            default:
                System.Console.WriteLine("Вы ввели неизвестный символ");
                break;
        }
    }
    static void Main9B()
    {
        //Более профессиональный запрос клавиш
        ConsoleKey consoleKey = Console.ReadKey().Key; //Получение конкретной клавишы с клавиатуры
        switch (consoleKey) //Работает только в вижуал студио, если нажать на пустое поле то создадутся все клавишы самостоятельно
        {
            case ConsoleKey.Backspace: //Можно прописывать вручную
                System.Console.WriteLine("Вы нажали Backspace");
                break;
        }
    }
}
