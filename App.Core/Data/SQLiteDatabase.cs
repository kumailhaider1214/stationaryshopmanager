using Microsoft.Data.Sqlite;

namespace App.Core.Data;

public sealed class SQLiteDatabase
{
    public SQLiteDatabase(string dbFilePath)
    {
        if (string.IsNullOrWhiteSpace(dbFilePath))
            throw new ArgumentException("Database file path is required.", nameof(dbFilePath));

        DbFilePath = dbFilePath;
        var directory = Path.GetDirectoryName(dbFilePath);
        if (!string.IsNullOrWhiteSpace(directory))
            Directory.CreateDirectory(directory);

        ConnectionString = new SqliteConnectionStringBuilder
        {
            DataSource = DbFilePath,
            ForeignKeys = false
        }.ToString();
    }

    public string DbFilePath { get; }
    public string ConnectionString { get; }

    public SqliteConnection OpenConnection()
    {
        var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        return connection;
    }

    public void EnsureCreated()
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"
CREATE TABLE IF NOT EXISTS Products (
    Id TEXT PRIMARY KEY,
    Name TEXT NULL,
    Category INTEGER NULL,
    Price REAL NULL,
    StockQty INTEGER NULL
);

CREATE TABLE IF NOT EXISTS Customers (
    Id TEXT PRIMARY KEY,
    Name TEXT NULL,
    Phone TEXT NULL,
    Email TEXT NULL
);

CREATE TABLE IF NOT EXISTS Orders (
    Id TEXT PRIMARY KEY,
    CustomerId TEXT NULL,
    Status INTEGER NULL,
    OrderDate TEXT NULL
);

CREATE TABLE IF NOT EXISTS OrderItems (
    Id TEXT PRIMARY KEY,
    OrderId TEXT NULL,
    ProductId TEXT NULL,
    ProductName TEXT NULL,
    Qty INTEGER NULL,
    UnitPrice REAL NULL
);
";
        command.ExecuteNonQuery();
    }
}
