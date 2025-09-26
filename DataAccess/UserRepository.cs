using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using UaiDasTpn3Pt2.Models;

namespace UaiDasTpn3Pt2.DataAccess;

public class UserRepository(DatabaseConnection dbConnection)
{
    public async Task<User?> GetByUsernameAsync(string username)
    {
        const string sql = """

                                       SELECT Id, Username, PasswordHash, IsBlocked, FailedLoginAttempts, IsAdmin, CreatedAt, LastLoginAt
                                       FROM Users
                                       WHERE Username = @Username
                           """;

        await using SqlConnection connection = dbConnection.GetConnection();
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Username", username);

        await using SqlDataReader? reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return new User
            {
                Id = reader.GetInt32(0),
                Username = reader.GetString(1),
                PasswordHash = reader.GetString(2),
                IsBlocked = reader.GetBoolean(3),
                FailedLoginAttempts = reader.GetInt32(4),
                IsAdmin = reader.GetBoolean(5),
                CreatedAt = reader.GetDateTime(6),
                LastLoginAt = await reader.IsDBNullAsync(7) ? null : reader.GetDateTime(7)
            };
        }

        return null;
    }

    public async Task<bool> CreateUserAsync(User user)
    {
        const string sql = """

                                       INSERT INTO Users (Username, PasswordHash, IsBlocked, FailedLoginAttempts, IsAdmin, CreatedAt)
                                       VALUES (@Username, @PasswordHash, @IsBlocked, @FailedLoginAttempts, @IsAdmin, @CreatedAt)
                           """;

        await using SqlConnection connection = dbConnection.GetConnection();
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Username", user.Username);
        command.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
        command.Parameters.AddWithValue("@IsBlocked", user.IsBlocked);
        command.Parameters.AddWithValue("@FailedLoginAttempts", user.FailedLoginAttempts);
        command.Parameters.AddWithValue("@IsAdmin", user.IsAdmin);
        command.Parameters.AddWithValue("@CreatedAt", user.CreatedAt);

        int result = await command.ExecuteNonQueryAsync();
        return result > 0;
    }

    public async Task UpdateFailedLoginAttemptsAsync(int userId, int attempts)
    {
        const string sql = """

                                       UPDATE Users
                                       SET FailedLoginAttempts = @FailedLoginAttempts, IsBlocked = @IsBlocked
                                       WHERE Id = @Id
                           """;

        await using SqlConnection connection = dbConnection.GetConnection();
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", userId);
        command.Parameters.AddWithValue("@FailedLoginAttempts", attempts);
        command.Parameters.AddWithValue("@IsBlocked", attempts >= 3);

        await command.ExecuteNonQueryAsync();
    }

    public async Task<bool> UnblockUserAsync(int userId)
    {
        const string sql = """

                                       UPDATE Users
                                       SET IsBlocked = 0, FailedLoginAttempts = 0
                                       WHERE Id = @Id
                           """;

        await using SqlConnection connection = dbConnection.GetConnection();
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", userId);

        int result = await command.ExecuteNonQueryAsync();
        return result > 0;
    }

    public async Task UpdateLastLoginAsync(int userId)
    {
        const string sql = """

                                       UPDATE Users
                                       SET LastLoginAt = @LastLoginAt, FailedLoginAttempts = 0
                                       WHERE Id = @Id
                           """;

        await using SqlConnection connection = dbConnection.GetConnection();
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", userId);
        command.Parameters.AddWithValue("@LastLoginAt", DateTime.Now);

        await command.ExecuteNonQueryAsync();
    }

    public async Task<List<User>> GetAllUsersAsync()
    {
        const string sql = """

                                       SELECT Id, Username, PasswordHash, IsBlocked, FailedLoginAttempts, IsAdmin, CreatedAt, LastLoginAt
                                       FROM Users
                                       ORDER BY Username
                           """;

        var users = new List<User>();

        await using SqlConnection connection = dbConnection.GetConnection();
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        await using SqlDataReader? reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            users.Add(new User
            {
                Id = reader.GetInt32(0),
                Username = reader.GetString(1),
                PasswordHash = reader.GetString(2),
                IsBlocked = reader.GetBoolean(3),
                FailedLoginAttempts = reader.GetInt32(4),
                IsAdmin = reader.GetBoolean(5),
                CreatedAt = reader.GetDateTime(6),
                LastLoginAt = await reader.IsDBNullAsync(7) ? null : reader.GetDateTime(7)
            });
        }

        return users;
    }

    public static string HashPassword(string password)
    {
        byte[] hashedBytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(hashedBytes);
    }
}
