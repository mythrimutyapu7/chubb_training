// using System;
// using System.Collections.Generic;

// class Program
// {
//     public static void Main(string[] args)
//     {
//         HashSet<int> numbers = new HashSet<int>()
//         {
//             10, 20, 30, 40
//         };

//         // Add
//         numbers.Add(50);

//         // Add duplicate - returns False
//         Console.WriteLine(numbers.Add(20));

//         // Remove
//         numbers.Remove(30);

//         // Search
//         Console.WriteLine(numbers.Contains(40));

//         // Count
//         Console.WriteLine(numbers.Count);

//         // Display
//         foreach (int n in numbers)
//         {
//             Console.WriteLine(n);
//         }

//         // Union
//         HashSet<int> other = new HashSet<int>()
//         {
//             40, 50, 60, 70
//         };

//         numbers.UnionWith(other);

//         Console.WriteLine(string.Join(", ", numbers));

//         //Intersect 
//         numbers.IntersectWith(other);

//         Console.WriteLine(string.Join(", ", numbers));

//         //Except
//         numbers.ExceptWith(other);

//         Console.WriteLine(string.Join(", ", numbers));
//     }
// }











// using System;
// using System.Collections.Generic;

// class Program
// {
//     public static void Main(string[] args)
//     {
//         Stack<int> numbers = new Stack<int>();

//         numbers.Push(10);
//         numbers.Push(20);
//         numbers.Push(30);
//         numbers.Push(40);

//         Console.WriteLine("Stack: " + string.Join(", ", numbers));

//         Console.WriteLine("Peek: " + numbers.Peek()); // 40 -- read the element

//         Console.WriteLine("After Peek: " + string.Join(", ", numbers));

//         Console.WriteLine("Popped: " + numbers.Pop()); // 40 -- read the element and remove

//         Console.WriteLine("After Pop: " + string.Join(", ", numbers));

//         Console.WriteLine("Contains 20: " + numbers.Contains(20));

//         Console.WriteLine("Count: " + numbers.Count);

//         numbers.Push(50);

//         Console.WriteLine("After Push: " + string.Join(", ", numbers));

//         numbers.Clear();

//         Console.WriteLine("After Clear - Count: " + numbers.Count);
//     }


//     // google --- amazon --- flipkart --- stackoverflow -- history object of browser
// }









// using System;
// using System.Collections.Generic;

// class Program
// {
//     public static void Main(string[] args)
//     {
//         Queue<int> numbers = new Queue<int>();

//         // Add elements
//         numbers.Enqueue(10);
//         numbers.Enqueue(20);
//         numbers.Enqueue(30);
//         numbers.Enqueue(40);

//         Console.WriteLine("Queue: " + string.Join(", ", numbers));

//         // Read first element
//         Console.WriteLine("Peek: " + numbers.Peek());

//         // Remove first element
//         Console.WriteLine("Removed: " + numbers.Dequeue());

//         Console.WriteLine("Queue: " + string.Join(", ", numbers));

//         // Search
//         Console.WriteLine("Contains 20: " + numbers.Contains(20));

//         // Count
//         Console.WriteLine("Count: " + numbers.Count);

//         // Add another element
//         numbers.Enqueue(50);

//         Console.WriteLine("Queue: " + string.Join(", ", numbers));

//         // Clear
//         numbers.Clear();

//         Console.WriteLine("Count: " + numbers.Count);
//     }
// }











  using System;
  using System.Collections.Generic;

  class Program
  {
      public static void Main(string[] args)
      {
          SortedDictionary<int, string> employees =
              new SortedDictionary<int, string>();

          // 1. Add elements in random order
          employees.Add(104, "Sneha");
          employees.Add(102, "Priya");
          employees.Add(105, "Kiran");
          employees.Add(101, "Rahul");
          employees.Add(103, "Arjun");

          // 2. Display all elements
          foreach (var emp in employees)
          {
              Console.WriteLine($"{emp.Key} - {emp.Value}");
          }

          // 3. Access by key
          Console.WriteLine("Employee: " + employees[102]);

          // 4. Update a value
          employees[102] = "Anjali";

          // 5. Remove an element
          employees.Remove(103);

          // 6. Search by key
          Console.WriteLine("Key exists: " + employees.ContainsKey(101));

          // 7. Search by value
          Console.WriteLine("Value exists: " + employees.ContainsValue("Rahul"));

          // 8. Safely retrieve an element
          if (employees.TryGetValue(104, out string? name))
          {
              Console.WriteLine("Found: " + name);
          }

          // 9. Count elements
          Console.WriteLine("Count: " + employees.Count);

          // 10. Display updated collection
          Console.WriteLine("Updated collection:");

          foreach (var emp in employees)
          {
              Console.WriteLine($"{emp.Key} - {emp.Value}");
          }

          // 11. Clear collection
          employees.Clear();
      }
  }