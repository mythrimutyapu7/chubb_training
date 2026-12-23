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











using System;
using System.Collections.Generic;

class Program
{
    public static void Main(string[] args)
    {
        Stack<int> numbers = new Stack<int>();

        numbers.Push(10);
        numbers.Push(20);
        numbers.Push(30);
        numbers.Push(40);

        Console.WriteLine("Stack: " + string.Join(", ", numbers));

        Console.WriteLine("Peek: " + numbers.Peek()); // 40 -- read the element

        Console.WriteLine("After Peek: " + string.Join(", ", numbers));

        Console.WriteLine("Popped: " + numbers.Pop()); // 40 -- read the element and remove

        Console.WriteLine("After Pop: " + string.Join(", ", numbers));

        Console.WriteLine("Contains 20: " + numbers.Contains(20));

        Console.WriteLine("Count: " + numbers.Count);

        numbers.Push(50);

        Console.WriteLine("After Push: " + string.Join(", ", numbers));

        numbers.Clear();

        Console.WriteLine("After Clear - Count: " + numbers.Count);
    }


    // google --- amazon --- flipkart --- stackoverflow -- history object of browser
}