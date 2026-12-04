namespace Методы_и_классы;

class Car
{
    private int speed = 0;
    public void PrintSpeed()
    {
        if(speed == 0)
            Console.WriteLine("Стоим на месте...");
        if(speed > 0)
            Console.WriteLine($"Едем вперед со скоростью {speed} km/h");
        if(speed < 0)
            Console.WriteLine($"Едем назад со скоростью {speed} km/h");
    }
    public void DriveForward()
    {
        speed = 60;
    }
    public void Stop()
    {
        speed = 0;
    }
    public void DriveBackward()
    {
        speed = -5;
    }
}

class Program
{
    static void Main(string[] args)
    {
        MethodsAndClasses2();
    }

    static void MethodsAndClasses()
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
        
        var firstStudent = GetStudent();
         
        firstStudent.Print();

        Console.WriteLine();
        
        string fullName = firstStudent.GetFullName();
    }

    static void MethodsAndClasses2()
    {
        Console.WriteLine("\t== Car 1 ==");
        var car  = new Car();
        car.PrintSpeed();
        car.DriveForward();
        car.PrintSpeed();
        car.Stop();
        car.PrintSpeed();

        Console.WriteLine("\t== Car2 ==");
        var car2 = new Car();
        car2.PrintSpeed();
        car2.DriveBackward();
        car2.PrintSpeed();
    }
    
}
