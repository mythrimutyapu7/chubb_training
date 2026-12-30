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