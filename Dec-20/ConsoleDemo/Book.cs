namespace ConsoleDemo;

public class Book
{
    public int BookId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public bool IsAvailable { get; set; } = true;

    public void BorrowBook()
    {
        if (IsAvailable)
        {
            IsAvailable = false;
            Console.WriteLine("Book borrowed successfully.");
        }
        else
        {
            Console.WriteLine("Book is not available.");
        }
    }

    public void ReturnBook()
    {
        IsAvailable = true;
        Console.WriteLine("Book returned successfully.");
    }

    public void DisplayDetails()
    {
        Console.WriteLine($"Book ID: {BookId}");
        Console.WriteLine($"Title: {Title}");
        Console.WriteLine($"Author: {Author}");
        Console.WriteLine($"Available: {IsAvailable}");
    }
}