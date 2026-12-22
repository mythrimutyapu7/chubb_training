namespace ConsoleDemo;

public class Student
{
    public int StudentId { get; set; }
    public string Name { get; set; }
    public int Marks1 { get; set; }
    public int Marks2 { get; set; }
    public int Marks3 { get; set; }

    public int CalculateTotal()
    {
        return Marks1+Marks2+Marks3;
    }
    public double CalculateAvergae()
    {
        return CalculateTotal()/3.0;
    }
    public void DisplayDetails()
    {
        Console.WriteLine($"ID: {StudentId}");
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Total Marks: {CalculateTotal()}");
        Console.WriteLine($"Average Marks: {CalculateAvergae()}");
    }

}
