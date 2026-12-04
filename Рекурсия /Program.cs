namespace Рекурсия;

class Program
{
    static void Main(string[] args)
    {
        Recursion1();
    }

    static void Recursion()
    {
        //  Рекурсия
        //  Методы и стек
        //  Переполнение стека

        static void Foo(int i)
        {
            Console.WriteLine(i);
            if (i >= 3)
                return;
            i++;
            Foo(i);
        }

        Foo(1);
    }

    class Item
    {
        public int Value { get; set; }
        public Item Child { get; set; }
    }

    static void Recursion1()
    {
        static Item InitItem()
        {
            return new Item()
            {
                Value = 10,
                Child = new Item
                {
                    Value = 5,
                    Child = new Item
                    {
                        Value = 2
                    }
                }
            };
        }

        static void Print(Item item)
        {
            if (item != null)
            {
                Console.WriteLine(item.Value);
                Print(item.Child);
            }
                
        }
        Item item =  InitItem();
        Print(item);
    }
}