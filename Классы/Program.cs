namespace Классы;

class Program
{
    static void Main(string[] args)
    {
        WhatAreClasses2();
    }
    
    // ООП
    // Класс
    // Объект класса

    static void WhatAreClasses()
    {
        Point p = new Point();
        p.x = 4;
        p.y = 2;
        p.color = Color.Red;

        Point p2 = new Point();
        p2.x = 2;
        p2.y = 6;
        p2.color = Color.Red;
    }

    static void WhatAreClasses2()
    {
        static Student GetStudent()
        {
            var student = new Student();

            student.firstName = "Мартин";
            student.middleName = "Игоревич";
            student.lastName = "Дугин";
            student.age = 19;
            student.id = Guid.NewGuid();
            student.group = "ИСП-9.34";
            
            return student;
        }

        static void Print(Student student)
        {
            Console.WriteLine("Информация о студенте: ");
            Console.WriteLine($"Id: {student.id}");
            Console.WriteLine($"Фамилия: {student.lastName}");
            Console.WriteLine($"Имя: {student.firstName}");
            Console.WriteLine($"Отчество: {student.middleName}");
            Console.WriteLine($"Возраст: {student.age}");
            Console.WriteLine($"Группа: {student.group}");
        }
        
        var firstStudent = GetStudent();
        
        Print(firstStudent);
    }
}