namespace CSharpPractice;

class Developer: Employee
{
    public Developer(string name): base(name)
    {
        Console.WriteLine("Dev constructor");
    }
}
