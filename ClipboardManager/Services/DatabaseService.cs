using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Data.Sqlite;
using ClipboardManager.Models;

namespace ClipboardManager.Services
{
    public class DatabaseService
    {
        private readonly string _connectionString;

        public DatabaseService()
        {
            string folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "ClipboardManager");

            Directory.CreateDirectory(folder);

            string dbPath = Path.Combine(folder, "clipboard.db");
            _connectionString = $"Data Source={dbPath}";

            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                CREATE TABLE IF NOT EXISTS ClipboardItems (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Content TEXT NOT NULL,
                    CopiedAt TEXT NOT NULL,
                    IsPinned INTEGER NOT NULL
                );";
            command.ExecuteNonQuery();
        }

        public void Insert(ClipboardItem item)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO ClipboardItems (Content, CopiedAt, IsPinned)
                VALUES ($content, $copiedAt, $isPinned);";

            command.Parameters.AddWithValue("$content", item.Content);
            command.Parameters.AddWithValue("$copiedAt", item.CopiedAt.ToString("o"));
            command.Parameters.AddWithValue("$isPinned", item.IsPinned ? 1 : 0);

            command.ExecuteNonQuery();
        }

        public List<ClipboardItem> GetAll()
        {
            var items = new List<ClipboardItem>();

            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                SELECT Id, Content, CopiedAt, IsPinned
                FROM ClipboardItems
                ORDER BY CopiedAt DESC;";

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                items.Add(new ClipboardItem
                {
                    Id = reader.GetInt32(0),
                    Content = reader.GetString(1),
                    CopiedAt = DateTime.Parse(reader.GetString(2)),
                    IsPinned = reader.GetInt32(3) == 1
                });
            }

            return items;
        }

        public void SetPinned(int id, bool isPinned)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                UPDATE ClipboardItems
                SET IsPinned = $isPinned
                WHERE Id = $id;";

            command.Parameters.AddWithValue("$isPinned", isPinned ? 1 : 0);
            command.Parameters.AddWithValue("$id", id);

            command.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM ClipboardItems WHERE Id = $id;";
            command.Parameters.AddWithValue("$id", id);

            command.ExecuteNonQuery();
        }
    }
}