using CollectionAssignment;
// class Program
// {
//     public static void Main(string[] args)
//     {
//         List<Product> products=new List<Product>()
//         {
//             new Product(101,"Laptop",55000,10),
//             new Product(102,"Mouse",800,25),
//             new Product(103,"Keyboard",1500,15),
//             new Product(104,"Monitor",1200,3),
//             new Product(105,"Wencam",3000,2)
//         };
//         Product newProd=new Product(106,"Headphones",1000,10);
//         if(products.Exists(p=> newProd.Id == p.Id))
//         {
//             Console.WriteLine("Product already exists");
//         }
//         else
//         {
//             products.Add(newProd);
//             Console.WriteLine("New product added");
//         }

//         Console.WriteLine(products.Exists(p=>p.Id==102));

//         products.RemoveAll(p => p.Id == 103);

//         Product update=products.Find(p=> p.Id==102);
//         update.Quantity=40;
//         Console.WriteLine("Quantity updated");


//         Console.WriteLine("Below 5");
//         foreach(Product p in products)
//         {
//             if (p.Quantity < 5)
//             {
//                p.DisplayDetails();
//             }
//         }

//         int inventoryValue=0;
//         foreach(Product p in products)
//         {
//             inventoryValue+=p.Quantity*p.Price;
//         }
//         Console.WriteLine("Total inventory value: "+inventoryValue);

//         Product expensive=products.MaxBy(p=>p.Price);
//         Console.WriteLine("Expensive product: ");
//         expensive.DisplayDetails();

//     }
// }











// using CollectionAssignment;

// class Program
// {
//     public static void Main(string[] args)
//     {
//         Dictionary<string, List<Employee>> departments = new()
//         {
//             {
//                 "IT", new List<Employee>()
//                 {
//                     new Employee(101, "Rahul", "Developer"),
//                     new Employee(102, "Priya", "Tester"),
//                     new Employee(103, "Arjun", "Developer")
//                 }
//             },
//             {
//                 "HR", new List<Employee>()
//                 {
//                     new Employee(104, "Sneha", "HR Manager"),
//                     new Employee(105, "Kiran", "Recruiter")
//                 }
//             },
//             {
//                 "Operations", new List<Employee>()
//                 {
//                     new Employee(106, "Amit", "Manager"),
//                     new Employee(107, "Neha", "Analyst")
//                 }
//             }
//         };

//         // Add new department
//         if(departments.ContainsKey("Finance"))
//         {
//             Console.WriteLine("Department already exists");
//         }
//         else
//         {
//             departments.Add("Finance", new List<Employee>());
//             Console.WriteLine("New department added");
//         }


//         // Add employee
//         if(departments.ContainsKey("HR"))
//         {
//             departments["HR"].Add(new Employee(108,"Ravi","Recruiter"));
//             Console.WriteLine("New employee added");
//         }


//         // Search employee by ID
//         foreach(var dept in departments)
//         {
//             Employee? emp = dept.Value.Find(e => e.Id == 105);
//             if(emp != null)
//             {
//                 emp.DisplayDetails();
//                 break;
//             }
//         }


//         // Transfer employee from IT to HR
//         Employee? transfer = departments["IT"].Find(e => e.Id == 102);

//         if(transfer != null)
//         {
//             departments["IT"].Remove(transfer);
//             departments["HR"].Add(transfer);
//             Console.WriteLine("Employee transferred");
//         }


//         // Employee count of each department
//         foreach(var dept in departments)
//         {
//             Console.WriteLine(dept.Key + ": " + dept.Value.Count);
//         }


//         // Department with highest employee count
//         var highest = departments.MaxBy(d => d.Value.Count);

//         Console.WriteLine("Highest employee count: " + highest.Key);
//         Console.WriteLine("Count: " + highest.Value.Count);


//         // Total number of employees
//         int total = 0;
//         foreach(var dept in departments)
//         {
//             total += dept.Value.Count;
//         }

//         Console.WriteLine("Total employees: " + total);
//     }
// }








using CollectionAssignment;

// class Program
// {
//     public static void Main(string[] args)
//     {
//         Queue<Ticket> pending = new Queue<Ticket>();
//         Stack<Ticket> resolved = new Stack<Ticket>();

//         pending.Enqueue(new Ticket(101,"Password reset","Pending"));
//         pending.Enqueue(new Ticket(102,"Network issue","Pending"));
//         pending.Enqueue(new Ticket(103,"Software installation","Pending"));
//         pending.Enqueue(new Ticket(104,"Printer issue","Pending"));
//         pending.Enqueue(new Ticket(105,"Email configuration","Pending"));


//         // Add new ticket
//         Ticket newTicket = new Ticket(106,"Login issue","Pending");

//         bool exists = false;

//         foreach(Ticket t in pending)
//         {
//             if(t.TicketId == newTicket.TicketId)
//             {
//                 exists = true;
//                 break;
//             }
//         }

//         foreach(Ticket t in resolved)
//         {
//             if(t.TicketId == newTicket.TicketId)
//             {
//                 exists = true;
//                 break;
//             }
//         }

//         if(exists)
//         {
//             Console.WriteLine("Ticket already exists");
//         }
//         else
//         {
//             pending.Enqueue(newTicket);
//             Console.WriteLine("New ticket added");
//         }


//         // Process tickets in FIFO order
//         // Change status and move to resolved stack
//         for(int i = 0; i < 2; i++)
//         {
//             if(pending.Count > 0)
//             {
//                 Ticket processed = pending.Dequeue();
//                 processed.Status = "Resolved";
//                 resolved.Push(processed);

//                 Console.WriteLine("Ticket resolved:");
//                 processed.DisplayDetails();
//             }
//             else
//             {
//                 Console.WriteLine("No pending tickets");
//             }
//         }


//         // Display pending tickets
//         Console.WriteLine("Pending tickets:");

//         foreach(Ticket t in pending)
//         {
//             t.DisplayDetails();
//         }


//         // Most recently resolved ticket
//         if(resolved.Count > 0)
//         {
//             Console.WriteLine("Recently resolved ticket:");
//             resolved.Peek().DisplayDetails();
//         }
//         else
//         {
//             Console.WriteLine("No resolved tickets");
//         }


//         // Reopen recently resolved ticket
//         if(resolved.Count > 0)
//         {
//             Ticket reopen = resolved.Pop();
//             reopen.Status = "Pending";
//             pending.Enqueue(reopen);

//             Console.WriteLine("Ticket reopened:");
//             reopen.DisplayDetails();
//         }
//         else
//         {
//             Console.WriteLine("No tickets to reopen");
//         }


//         // Display ticket counts
//         Console.WriteLine("Pending tickets: " + pending.Count);
//         Console.WriteLine("Resolved tickets: " + resolved.Count);
//     }
// }







// class Program
// {
//     public static void Main(string[] args)
//     {
//         Dictionary<string, HashSet<string>> courses = new()
//         {
//             {
//                 "C#", new HashSet<string>()
//                 {
//                     "Rahul", "Priya", "Amit"
//                 }
//             },
//             {
//                 "Angular", new HashSet<string>()
//                 {
//                     "Priya", "Sneha", "Rahul"
//                 }
//             },
//             {
//                 "SQL", new HashSet<string>()
//                 {
//                     "Amit", "Kiran", "Sneha"
//                 }
//             }
//         };


//         // Register new participant
//         if(courses.ContainsKey("C#"))
//         {
//             if(courses["C#"].Add("Neha"))
//             {
//                 Console.WriteLine("Participant registered");
//             }
//             else
//             {
//                 Console.WriteLine("Participant already registered");
//             }
//         }
//         else
//         {
//             Console.WriteLine("Course not found");
//         }


//         // Prevent duplicate registration
//         if(courses["C#"].Add("Rahul"))
//         {
//             Console.WriteLine("Participant registered");
//         }
//         else
//         {
//             Console.WriteLine("Participant already registered");
//         }


//         // Remove participant
//         if(courses.ContainsKey("SQL"))
//         {
//             if(courses["SQL"].Remove("Kiran"))
//             {
//                 Console.WriteLine("Participant removed");
//             }
//             else
//             {
//                 Console.WriteLine("Participant not found");
//             }
//         }
//         else
//         {
//             Console.WriteLine("Course not found");
//         }


//         // Display all unique participants
//         HashSet<string> unique = new HashSet<string>();

//         foreach(var course in courses)
//         {
//             unique.UnionWith(course.Value);
//         }

//         Console.WriteLine("Unique participants:");

//         foreach(string name in unique)
//         {
//             Console.WriteLine(name);
//         }


//         // Participants attending both C# and Angular
//         HashSet<string> common = new HashSet<string>(courses["C#"]);

//         common.IntersectWith(courses["Angular"]);

//         Console.WriteLine("Participants attending C# and Angular:");

//         foreach(string name in common)
//         {
//             Console.WriteLine(name);
//         }


//         // Participants attending all three courses
//         HashSet<string> all = new HashSet<string>(courses["C#"]);

//         all.IntersectWith(courses["Angular"]);
//         all.IntersectWith(courses["SQL"]);

//         Console.WriteLine("Participants attending all three courses:");

//         if(all.Count == 0)
//         {
//             Console.WriteLine("No common participants");
//         }
//         else
//         {
//             foreach(string name in all)
//             {
//                 Console.WriteLine(name);
//             }
//         }


//         // Course-wise participant count
//         foreach(var course in courses)
//         {
//             Console.WriteLine(course.Key + ": " + course.Value.Count);
//         }


//         // Total unique participants
//         Console.WriteLine("Total unique participants: " + unique.Count);
//     }
// }






// using System;

// class Program
// {
//     public delegate double DeliveryCharge(double distance);

//     public static double StandardDelivery(double distance)
//     {
//         return distance * 10;
//     }

//     public static double ExpressDelivery(double distance)
//     {
//         return distance * 20;
//     }

//     public static void ProcessDelivery(double distance, DeliveryCharge calculate)
//     {
//         double charge = calculate(distance);

//         Console.WriteLine("Delivery charge: " + charge);
//     }

//     public static void Main(string[] args)
//     {
//         ProcessDelivery(15, StandardDelivery);

//         ProcessDelivery(15, ExpressDelivery);
//     }
// }










// using System;

// class OrderService
// {
//     public delegate void OrderHandler(string orderId);

//     public event OrderHandler? OrderPlaced;

//     public void PlaceOrder(string orderId)
//     {
//         Console.WriteLine("Order placed: " + orderId);

//         OrderPlaced?.Invoke(orderId);
//     }
// }

// class Program
// {
//     public static void SendEmail(string orderId)
//     {
//         Console.WriteLine("Email sent for: " + orderId);
//     }

//     public static void SendSMS(string orderId)
//     {
//         Console.WriteLine("SMS sent for: " + orderId);
//     }

//     public static void NotifyWarehouse(string orderId)
//     {
//         Console.WriteLine("Warehouse notified: " + orderId);
//     }

//     public static void Main(string[] args)
//     {
//         OrderService service = new OrderService();

//         // Subscribe to the event
//         service.OrderPlaced += SendEmail;
//         service.OrderPlaced += SendSMS;
//         service.OrderPlaced += NotifyWarehouse;

//         service.PlaceOrder("ORD101");

//         // Unsubscribe from the event
//         service.OrderPlaced -= SendSMS;

//         Console.WriteLine();

//         service.PlaceOrder("ORD102");
//     }
// }










// using System;

// class Program
// {
//     public delegate int Operation(int a, int b);

//     public static void Main(string[] args)
//     {
//         Operation add = (a, b) => a + b; // Lambda Expression

//         Operation subtract = (a, b) => a - b;

//         Operation multiply = (a, b) => a * b;

//         Console.WriteLine("Addition: " + add(20, 10));

//         Console.WriteLine("Subtraction: " + subtract(20, 10));

//         Console.WriteLine("Multiplication: " + multiply(20, 10));
//     }
// }











using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    public static void Main(string[] args)
    {
        List<int> numbers = new List<int>()
        {
            40, 10, 30, 20, 50, 20, 60
        };

        // 1. Where - Filter elements -- Language Integrated Query -- LINQ
        var filtered = numbers.Where(n => n > 30);
        Console.WriteLine("Filtered: " + string.Join(", ", filtered));

        // 2. Select - Transform elements
        var squares = numbers.Select(n => n * n);
        Console.WriteLine("Squares: " + string.Join(", ", squares));

        // 3. OrderBy - Ascending order
        var ascending = numbers.OrderBy(n => n);
        Console.WriteLine("Ascending: " + string.Join(", ", ascending));

        // 4. OrderByDescending - Descending order
        var descending = numbers.OrderByDescending(n => n);
        Console.WriteLine("Descending: " + string.Join(", ", descending));

        // 5. Distinct - Remove duplicates from result
        var unique = numbers.Distinct();
        Console.WriteLine("Unique: " + string.Join(", ", unique));

        // 6. Aggregate operations
        Console.WriteLine("Count: " + numbers.Count());
        Console.WriteLine("Sum: " + numbers.Sum());
        Console.WriteLine("Average: " + numbers.Average());
        Console.WriteLine("Maximum: " + numbers.Max());
        Console.WriteLine("Minimum: " + numbers.Min());

        // 7. First matching element
        Console.WriteLine("First match: " + numbers.First(n => n > 25));

        // 8. Last element
        Console.WriteLine("Last: " + numbers.Last());

        // 9. Any - Check if at least one element matches
        Console.WriteLine("Any above 50: " + numbers.Any(n => n > 50));

        // 10. All - Check if every element matches
        Console.WriteLine("All above 0: " + numbers.All(n => n > 0));

        // 11. Take - Retrieve first 3 elements
        var firstThree = numbers.Take(3);
        Console.WriteLine("Take: " + string.Join(", ", firstThree));

        // 12. Skip - Skip first 3 elements
        var remaining = numbers.Skip(3);
        Console.WriteLine("Skip: " + string.Join(", ", remaining));

        // 13. Combine multiple operations
        var result = numbers
            .Where(n => n > 20)
            .OrderByDescending(n => n)
            .Take(3);

        Console.WriteLine("Combined: " + string.Join(", ", result));
    }
}