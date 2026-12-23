using AdvancedAssignment;
 using System.Linq;

//Ex-1
// class Program
// {
//     public static void Main(string[] args)
//     {
//         List<Product> products = new List<Product>()
//         {
//             new Product(101,"Laptop","Electronics",55000,10),
//             new Product(102,"Mouse","Accessories",800,20),
//             new Product(103,"Keyboard","Accessories",1500,15),
//             new Product(104,"Monitor","Electronics",12000,5),
//             new Product(105,"Webcam","Accessories",3000,3),
//             new Product(106,"Tablet","Electronics",25000,8)
//         };


//         // Products priced above 5000
//         Console.WriteLine("Products above 5000:");

//         var expensive = products.Where(p => p.Price > 5000);

//         foreach(Product p in expensive)
//         {
//             p.DisplayDetails();
//         }


//         // Display product names
//         Console.WriteLine("Product names:");

//         var names = products.Select(p => p.Name);

//         foreach(string name in names)
//         {
//             Console.WriteLine(name);
//         }


//         // Sort by price in descending order
//         Console.WriteLine("Descending order:");

//         var sorted = products.OrderByDescending(p => p.Price);

//         foreach(Product p in sorted)
//         {
//             p.DisplayDetails();
//         }


//         // Three most expensive products
//         Console.WriteLine("Top 3 expensive products:");

//         var top = products.OrderByDescending(p => p.Price).Take(3);

//         foreach(Product p in top)
//         {
//             p.DisplayDetails();
//         }


//         // Group by category
//         var grouped = products.GroupBy(p => p.Category);

//         foreach(var group in grouped)
//         {
//             Console.WriteLine("Category: " + group.Key);

//             foreach(Product p in group)
//             {
//                 p.DisplayDetails();
//             }
//         }


//         // Average product price
//         double average = products.Average(p => p.Price);

//         Console.WriteLine("Average price: " + average);


//         // Total inventory value
//         int total = products.Sum(p => p.Price * p.Quantity);

//         Console.WriteLine("Total inventory value: " + total);


//         // Products with quantity below 5
//         Console.WriteLine("Low stock products:");

//         var lowStock = products.Where(p => p.Quantity < 5);

//         foreach(Product p in lowStock)
//         {
//             p.DisplayDetails();
//         }
//     }
// }









//Ex-2
// class Program
// {
//     public delegate int DeliveryCharge(int distance);

//     public static int Standard(int distance)
//     {
//         return distance * 10;
//     }

//     public static int Express(int distance)
//     {
//         return distance * 20;
//     }

//     public static int Premium(int distance)
//     {
//         return distance * 30;
//     }

//     public static int CalculateDelivery(int distance, DeliveryCharge charge)
//     {
//         return charge(distance);
//     }

//     public static void Main(string[] args)
//     {
//         int distance = 25;

//         // Using methods
//         Console.WriteLine("Using methods:");

//         Console.WriteLine("Standard: " +
//             CalculateDelivery(distance, Standard));

//         Console.WriteLine("Express: " +
//             CalculateDelivery(distance, Express));

//         Console.WriteLine("Premium: " +
//             CalculateDelivery(distance, Premium));


//         // Using lambda expressions
//         DeliveryCharge standard = d => d * 10;
//         DeliveryCharge express = d => d * 20;
//         DeliveryCharge premium = d => d * 30;

//         Console.WriteLine("Using lambda expressions:");

//         Console.WriteLine("Standard: " +
//             CalculateDelivery(distance, standard));

//         Console.WriteLine("Express: " +
//             CalculateDelivery(distance, express));

//         Console.WriteLine("Premium: " +
//             CalculateDelivery(distance, premium));
//     }
// }













//Ex-3
// class Program
// {
//     public static void SendAlert(int temperature)
//     {
//         Console.WriteLine("Alert! High temperature: " + temperature);
//     }

//     public static void LogTemperature(int temperature)
//     {
//         Console.WriteLine("Temperature logged: " + temperature);
//     }

//     public static void Main(string[] args)
//     {
//         TemperatureSensor sensor = new TemperatureSensor();

//         // Subscribe to event
//         sensor.TemperatureExceeded += SendAlert;
//         sensor.TemperatureExceeded += LogTemperature;


//         // Update temperatures
//         sensor.UpdateTemperature(30);
//         sensor.UpdateTemperature(38);
//         sensor.UpdateTemperature(42);
//         sensor.UpdateTemperature(45);


//         // Unsubscribe SendAlert
//         sensor.TemperatureExceeded -= SendAlert;

//         Console.WriteLine("SendAlert unsubscribed");

//         sensor.UpdateTemperature(50);
//     }
// }















//Ex-4
// class Program
// {
//     public static void Main(string[] args)
//     {
//         List<Student> students = new List<Student>()
//         {
//             new Student(101,"Rahul",1),
//             new Student(102,"Priya",2),
//             new Student(103,"Amit",1),
//             new Student(104,"Sneha",3),
//             new Student(105,"Kiran",5)
//         };

//         List<Course> courses = new List<Course>()
//         {
//             new Course(1,"C#"),
//             new Course(2,"Angular"),
//             new Course(3,"SQL"),
//             new Course(4,"Python")
//         };


//         // Inner join
//         var innerJoin = from s in students
//                         join c in courses
//                         on s.CourseId equals c.CourseId
//                         select new
//                         {
//                             s.Name,
//                             c.CourseName
//                         };

//         Console.WriteLine("Inner Join:");

//         foreach(var item in innerJoin)
//         {
//             Console.WriteLine(item.Name + " " + item.CourseName);
//         }


//         // Left join
//         var leftJoin = from s in students
//                        join c in courses
//                        on s.CourseId equals c.CourseId into result
//                        from c in result.DefaultIfEmpty()
//                        select new
//                        {
//                            s.Name,
//                            CourseName = c == null
//                                ? "Not Assigned"
//                                : c.CourseName
//                        };

//         Console.WriteLine("Left Join:");

//         foreach(var item in leftJoin)
//         {
//             Console.WriteLine(item.Name + " " + item.CourseName);
//         }


//         // Group students by CourseId
//         var grouped = students.GroupBy(s => s.CourseId);

//         Console.WriteLine("Student count:");

//         foreach(var group in grouped)
//         {
//             Console.WriteLine(group.Key + ": " + group.Count());
//         }
//     }
// }





















//Ex-5
// class Program
// {
//     public static void Main(string[] args)
//     {
//         string text = "Welcome to C Sharp";
//         string word = "madam";

//         Console.WriteLine("Word count: " + text.WordCount());

//         Console.WriteLine("Reversed text: " + text.ReverseText());

//         Console.WriteLine("Palindrome: " + word.IsPalindrome());

//         Console.WriteLine("Without spaces: " + text.RemoveSpaces());
//     }
// }




















//Ex-6
// class Program
// {
//     public static void Main(string[] args)
//     {
//         List<SupportTicket> tickets = new List<SupportTicket>()
//         {
//             new SupportTicket(101,"Network issue",1,"Open"),
//             new SupportTicket(102,"Password reset",2,"Closed"),
//             new SupportTicket(103,"Software issue",3,"Open"),
//             new SupportTicket(104,"Printer issue",4,"Pending"),
//             new SupportTicket(105,"Email issue",5,"Open")
//         };


//         // Switch expression
//         foreach(SupportTicket t in tickets)
//         {
//             string classification = t.Priority switch
//             {
//                 1 => "Critical",
//                 2 => "High",
//                 3 => "Medium",
//                 4 => "Low",
//                 _ => "Invalid"
//             };

//             Console.WriteLine($"{t.TicketId} {t.Description} {classification}");
//         }


//         // Property pattern matching
//         Console.WriteLine("Critical open tickets:");

//         foreach(SupportTicket t in tickets)
//         {
//             if(t is { Priority: 1, Status: "Open" })
//             {
//                 Console.WriteLine(t.TicketId + " " + t.Description);
//             }
//         }


//         // Null pattern matching
//         SupportTicket? ticket = tickets.Find(t => t.TicketId == 110);

//         if(ticket is null)
//         {
//             Console.WriteLine("Ticket not found");
//         }
//         else
//         {
//             Console.WriteLine(ticket.Description);
//         }
//     }
// }


















//Ex-7
using OrderProcessing;

class Program
{
    public static void Main(string[] args)
    {
        Product product = new Product();

        try
        {
            Console.WriteLine("Enter quantity:");

            int quantity = int.Parse(Console.ReadLine() ?? "");

            product.Purchase(quantity);
        }
        catch(FormatException)
        {
            Console.WriteLine("Invalid numeric input");
        }
        catch(ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch(InsufficientStockException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch(OverflowException)
        {
            Console.WriteLine("Quantity is too large or too small");
        }
        finally
        {
            Console.WriteLine("Order processing completed");
        }
    }
}