using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using UaiDasTpn3Pt2.Models;

namespace UaiDasTpn3Pt2.DataAccess;

public class ProductRepository(DatabaseConnection dbConnection)
{
    public async Task<List<Product>> GetAllAsync()
    {
        const string sql = """
                           SELECT p.Id, p.Name, p.Description, p.Price, p.Stock, p.CategoryId, p.CreatedAt, p.UpdatedAt, c.Name as CategoryName
                           FROM Products p
                           LEFT JOIN Categories c ON p.CategoryId = c.Id
                           ORDER BY p.Name
                           """;

        var products = new List<Product>();

        await using SqlConnection connection = dbConnection.GetConnection();
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        await using SqlDataReader? reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            products.Add(new Product
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Description = reader.GetString(2),
                Price = reader.GetDecimal(3),
                Stock = reader.GetInt32(4),
                CategoryId = reader.GetInt32(5),
                CreatedAt = reader.GetDateTime(6),
                UpdatedAt = reader.GetDateTime(7),
                CategoryName = reader.IsDBNull(8) ? "Sin categoría" : reader.GetString(8)
            });
        }

        return products;
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        const string sql = """
                           SELECT p.Id, p.Name, p.Description, p.Price, p.Stock, p.CategoryId, p.CreatedAt, p.UpdatedAt, c.Name as CategoryName
                           FROM Products p
                           LEFT JOIN Categories c ON p.CategoryId = c.Id
                           WHERE p.Id = @Id
                           """;

        await using SqlConnection connection = dbConnection.GetConnection();
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);

        await using SqlDataReader? reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return new Product
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Description = reader.GetString(2),
                Price = reader.GetDecimal(3),
                Stock = reader.GetInt32(4),
                CategoryId = reader.GetInt32(5),
                CreatedAt = reader.GetDateTime(6),
                UpdatedAt = reader.GetDateTime(7),
                CategoryName = reader.IsDBNull(8) ? "Sin categoría" : reader.GetString(8)
            };
        }

        return null;
    }

    public async Task<bool> CreateAsync(Product product)
    {
        const string sql = """
                           INSERT INTO Products (Name, Description, Price, Stock, CategoryId, CreatedAt, UpdatedAt)
                           VALUES (@Name, @Description, @Price, @Stock, @CategoryId, @CreatedAt, @UpdatedAt)
                           """;

        await using SqlConnection connection = dbConnection.GetConnection();
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Name", product.Name);
        command.Parameters.AddWithValue("@Description", product.Description);
        command.Parameters.AddWithValue("@Price", product.Price);
        command.Parameters.AddWithValue("@Stock", product.Stock);
        command.Parameters.AddWithValue("@CategoryId", product.CategoryId);
        command.Parameters.AddWithValue("@CreatedAt", product.CreatedAt);
        command.Parameters.AddWithValue("@UpdatedAt", product.UpdatedAt);

        int result = await command.ExecuteNonQueryAsync();
        return result > 0;
    }

    public async Task<bool> UpdateAsync(Product product)
    {
        const string sql = """
                           UPDATE Products
                           SET Name = @Name, Description = @Description, Price = @Price,
                               Stock = @Stock, CategoryId = @CategoryId, UpdatedAt = @UpdatedAt
                           WHERE Id = @Id
                           """;

        await using SqlConnection connection = dbConnection.GetConnection();
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", product.Id);
        command.Parameters.AddWithValue("@Name", product.Name);
        command.Parameters.AddWithValue("@Description", product.Description);
        command.Parameters.AddWithValue("@Price", product.Price);
        command.Parameters.AddWithValue("@Stock", product.Stock);
        command.Parameters.AddWithValue("@CategoryId", product.CategoryId);
        command.Parameters.AddWithValue("@UpdatedAt", DateTime.Now);

        int result = await command.ExecuteNonQueryAsync();
        return result > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string sql = """
                           DELETE FROM Products
                           WHERE Id = @Id
                           """;

        await using SqlConnection connection = dbConnection.GetConnection();
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);

        int result = await command.ExecuteNonQueryAsync();
        return result > 0;
    }

    public async Task<List<Product>> SearchAsync(string searchTerm)
    {
        const string sql = """
                           SELECT p.Id, p.Name, p.Description, p.Price, p.Stock, p.CategoryId, p.CreatedAt, p.UpdatedAt, c.Name as CategoryName
                           FROM Products p
                           LEFT JOIN Categories c ON p.CategoryId = c.Id
                           WHERE p.Name LIKE @SearchTerm OR p.Description LIKE @SearchTerm
                           ORDER BY p.Name
                           """;

        var products = new List<Product>();
        string searchPattern = $"%{searchTerm}%";

        await using SqlConnection connection = dbConnection.GetConnection();
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@SearchTerm", searchPattern);

        await using SqlDataReader? reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            products.Add(new Product
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Description = reader.GetString(2),
                Price = reader.GetDecimal(3),
                Stock = reader.GetInt32(4),
                CategoryId = reader.GetInt32(5),
                CreatedAt = reader.GetDateTime(6),
                UpdatedAt = reader.GetDateTime(7),
                CategoryName = reader.IsDBNull(8) ? "Sin categoría" : reader.GetString(8)
            });
        }

        return products;
    }

    public async Task<List<Product>> GetByCategoryAsync(int categoryId)
    {
        const string sql = """
                           SELECT p.Id, p.Name, p.Description, p.Price, p.Stock, p.CategoryId, p.CreatedAt, p.UpdatedAt, c.Name as CategoryName
                           FROM Products p
                           LEFT JOIN Categories c ON p.CategoryId = c.Id
                           WHERE p.CategoryId = @CategoryId
                           ORDER BY p.Name
                           """;

        var products = new List<Product>();

        await using SqlConnection connection = dbConnection.GetConnection();
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@CategoryId", categoryId);

        await using SqlDataReader? reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            products.Add(new Product
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Description = reader.GetString(2),
                Price = reader.GetDecimal(3),
                Stock = reader.GetInt32(4),
                CategoryId = reader.GetInt32(5),
                CreatedAt = reader.GetDateTime(6),
                UpdatedAt = reader.GetDateTime(7),
                CategoryName = reader.IsDBNull(8) ? "Sin categoría" : reader.GetString(8)
            });
        }

        return products;
    }
}
