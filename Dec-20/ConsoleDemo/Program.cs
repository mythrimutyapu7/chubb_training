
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

        Calculator calc=new Calculator();
        int a=10;
        int b=2;
        Console.WriteLine($"Addition: {calc.add(a,b)}");
        Console.WriteLine($"Subtraction: {calc.sub(a, b)}");
        Console.WriteLine($"Multiplication: {calc.mul(a, b)}");
        Console.WriteLine($"Division: {calc.div(a, b)}");

        
    }
}

