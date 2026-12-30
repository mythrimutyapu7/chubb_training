namespace LibraryDapper;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Category { get; set; } = "";
    public int AvailableCopies { get; set; }

    public void DisplayDetails()
    {
        Console.WriteLine(
            $"{Id} | {Title} | {Category} | {AvailableCopies}"
        );
    }
}