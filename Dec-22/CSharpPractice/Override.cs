namespace CSharpPractice;

public class Employees
{
    public virtual void work()
    {
        Console.WriteLine("Employees work");
    }

}

class Manager: Employees
{
    public override void work()
    {
        Console.WriteLine("Manager work");
    }
}

class Dev:Employees
{
    public override void work()
    {
       Console.WriteLine("Dev work");
    }
}

class Tester: Employees
{
    public override void work()
    {
        base.work();
    }
}
