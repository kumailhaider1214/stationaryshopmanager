using System.Globalization;
using App.Core.Data;
using App.Core.Enums;
using App.Core.Interfaces;
using App.Core.Models;
using Microsoft.Data.Sqlite;

namespace App.Core.Services;

public sealed class SQLiteOrderService : IOrderService
{
    private readonly SQLiteDatabase _database;

    public SQLiteOrderService(SQLiteDatabase database)
    {
        _database = database;
    }

    public void Add(Order order)
    {
        if (order == null)
            throw new ArgumentNullException(nameof(order));

        EnsureId(order);

        using var connection = _database.OpenConnection();
        using var transaction = connection.BeginTransaction();

        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = @"INSERT INTO Orders (Id, CustomerId, Status, OrderDate)
VALUES ($id, $customerId, $status, $date);";
        command.Parameters.AddWithValue("$id", order.Id.ToString());
        command.Parameters.AddWithValue("$customerId", order.CustomerId?.ToString());
        command.Parameters.AddWithValue("$status", (int)order.Status);
        command.Parameters.AddWithValue("$date", order.Date.ToString("O", CultureInfo.InvariantCulture));
        command.ExecuteNonQuery();

        InsertItems(connection, transaction, order);

        transaction.Commit();
    }

    public List<Order> GetAll()
    {
        var results = new List<Order>();
        using var connection = _database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"SELECT Id, CustomerId, Status, OrderDate FROM Orders ORDER BY OrderDate DESC;";

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            var order = MapOrder(reader);
            order.Items = LoadItems(connection, order.Id);
            results.Add(order);
        }

        return results;
    }

    public Order? GetById(Guid id)
    {
        using var connection = _database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"SELECT Id, CustomerId, Status, OrderDate FROM Orders WHERE Id = $id;";
        command.Parameters.AddWithValue("$id", id.ToString());

        using var reader = command.ExecuteReader();
        if (!reader.Read())
            return null;

        var order = MapOrder(reader);
        order.Items = LoadItems(connection, order.Id);
        return order;
    }

    public void Update(Order order)
    {
        if (order == null)
            throw new ArgumentNullException(nameof(order));

        EnsureId(order);

        using var connection = _database.OpenConnection();
        using var transaction = connection.BeginTransaction();

        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = @"UPDATE Orders SET CustomerId = $customerId, Status = $status, OrderDate = $date WHERE Id = $id;";
        command.Parameters.AddWithValue("$id", order.Id.ToString());
        command.Parameters.AddWithValue("$customerId", order.CustomerId?.ToString());
        command.Parameters.AddWithValue("$status", (int)order.Status);
        command.Parameters.AddWithValue("$date", order.Date.ToString("O", CultureInfo.InvariantCulture));

        var rows = command.ExecuteNonQuery();
        if (rows == 0)
            throw new InvalidOperationException("Order not found.");

        using var deleteCommand = connection.CreateCommand();
        deleteCommand.Transaction = transaction;
        deleteCommand.CommandText = @"DELETE FROM OrderItems WHERE OrderId = $orderId;";
        deleteCommand.Parameters.AddWithValue("$orderId", order.Id.ToString());
        deleteCommand.ExecuteNonQuery();

        InsertItems(connection, transaction, order);

        transaction.Commit();
    }

    public void Delete(Guid id)
    {
        using var connection = _database.OpenConnection();
        using var transaction = connection.BeginTransaction();

        using var deleteItems = connection.CreateCommand();
        deleteItems.Transaction = transaction;
        deleteItems.CommandText = @"DELETE FROM OrderItems WHERE OrderId = $orderId;";
        deleteItems.Parameters.AddWithValue("$orderId", id.ToString());
        deleteItems.ExecuteNonQuery();

        using var deleteOrder = connection.CreateCommand();
        deleteOrder.Transaction = transaction;
        deleteOrder.CommandText = @"DELETE FROM Orders WHERE Id = $id;";
        deleteOrder.Parameters.AddWithValue("$id", id.ToString());
        deleteOrder.ExecuteNonQuery();

        transaction.Commit();
    }

    private static void EnsureId(Order order)
    {
        if (order.Id == Guid.Empty)
            order.Id = Guid.NewGuid();
    }

    private static void InsertItems(SqliteConnection connection, SqliteTransaction transaction, Order order)
    {
        if (order.Items == null || order.Items.Count == 0)
            return;

        foreach (var item in order.Items)
        {
            if (item.Id == Guid.Empty)
                item.Id = Guid.NewGuid();

            using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = @"INSERT INTO OrderItems (Id, OrderId, ProductId, ProductName, Qty, UnitPrice)
VALUES ($id, $orderId, $productId, $productName, $qty, $unitPrice);";
            command.Parameters.AddWithValue("$id", item.Id.ToString());
            command.Parameters.AddWithValue("$orderId", order.Id.ToString());
            command.Parameters.AddWithValue("$productId", item.ProductId?.ToString());
            command.Parameters.AddWithValue("$productName", item.ProductName);
            command.Parameters.AddWithValue("$qty", item.Qty);
            command.Parameters.AddWithValue("$unitPrice", item.UnitPrice);
            command.ExecuteNonQuery();
        }
    }

    private static Order MapOrder(SqliteDataReader reader)
    {
        return new Order
        {
            Id = Guid.Parse(reader.GetString(0)),
            CustomerId = reader.IsDBNull(1) ? null : Guid.Parse(reader.GetString(1)),
            Status = reader.IsDBNull(2) ? OrderStatusEnum.Pending : (OrderStatusEnum)reader.GetInt32(2),
            Date = reader.IsDBNull(3)
                ? DateTime.UtcNow
                : DateTime.Parse(reader.GetString(3), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind),
            Items = new List<OrderItem>()
        };
    }

    private static List<OrderItem> LoadItems(SqliteConnection connection, Guid orderId)
    {
        var items = new List<OrderItem>();
        using var command = connection.CreateCommand();
        command.CommandText = @"SELECT Id, ProductId, ProductName, Qty, UnitPrice FROM OrderItems WHERE OrderId = $orderId;";
        command.Parameters.AddWithValue("$orderId", orderId.ToString());

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            items.Add(new OrderItem
            {
                Id = Guid.Parse(reader.GetString(0)),
                ProductId = reader.IsDBNull(1) ? null : Guid.Parse(reader.GetString(1)),
                ProductName = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                Qty = reader.IsDBNull(3) ? 0 : reader.GetInt32(3),
                UnitPrice = reader.IsDBNull(4) ? 0m : Convert.ToDecimal(reader.GetDouble(4))
            });
        }

        return items;
    }
}
