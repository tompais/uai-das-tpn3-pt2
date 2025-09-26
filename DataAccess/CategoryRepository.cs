using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using UaiDasTpn3Pt2.Models;

namespace UaiDasTpn3Pt2.DataAccess;

public class CategoryRepository(DatabaseConnection dbConnection)
{
    public async Task<List<Category>> GetAllAsync()
    {
        const string sql = """
                           SELECT Id, Name, Description, CreatedAt
                           FROM Categories
                           ORDER BY Name
                           """;

        var categories = new List<Category>();

        await using SqlConnection connection = dbConnection.GetConnection();
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        await using SqlDataReader? reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            categories.Add(new Category
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Description = reader.GetString(2),
                CreatedAt = reader.GetDateTime(3)
            });
        }

        return categories;
    }

    public async Task<Category?> GetByIdAsync(int id)
    {
        const string sql = """
                           SELECT Id, Name, Description, CreatedAt
                           FROM Categories
                           WHERE Id = @Id
                           """;

        await using SqlConnection connection = dbConnection.GetConnection();
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);

        await using SqlDataReader? reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return new Category
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Description = reader.GetString(2),
                CreatedAt = reader.GetDateTime(3)
            };
        }

        return null;
    }

    public async Task<bool> CreateAsync(Category category)
    {
        const string sql = """
                           INSERT INTO Categories (Name, Description, CreatedAt)
                           VALUES (@Name, @Description, @CreatedAt)
                           """;

        await using SqlConnection connection = dbConnection.GetConnection();
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Name", category.Name);
        command.Parameters.AddWithValue("@Description", category.Description);
        command.Parameters.AddWithValue("@CreatedAt", category.CreatedAt);

        int result = await command.ExecuteNonQueryAsync();
        return result > 0;
    }

    public async Task<bool> UpdateAsync(Category category)
    {
        const string sql = """
                           UPDATE Categories
                           SET Name = @Name, Description = @Description
                           WHERE Id = @Id
                           """;

        await using SqlConnection connection = dbConnection.GetConnection();
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", category.Id);
        command.Parameters.AddWithValue("@Name", category.Name);
        command.Parameters.AddWithValue("@Description", category.Description);

        int result = await command.ExecuteNonQueryAsync();
        return result > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string sql = """
                           DELETE FROM Categories
                           WHERE Id = @Id
                           """;

        await using SqlConnection connection = dbConnection.GetConnection();
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);

        int result = await command.ExecuteNonQueryAsync();
        return result > 0;
    }
}
