using App.Core.Data;
using App.Core.Interfaces;
using App.Core.Models;
using Microsoft.Data.Sqlite;

namespace App.Core.Services;

public sealed class SQLiteCustomerService : ICustomerService
{
    private readonly SQLiteDatabase _database;

    public SQLiteCustomerService(SQLiteDatabase database)
    {
        _database = database;
    }

    public void Add(Customer customer)
    {
        if (customer == null)
            throw new ArgumentNullException(nameof(customer));

        EnsureId(customer);

        using var connection = _database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"INSERT INTO Customers (Id, Name, Phone, Email)
VALUES ($id, $name, $phone, $email);";
        command.Parameters.AddWithValue("$id", customer.Id.ToString());
        command.Parameters.AddWithValue("$name", customer.Name);
        command.Parameters.AddWithValue("$phone", customer.Phone);
        command.Parameters.AddWithValue("$email", customer.Email);
        command.ExecuteNonQuery();
    }

    public List<Customer> GetAll()
    {
        var results = new List<Customer>();
        using var connection = _database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"SELECT Id, Name, Phone, Email FROM Customers ORDER BY Name;";

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            results.Add(MapCustomer(reader));
        }

        return results;
    }

    public Customer? GetById(Guid id)
    {
        using var connection = _database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"SELECT Id, Name, Phone, Email FROM Customers WHERE Id = $id;";
        command.Parameters.AddWithValue("$id", id.ToString());

        using var reader = command.ExecuteReader();
        if (!reader.Read())
            return null;

        return MapCustomer(reader);
    }

    public void Update(Customer customer)
    {
        if (customer == null)
            throw new ArgumentNullException(nameof(customer));

        EnsureId(customer);

        using var connection = _database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"UPDATE Customers SET Name = $name, Phone = $phone, Email = $email WHERE Id = $id;";
        command.Parameters.AddWithValue("$id", customer.Id.ToString());
        command.Parameters.AddWithValue("$name", customer.Name);
        command.Parameters.AddWithValue("$phone", customer.Phone);
        command.Parameters.AddWithValue("$email", customer.Email);

        var rows = command.ExecuteNonQuery();
        if (rows == 0)
            throw new InvalidOperationException("Customer not found.");
    }

    public void Delete(Guid id)
    {
        using var connection = _database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"DELETE FROM Customers WHERE Id = $id;";
        command.Parameters.AddWithValue("$id", id.ToString());
        command.ExecuteNonQuery();
    }

    private static void EnsureId(Customer customer)
    {
        if (customer.Id == Guid.Empty)
            customer.Id = Guid.NewGuid();
    }

    private static Customer MapCustomer(SqliteDataReader reader)
    {
        return new Customer
        {
            Id = Guid.Parse(reader.GetString(0)),
            Name = reader.IsDBNull(1) ? string.Empty : reader.GetString(1),
            Phone = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
            Email = reader.IsDBNull(3) ? string.Empty : reader.GetString(3)
        };
    }
}
