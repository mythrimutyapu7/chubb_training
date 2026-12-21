

using ConsoleDemo;

public class Program
{
    public static void Main()
    {
        Employee emp=new Employee();
        emp.ID=101;
        emp.Name="Mythri";
        emp.Department="IT";
        emp.Salary=1000000;
        //emp.DisplayDetails();





        // Calculator calc=new Calculator();
        // int a=10;
        // int b=2;
        // Console.WriteLine($"Addition: {calc.add(a,b)}");
        // Console.WriteLine($"Subtraction: {calc.sub(a, b)}");
        // Console.WriteLine($"Multiplication: {calc.mul(a, b)}");
        // Console.WriteLine($"Division: {calc.div(a, b)}");







        Student s1=new Student();
        s1.StudentId=101;
        s1.Name="Mythri";
        s1.Marks1=90;
        s1.Marks2=100;
        s1.Marks3=80;
        //s1.DisplayDetails();
        Student s2=new Student();
        s2.StudentId = 102;
        s2.Name = "Harsh";
        s2.Marks1 = 85;
        s2.Marks2 = 90;
        s2.Marks3 = 80;
        //s2.DisplayDetails();





        //Reactanglee
        Rectangle r1=new Rectangle();
        r1.Length=20;
        r1.Width=10;
        //Console.WriteLine($"R1 area: {r1.CalculateArea()}");
       // Console.WriteLine($"R1 perimeter: {r1.CalculatePerimeter()}");



        Vehicle v1 = new Vehicle();
        v1.RegistrationNo = 1111;
        v1.Brand = "Hyundai";
        v1.Model = "Creta";
        v1.Speed = 40;
        v1.Accelerate(30);
        v1.Brake(20);
        //v1.DisplayDetails();




        Book b1 = new Book();
        b1.BookId = 101;
        b1.Title = "Atomic Habits";
        b1.Author = "James Clear";
        //b1.BorrowBook();







        HotelRoom r = new HotelRoom();
        r.RoomNumber = 101;
        r.RoomType = "Deluxe";
        r.PricePerNight = 2500;
        r.CheckIn();
        r.DisplayDetails();
        Console.WriteLine($"Total Bill: {r.CalculateBill(3)}");
        r.CheckOut();







        
    }
}

