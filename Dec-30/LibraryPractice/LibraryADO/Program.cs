using Microsoft.Data.SqlClient;

string connectionString =
    "Server=localhost,1433;" +
    "Database=LibraryPracticeDB;" +
    "User Id=sa;" +
    "Password=SqlServer@2025Dev;" +
    "TrustServerCertificate=True;";

using (SqlConnection connection = new SqlConnection(connectionString))
{
    connection.Open();

    Console.WriteLine("Database connected successfully!");
}

Console.WriteLine("Database connection closed!");

using (SqlConnection connection = new SqlConnection(connectionString))
{
    connection.Open();

    string query = "SELECT * FROM Books";

    using SqlCommand command = new SqlCommand(query, connection);

    using SqlDataReader reader = command.ExecuteReader();

    Console.WriteLine("\nAll Books:");

    while (reader.Read())
    {
        Console.WriteLine(
            $"{reader["Id"]} | {reader["Title"]} | " +
            $"{reader["Category"]} | {reader["AvailableCopies"]}"
        );
    }
}

Console.Write("\nEnter category: ");
string category = Console.ReadLine() ?? "";

using (SqlConnection connection = new SqlConnection(connectionString))
{
    connection.Open();

    string query = "SELECT * FROM Books WHERE Category = @Category";

    using SqlCommand command = new SqlCommand(query, connection);

    command.Parameters.AddWithValue("@Category", category);

    using SqlDataReader reader = command.ExecuteReader();

    Console.WriteLine("\nMatching Books:");

    if (!reader.HasRows)
    {
        Console.WriteLine("No books found.");
    }

    while (reader.Read())
    {
        Console.WriteLine(
            $"{reader["Id"]} | {reader["Title"]} | " +
            $"{reader["Category"]} | {reader["AvailableCopies"]}"
        );
    }
}
int newBookId = 0;

using (SqlConnection connection = new SqlConnection(connectionString))
{
    connection.Open();

    string query = @"INSERT INTO Books (Title, Category, AvailableCopies)
                     VALUES (@Title, @Category, @AvailableCopies);
                     SET @NewId = SCOPE_IDENTITY();";

    using SqlCommand command = new SqlCommand(query, connection);

    command.Parameters.AddWithValue("@Title", "Data Structures");
    command.Parameters.AddWithValue("@Category", "Technology");
    command.Parameters.AddWithValue("@AvailableCopies", 5);

    SqlParameter idParameter = command.Parameters.Add(
        "@NewId", System.Data.SqlDbType.Int);

    idParameter.Direction = System.Data.ParameterDirection.Output;

    int rows = command.ExecuteNonQuery();

    newBookId = (int)idParameter.Value;

    Console.WriteLine($"\nInserted rows: {rows}");
    Console.WriteLine($"New Book ID: {newBookId}");
}

using (SqlConnection connection = new SqlConnection(connectionString))
{
    connection.Open();

    string query = @"UPDATE Books
                     SET AvailableCopies = @Copies
                     WHERE Id = @Id";

    using SqlCommand command = new SqlCommand(query, connection);

    command.Parameters.AddWithValue("@Copies", 7);
    command.Parameters.AddWithValue("@Id", newBookId);

    int rows = command.ExecuteNonQuery();

    Console.WriteLine($"\nUpdated rows: {rows}");
}
using (SqlConnection connection = new SqlConnection(connectionString))
{
    connection.Open();

    string query = "DELETE FROM Books WHERE Id = @Id";

    using SqlCommand command = new SqlCommand(query, connection);

    command.Parameters.AddWithValue("@Id", newBookId);

    int rows = command.ExecuteNonQuery();

    Console.WriteLine($"Deleted rows: {rows}");
}
using (SqlConnection connection = new SqlConnection(connectionString))
{
    connection.Open();

    string query = "SELECT COUNT(*) FROM Books";

    using SqlCommand command = new SqlCommand(query, connection);

    int totalBooks = (int)command.ExecuteScalar()!;

    Console.WriteLine($"\nTotal Books: {totalBooks}");
}
void BorrowBook(int bookId, string loanCode, string borrower)
{
    using SqlConnection connection =
        new SqlConnection(connectionString);

    connection.Open();

    using SqlTransaction transaction =
        connection.BeginTransaction();

    try
    {
        // Reduce available copies
        string updateQuery = @"UPDATE Books
                               SET AvailableCopies = AvailableCopies - 1
                               WHERE Id = @Id
                               AND AvailableCopies > 0";

        using SqlCommand updateCommand =
            new SqlCommand(updateQuery, connection, transaction);

        updateCommand.Parameters.AddWithValue("@Id", bookId);

        int rows = updateCommand.ExecuteNonQuery();

        if (rows == 0)
        {
            throw new Exception("Book unavailable or not found.");
        }

        // Insert loan record
        string insertQuery = @"INSERT INTO BookLoans
                               (LoanCode, BookId, Borrower)
                               VALUES (@LoanCode, @BookId, @Borrower)";

        using SqlCommand insertCommand =
            new SqlCommand(insertQuery, connection, transaction);

        insertCommand.Parameters.AddWithValue("@LoanCode", loanCode);
        insertCommand.Parameters.AddWithValue("@BookId", bookId);
        insertCommand.Parameters.AddWithValue("@Borrower", borrower);

        insertCommand.ExecuteNonQuery();

        // Commit both operations
        transaction.Commit();

        Console.WriteLine("Book borrowed successfully!");
    }
    catch (Exception ex)
    {
        transaction.Rollback();

        Console.WriteLine("Transaction rolled back.");
        Console.WriteLine($"Reason: {ex.Message}");
    }
}
void CheckStock(int bookId)
{
    using SqlConnection connection =
        new SqlConnection(connectionString);

    connection.Open();

    string query = @"SELECT AvailableCopies
                     FROM Books WHERE Id = @Id";

    using SqlCommand command =
        new SqlCommand(query, connection);

    command.Parameters.AddWithValue("@Id", bookId);

    object? result = command.ExecuteScalar();

    Console.WriteLine($"Available Copies: {result}");
}
Console.WriteLine("\nBefore Borrowing:");
CheckStock(1);

Console.WriteLine("\nFirst Borrowing Attempt:");
BorrowBook(1, "L003", "Anil");
CheckStock(1);

Console.WriteLine("\nSecond Borrowing Attempt:");
BorrowBook(1, "L003", "Anil");
CheckStock(1);