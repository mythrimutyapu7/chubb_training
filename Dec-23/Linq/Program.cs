// using System;
// using System.Collections.Generic;
// using System.Linq;

// class Employee
// {
//     public int Id { get; set; }
//     public string Name { get; set; } = "";
//     public int DepartmentId { get; set; }
// }

// class Department
// {
//     public int DepartmentId { get; set; }
//     public string DepartmentName { get; set; } = "";
// }

// class Program
// {
//     public static void Main(string[] args)
//     {
//         List<Employee> employees = new List<Employee>()
//         {
//             new Employee { Id = 101, Name = "Rahul", DepartmentId = 1 },
//             new Employee { Id = 102, Name = "Priya", DepartmentId = 2 },
//             new Employee { Id = 103, Name = "Amit", DepartmentId = 1 },
//             new Employee { Id = 104, Name = "Sneha", DepartmentId = 3 },
//             new Employee { Id = 105, Name = "Kiran", DepartmentId = 5 }
//         };

//         List<Department> departments = new List<Department>()
//         {
//             new Department { DepartmentId = 1, DepartmentName = "IT" },
//             new Department { DepartmentId = 2, DepartmentName = "HR" },
//             new Department { DepartmentId = 3, DepartmentName = "Finance" },
//             new Department { DepartmentId = 4, DepartmentName = "Marketing" }
//         };

//         // var result = employees.Join(
//         //     departments,
//         //     e => e.DepartmentId,
//         //     d => d.DepartmentId,
//         //     (e, d) => new
//         //     {
//         //         e.Name,
//         //         d.DepartmentName
//         //     }
//         // );

//         var result = from e in employees
//              join d in departments
//              on e.DepartmentId equals d.DepartmentId
//              select new
//              {
//                  e.Name,
//                  d.DepartmentName
//              };

//         foreach (var item in result)
//         {
//             Console.WriteLine($"{item.Name} - {item.DepartmentName}");
//         }
//     }
// }






// using Linq;

// class Program
// {
//     public static void Main(string[] args)
//     {
//         string message = "Welcome to C Sharp programming";

//         Console.WriteLine(message.ToUpper());

//         Console.WriteLine(message.WordCount());
//     }
// }














// using System;

// public static class NumberExtensions
// {
//     public static bool IsEven(this int number)
//     {
//         return number % 2 == 0;
//     }

//     public static int Square(this int number)
//     {
//         return number * number;
//     }

//     public static bool IsPositive(this int number)
//     {
//         return number > 0;
//     }
// }

// class Program
// {
//     public static void Main(string[] args)
//     {
//         int number = 10;

//         Console.WriteLine("Even: " + number.IsEven());

//         Console.WriteLine("Square: " + number.Square());

//         Console.WriteLine("Positive: " + number.IsPositive());
//     }
// }













using System;

class Program
{
    public static void Main(string[] args)
    {
        object[] values = { 100, "Rahul", 25.5, true };

        foreach (object value in values)
        {
            switch (value)
            {
                case int number:
                    Console.WriteLine($"Integer: {number}");
                    break;

                case string name:
                    Console.WriteLine($"String: {name}");
                    break;

                case double amount:
                    Console.WriteLine($"Double: {amount}");
                    break;

                case bool status:
                    Console.WriteLine($"Boolean: {status}");
                    break;

                default:
                    Console.WriteLine("Unknown type");
                    break;
            }
        }
    }
}