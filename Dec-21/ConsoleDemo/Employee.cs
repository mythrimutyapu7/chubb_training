namespace ConsoleDemo;

public class Employee
{
    public int ID { get; set; }
    public string Name{ get; set;}
    public string Department { get; set; }
    public int Salary { get; set; }

    public void DisplayDetails()
    {
        Console.WriteLine($"ID:{ID}");
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Department: {Department}");
        Console.WriteLine($"Salary: {Salary}");
    }
}
