using Microsoft.Data.SqlClient;
using Dapper;
using LibraryDapper;

string connectionString =
    "Server=localhost,1433;" +
    "Database=LibraryPracticeDB;" +
    "User Id=sa;" +
    "Password=YOUR_PASSWORD;" +
    "TrustServerCertificate=True;";

using (SqlConnection connection = new SqlConnection(connectionString))
{
    connection.Open();

    string query = "SELECT * FROM Books";

    var books = connection.Query<Book>(query);

    Console.WriteLine("All Books:");

    foreach (Book book in books)
    {
        book.DisplayDetails();
    }
}
Console.Write("\nEnter Book ID: ");

if (int.TryParse(Console.ReadLine(), out int bookId))
{
    using SqlConnection connection =
        new SqlConnection(connectionString);

    connection.Open();

    string query = "SELECT * FROM Books WHERE Id = @Id";

    Book? book = connection.QueryFirstOrDefault<Book>(
        query,
        new { Id = bookId }
    );

    if (book != null)
    {
        book.DisplayDetails();
    }
    else
    {
        Console.WriteLine("Book not found.");
    }
}
else
{
    Console.WriteLine("Invalid Book ID.");
}
int newBookId;

using (SqlConnection connection = new SqlConnection(connectionString))
{
    connection.Open();

    string query = @"INSERT INTO Books (Title, Category, AvailableCopies)
                     VALUES (@Title, @Category, @AvailableCopies);
                     SET @NewId = SCOPE_IDENTITY();";

    var parameters = new DynamicParameters();

    parameters.Add("Title", "Computer Networks");
    parameters.Add("Category", "Technology");
    parameters.Add("AvailableCopies", 4);

    parameters.Add("NewId",
        dbType: System.Data.DbType.Int32,
        direction: System.Data.ParameterDirection.Output);

    int rows = connection.Execute(query, parameters);

    newBookId = parameters.Get<int>("NewId");

    Console.WriteLine($"\nInserted rows: {rows}");
    Console.WriteLine($"New Book ID: {newBookId}");
}
using (SqlConnection connection = new SqlConnection(connectionString))
{
    connection.Open();

    string query = @"UPDATE Books
                     SET AvailableCopies = @Copies
                     WHERE Id = @Id";

    int rows = connection.Execute(query, new
    {
        Copies = 9,
        Id = newBookId
    });

    Console.WriteLine($"Updated rows: {rows}");
}
using (SqlConnection connection = new SqlConnection(connectionString))
{
    connection.Open();

    string query = "DELETE FROM Books WHERE Id = @Id";

    int rows = connection.Execute(query, new
    {
        Id = newBookId
    });

    Console.WriteLine($"Deleted rows: {rows}");
}
using (SqlConnection connection = new SqlConnection(connectionString))
{
    await connection.OpenAsync();

    string query = "SELECT * FROM Books";

    var books = await connection.QueryAsync<Book>(query);

    Console.WriteLine("\nBooks retrieved asynchronously:");

    foreach (Book book in books)
    {
        book.DisplayDetails();
    }
}
using (SqlConnection connection = new SqlConnection(connectionString))
{
    await connection.OpenAsync();

    string query = @"INSERT INTO Books (Title, Category, AvailableCopies)
                     VALUES (@Title, @Category, @AvailableCopies)";

    int rows = await connection.ExecuteAsync(query, new
    {
        Title = "Nature Guide",
        Category = "Science",
        AvailableCopies = 3
    });

    Console.WriteLine($"\nAsynchronously inserted rows: {rows}");

    var books = await connection.QueryAsync<Book>(
        "SELECT * FROM Books"
    );

    Console.WriteLine("\nFinal Books:");

    foreach (Book book in books)
    {
        book.DisplayDetails();
    }
}