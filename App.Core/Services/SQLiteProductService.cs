using App.Core.Data;
using App.Core.Enums;
using App.Core.Interfaces;
using App.Core.Models;
using Microsoft.Data.Sqlite;
using System.Threading;
using System.Threading.Tasks;

namespace App.Core.Services;

public sealed class SQLiteProductService : IProductService
{
    private readonly SQLiteDatabase _database;

    public SQLiteProductService(SQLiteDatabase database)
    {
        _database = database;
    }

    public void Add(Product product)
    {
        if (product == null)
            throw new ArgumentNullException(nameof(product));

        EnsureId(product);

        using var connection = _database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"INSERT INTO Products (Id, Name, Category, Price, StockQty)
VALUES ($id, $name, $category, $price, $stock);";
        command.Parameters.AddWithValue("$id", product.Id.ToString());
        command.Parameters.AddWithValue("$name", product.Name);
        command.Parameters.AddWithValue("$category", (int)product.Category);
        command.Parameters.AddWithValue("$price", product.Price);
        command.Parameters.AddWithValue("$stock", product.StockQty);
        command.ExecuteNonQuery();
    }

    public List<Product> GetAll(ProductCategoryEnum? category = null)
    {
        var results = new List<Product>();
        using var connection = _database.OpenConnection();
        using var command = connection.CreateCommand();
        if (category.HasValue)
        {
            command.CommandText = @"SELECT Id, Name, Category, Price, StockQty FROM Products WHERE Category = $category ORDER BY Name;";
            command.Parameters.AddWithValue("$category", (int)category.Value);
        }
        else
        {
            command.CommandText = @"SELECT Id, Name, Category, Price, StockQty FROM Products ORDER BY Name;";
        }

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            results.Add(MapProduct(reader));
        }

        return results;
    }

    public Task<List<Product>> GetAllAsync(ProductCategoryEnum? category = null, CancellationToken cancellationToken = default)
    {
        return Task.Run(() =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            return GetAll(category);
        }, cancellationToken);
    }

    public Product? GetById(Guid id)
    {
        using var connection = _database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"SELECT Id, Name, Category, Price, StockQty FROM Products WHERE Id = $id;";
        command.Parameters.AddWithValue("$id", id.ToString());

        using var reader = command.ExecuteReader();
        if (!reader.Read())
            return null;

        return MapProduct(reader);
    }

    public void Update(Product product)
    {
        if (product == null)
            throw new ArgumentNullException(nameof(product));

        EnsureId(product);

        using var connection = _database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"UPDATE Products SET Name = $name, Category = $category, Price = $price, StockQty = $stock WHERE Id = $id;";
        command.Parameters.AddWithValue("$id", product.Id.ToString());
        command.Parameters.AddWithValue("$name", product.Name);
        command.Parameters.AddWithValue("$category", (int)product.Category);
        command.Parameters.AddWithValue("$price", product.Price);
        command.Parameters.AddWithValue("$stock", product.StockQty);

        var rows = command.ExecuteNonQuery();
        if (rows == 0)
            throw new InvalidOperationException("Product not found.");
    }

    public void Delete(Guid id)
    {
        using var connection = _database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"DELETE FROM Products WHERE Id = $id;";
        command.Parameters.AddWithValue("$id", id.ToString());
        command.ExecuteNonQuery();
    }

    private static void EnsureId(Product product)
    {
        if (product.Id == Guid.Empty)
            product.Id = Guid.NewGuid();
    }

    private static Product MapProduct(SqliteDataReader reader)
    {
        return new Product
        {
            Id = Guid.Parse(reader.GetString(0)),
            Name = reader.IsDBNull(1) ? string.Empty : reader.GetString(1),
            Category = reader.IsDBNull(2) ? ProductCategoryEnum.Pens : (ProductCategoryEnum)reader.GetInt32(2),
            Price = reader.IsDBNull(3) ? 0m : Convert.ToDecimal(reader.GetDouble(3)),
            StockQty = reader.IsDBNull(4) ? 0 : reader.GetInt32(4)
        };
    }
}
