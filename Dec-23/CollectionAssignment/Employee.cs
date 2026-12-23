namespace CollectionAssignment;

public class Employee
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Designation { get; set; }

    public Employee(int id, string name, string des)
    {
        Id=id;
        Name=name;
        Designation=des;
    }
     public void DisplayDetails()
    {
        Console.WriteLine($"{Id} | {Name} | {Designation}");
    }
}
