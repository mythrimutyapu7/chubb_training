
using CSharpPractice;
// class Program
// {
//     public static void Main(string[] args)
//     {
//         Employee emp1 = new Employee(
//             101, "Rahul", "IT", 50000
//         );

//         emp1.DisplayDetails();

//         Employee emp2 = new Employee(
//             102, "Priya", "HR", 45000
//         );

//         emp2.DisplayDetails();
//     }
// }









// class Program
// {
//     public static void Main(string[] args)
//     {
//         Employee emp1 = new Employee();

//         emp1.Salary = 50000;
//         Console.WriteLine(emp1.Salary);

//         emp1.Salary = -10000;
//         Console.WriteLine(emp1.Salary);

//         emp1.Salary = 60000;
//         Console.WriteLine(emp1.Salary);
//     }
// }




//Inheritance
// using CSharpPractice;
// class Program
// {
//     public static void Main(string[] args)
//     {
//         Developer dev=new Developer("Mythri");
//         Console.WriteLine(dev.Name);
//     }
// }






//Compile time polymorphism
// class Program{
// public static void Main(string[] args){

//     Calci cal=new Calci();
//     Console.WriteLine(cal.Add(1,2,3));
//     Console.WriteLine(cal.Sub(2,3,4));
//     Console.WriteLine(cal.mul(1,2,3));
//     Console.WriteLine(cal.div(4));
// }

// }





//runtime poly - overriding
class Program
{
    public static void Main(string[] args)
    {
        //Overriding
        // Employees emp1=new Dev();
        // Employees emp2=new Tester();
        // emp1.work();
        // emp2.work();







        //abstract class 
        // Report report1=new PdfReport();
        // report1.Title="Employee Report";
        // report1.DisplayTitle();
        // report1.Generate();

        // Report report2 = new ExcelReport();
        // report2.Title = "Attendance Report";
        // report2.DisplayTitle();
        // report2.Generate();

        // Report report3 = new CsvReport();
        // report3.Title = "Inventory Report";
        // report3.DisplayTitle();
        // report3.Generate();






        //interface
        // INotification notification;

        // notification = new EmailNotification();
        // notification.Send("Welcome to the application");

        // notification = new SmsNotification();
        // notification.Send("Welcome to the application");

        // notification = new WhatsAppNotification();
        // notification.Send("Welcome to the application");
    





    }
}