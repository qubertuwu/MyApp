namespace Ключевое_слово_Params;

class Program
{
    static void Main(string[] args)
    {
        KeywordParamsB();
    }

    static void KeywordParams()
    {
        //  Ключевое слово Params
        static int Sum(params int[] parameters)
        {
            int result = 0;
            for (int i = 0; i < parameters.Length; i++)
            {
                result += parameters[i];
            }
            return result;
        }
        int result = Sum(10, 23,231,32131,12312,3123,2,31,23,123,21,3,21);

        Console.WriteLine(result);
    }

    static void KeywordParamsB()
    {
        static void Foo(params object[] parameters)
        {
            string messege = "Тип Данных {0}, значение {1}";
            foreach (var item in parameters)
            {
                Console.WriteLine(messege, item.GetType(), item);
            }
        }

        Foo("test", 5, 'q', 5.89f, true);
    }
}