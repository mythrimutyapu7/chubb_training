// using System.Collections;
// using System.Collections.Generic;

// class Program
// {
//     public static void Main(string[] args)
//     {
//         // ARRAY LIST
//         ArrayList arr = new ArrayList();
//         arr.Add(100);
//         arr.Add(200);
//         arr.Add("Mythri");

//         // Unboxing and casting
//         int first = (int)arr[0];
//         string name = (string)arr[2];

//         // Console.WriteLine(first);
//         // Console.WriteLine(name);


//         // LIST PRACTICE
//         List<int> numbers = new List<int>()
//         {
//             10, 20, 30, 40, 50
//         };

//         // Add multiple values
//         numbers.AddRange(new int[] { 70, 80 });

//         // Insert at index 2
//         numbers.Insert(2, 25);

//         // Access an element
//         Console.WriteLine(numbers[0]);

//         // Update an element
//         numbers[0] = 100;

//         // Remove by value
//         numbers.Remove(30);

//         // Remove by index
//         numbers.RemoveAt(1);

//         // Check if a value exists
//         Console.WriteLine(numbers.Contains(40));

//         // Find index
//         Console.WriteLine(numbers.IndexOf(40));

//         // Count
//         Console.WriteLine(numbers.Count);

//         // Capacity
//         Console.WriteLine(numbers.Capacity);

//         // Sort
//         numbers.Sort();

//         // Reverse
//         numbers.Reverse();

//         // Display all values
//         foreach (int number in numbers)
//         {
//             Console.WriteLine(number);
//         }

//         for (int i = 2; i < numbers.Count; i++)
//         {

//         }

//         // Clear the list
//         numbers.Clear();


//         // Ex 1 - Student
//         StudentNames();

//         // Ex 2 - Product
//         ProductPrices();

//         // Ex 3 - Department
//         DepartmentManagement();
//     }


//     // EXERCISE 1 - STUDENT NAMES
//     static void StudentNames()
//     {
//         List<string> names = new List<string>()
//         {
//             "Rahul", "Priya", "Arjun", "Sneha", "Kiran"
//         };

//         names.AddRange(new string[] { "Eshwar", "Sandhan" });

//         names.Insert(2, "Mythri");

//         names.Remove("Arjun");

//         names[names.IndexOf("Priya")] = "Anjali";

//         Console.WriteLine(names.Contains("Sneha"));

//         names.Sort();

//         Console.WriteLine(names.Count);

//         foreach (string name in names)
//         {
//             Console.WriteLine(name);
//         }
//     }


//     // EXERCISE 2 - PRODUCT PRICES
//     static void ProductPrices()
//     {
//         Dictionary<string, int> products = new Dictionary<string, int>()
//         {
//             {"Laptop", 55000},
//             {"Mouse", 800},
//             {"Keyboard", 1500},
//             {"Monitor", 12000},
//             {"Headphones", 2500}
//         };

//         // 1. Add Webcam
//         products.Add("Webcam", 3000);

//         // 2. Update Laptop price
//         products["Laptop"] = 52000;

//         // 3. Remove Mouse
//         products.Remove("Mouse");

//         // 4. Display Monitor price
//         Console.WriteLine(products["Monitor"]);

//         // 5. Check whether Printer exists
//         Console.WriteLine(products.ContainsKey("Printer"));

//         // 6. Attempt to add another Keyboard
//         Console.WriteLine(products.TryAdd("Keyboard", 2000));

//         // 7. Retrieve Printer price
//         if (products.TryGetValue("Printer", out int price))
//         {
//             Console.WriteLine(price);
//         }
//         else
//         {
//             Console.WriteLine("Printer not found");
//         }

//         // 8. Display all products and prices
//         foreach (var product in products)
//         {
//             Console.WriteLine($"{product.Key} : {product.Value}");
//         }

//         // 9. Display total number of products
//         Console.WriteLine(products.Count);
//     }


//     // EXERCISE 3 - DEPARTMENT MANAGEMENT
//     static void DepartmentManagement()
//     {
//         Dictionary<string, List<string>> departments =
//             new Dictionary<string, List<string>>()
//         {
//             {"IT", new List<string> {"Rahul", "Priya", "Arjun"}},
//             {"HR", new List<string> {"Sneha", "Kiran"}},
//             {"Finance", new List<string> {"Amit", "Neha"}}
//         };

//         // 1. Add a new employee to IT
//         departments["IT"].Add("Mythri");

//         // 2. Remove Kiran from HR
//         departments["HR"].Remove("Kiran");

//         // 3. Add Marketing department
//         departments.Add("Marketing",
//             new List<string> {"Eshwar", "Sandhan"});

//         // 4. Display only IT employees
//         foreach (string employee in departments["IT"])
//         {
//             Console.WriteLine(employee);
//         }

//         // 5. Display department and employee count
//         foreach (var department in departments)
//         {
//             Console.WriteLine(
//                 $"{department.Key} : {department.Value.Count}");
//         }

//         // 6. Display all departments and employees
//         foreach (var department in departments)
//         {
//             Console.WriteLine(department.Key);

//             foreach (string employee in department.Value)
//             {
//                 Console.WriteLine(employee);
//             }
//         }
//     }
// }

using System;
using System.Collections;

class Program
{
    public static void Main(string[] args)
    {
        Hashtable employees = new Hashtable();

        // 1. Add elements
        employees.Add(101, "Rahul");
        employees.Add(102, "Priya");
        employees.Add(103, "Arjun");

        // 2. Add different data types
        employees.Add("Department", "IT");
        employees.Add("Active", true);

        // 3. Access a value with casting
        string name = (string)employees[101]!;
        Console.WriteLine(name);

        // 4. Update a value
        employees[102] = "Anjali";

        // 5. Remove an element
        employees.Remove(103);

        // 6. Check if a key exists
        Console.WriteLine(employees.ContainsKey(101));

        // 7. Check if a value exists
        Console.WriteLine(employees.ContainsValue("Rahul"));

        // 8. Safely add an element
        if (!employees.ContainsKey(104))
        {
            employees.Add(104, "Sneha");
        }

        // 9. Display all keys
        foreach (var key in employees.Keys)
        {
            Console.WriteLine(key);
        }

        // 10. Display all values
        foreach (var value in employees.Values)
        {
            Console.WriteLine(value);
        }

        // 11. Display key-value pairs
        foreach (DictionaryEntry emp in employees)
        {
            Console.WriteLine($"{emp.Key} - {emp.Value}");
        }

        // 12. Count elements
        Console.WriteLine(employees.Count);

        // 13. Clear all elements
        employees.Clear();
    }
}