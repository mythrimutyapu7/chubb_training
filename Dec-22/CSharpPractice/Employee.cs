// class Employee
// {
//     public int Id;
//     public string Name;
//     public string Department;
//     public decimal Salary;

//     public Employee(int id, string name,
//                     string department, decimal salary)
//     {
//         Id = id;
//         Name = name;
//         Department = department;
//         Salary = salary;

//         Console.WriteLine("Constructor executed");
//     }

//     public void DisplayDetails()
//     {
//         Console.WriteLine($"ID: {Id}");
//         Console.WriteLine($"Name: {Name}");
//         Console.WriteLine($"Department: {Department}");
//         Console.WriteLine($"Salary: {Salary}");
//     }
// }








// class Employee
// {
//     private decimal salary;

//     public decimal Salary
//     {
//         get
//         {
//             return salary;
//         }

//         set
//         {
//             if (value >= 0)
//             {
//                 salary = value;
//             }
//             else
//             {
//                 Console.WriteLine("Invalid salary");
//             }
//         }
//     }
// }





class Employee
{
    public string Name { get; set; }

    public Employee(string name)
    {
        Name=name;
        Console.WriteLine($"Constructor name: {Name}");
    }
}