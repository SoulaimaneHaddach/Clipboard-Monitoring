using ClipboardManager.Models;
using Microsoft.Data.Sqlite;

namespace ClipboardManager.Services;

public class DatabaseService
{
    private readonly string _connectionString;

    public DatabaseService()
    {
        string databasePath = System.IO.Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            "clipboard.db"
        );

        _connectionString = $"Data Source={databasePath}";

        InitializeDatabase();
    }

    private void InitializeDatabase()
    {
        using var connection = new SqliteConnection(_connectionString);

        connection.Open();

        string commandText = @"
            CREATE TABLE IF NOT EXISTS ClipboardItems (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Content TEXT NOT NULL,
                CreatedAt TEXT NOT NULL,
                IsPinned INTEGER NOT NULL DEFAULT 0
            );
        ";

        using var command = new SqliteCommand(commandText, connection);

        command.ExecuteNonQuery();
    }

    public List<ClipboardItem> GetItems()
    {
        var items = new List<ClipboardItem>();

        using var connection = new SqliteConnection(_connectionString);

        connection.Open();

        string query = @"
            SELECT Id, Content, CreatedAt, IsPinned
            FROM ClipboardItems
            ORDER BY IsPinned DESC, CreatedAt DESC;
        ";

        using var command = new SqliteCommand(query, connection);

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            items.Add(new ClipboardItem
            {
                Id = reader.GetInt32(0),
                Content = reader.GetString(1),
                CreatedAt = DateTime.Parse(reader.GetString(2)),
                IsPinned = reader.GetInt32(3) == 1
            });
        }

        return items;
    }

    public ClipboardItem AddItem(string content)
    {
        using var connection = new SqliteConnection(_connectionString);

        connection.Open();

        DateTime createdAt = DateTime.Now;

        string query = @"
            INSERT INTO ClipboardItems
            (Content, CreatedAt, IsPinned)
            VALUES
            (@content, @createdAt, 0);

            SELECT last_insert_rowid();
        ";

        using var command = new SqliteCommand(query, connection);

        command.Parameters.AddWithValue("@content", content);
        command.Parameters.AddWithValue(
            "@createdAt",
            createdAt.ToString("O")
        );

        int id = Convert.ToInt32(command.ExecuteScalar());

        return new ClipboardItem
        {
            Id = id,
            Content = content,
            CreatedAt = createdAt,
            IsPinned = false
        };
    }

    public void TogglePin(ClipboardItem item)
    {
        using var connection = new SqliteConnection(_connectionString);

        connection.Open();

        item.IsPinned = !item.IsPinned;

        string query = @"
            UPDATE ClipboardItems
            SET IsPinned = @isPinned
            WHERE Id = @id;
        ";

        using var command = new SqliteCommand(query, connection);

        command.Parameters.AddWithValue(
            "@isPinned",
            item.IsPinned ? 1 : 0
        );

        command.Parameters.AddWithValue("@id", item.Id);

        command.ExecuteNonQuery();
    }

    public void DeleteItem(int id)
    {
        using var connection = new SqliteConnection(_connectionString);

        connection.Open();

        string query = @"
            DELETE FROM ClipboardItems
            WHERE Id = @id;
        ";

        using var command = new SqliteCommand(query, connection);

        command.Parameters.AddWithValue("@id", id);

        command.ExecuteNonQuery();
    }
}