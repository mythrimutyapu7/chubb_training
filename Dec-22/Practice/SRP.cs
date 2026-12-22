namespace Practice;

public class SRP//Single responsibility principle -- wrong 
{
    public void CalculateSalary()
    {
        Console.WriteLine("Calculating salary");
    }
    public void SaveToDB()
    {
        Console.WriteLine("Saving to Db");
    }
    public void SendEmail()
    {
        Console.WriteLine("Sending email");
    }
}




//SRP
class SarlaryService
{
    public void CalculateSalary()
    {
        Console.WriteLine("Calculating salary")
    }
}

class EmployeeRepo
{
    public void SaveToDB()
    {
        Console.WriteLine("Saving to Db");
    }
}

class EmailService
{
    public void SendEmail()
    {
        Console.WriteLine("Sending email");
    }
}