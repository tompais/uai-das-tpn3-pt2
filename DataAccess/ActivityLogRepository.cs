using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using UaiDasTpn3Pt2.Models;

namespace UaiDasTpn3Pt2.DataAccess;

public class ActivityLogRepository(DatabaseConnection dbConnection)
{
    public async Task LogActivityAsync(string operation, string username, string? details = null)
    {
        const string sql = """

                                       INSERT INTO ActivityLog (Date, Operation, Username, Details)
                                       VALUES (@Date, @Operation, @Username, @Details)
                           """;

        await using SqlConnection connection = dbConnection.GetConnection();
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Date", DateTime.Now);
        command.Parameters.AddWithValue("@Operation", operation);
        command.Parameters.AddWithValue("@Username", username);
        command.Parameters.AddWithValue("@Details", details ?? (object)DBNull.Value);

        await command.ExecuteNonQueryAsync();
    }

    public async Task<List<ActivityLog>> GetAllLogsAsync()
    {
        const string sql = """

                                       SELECT Id, Date, Operation, Username, Details
                                       FROM ActivityLog
                                       ORDER BY Date DESC
                           """;

        var logs = new List<ActivityLog>();

        await using SqlConnection connection = dbConnection.GetConnection();
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        await using SqlDataReader? reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            logs.Add(new ActivityLog
            {
                Id = reader.GetInt32(0),
                Date = reader.GetDateTime(1),
                Operation = reader.GetString(2),
                Username = reader.GetString(3),
                Details = await reader.IsDBNullAsync(4) ? null : reader.GetString(4)
            });
        }

        return logs;
    }

    public async Task<List<ActivityLog>> GetLogsByUserAsync(string username)
    {
        const string sql = """

                                       SELECT Id, Date, Operation, Username, Details
                                       FROM ActivityLog
                                       WHERE Username = @Username
                                       ORDER BY Date DESC
                           """;

        var logs = new List<ActivityLog>();

        await using SqlConnection connection = dbConnection.GetConnection();
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Username", username);

        await using SqlDataReader? reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            logs.Add(new ActivityLog
            {
                Id = reader.GetInt32(0),
                Date = reader.GetDateTime(1),
                Operation = reader.GetString(2),
                Username = reader.GetString(3),
                Details = await reader.IsDBNullAsync(4) ? null : reader.GetString(4)
            });
        }

        return logs;
    }

    public async Task<List<ActivityLog>> GetLogsByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        const string sql = """

                                       SELECT Id, Date, Operation, Username, Details
                                       FROM ActivityLog
                                       WHERE Date BETWEEN @StartDate AND @EndDate
                                       ORDER BY Date DESC
                           """;

        var logs = new List<ActivityLog>();

        await using SqlConnection connection = dbConnection.GetConnection();
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@StartDate", startDate);
        command.Parameters.AddWithValue("@EndDate", endDate);

        await using SqlDataReader? reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            logs.Add(new ActivityLog
            {
                Id = reader.GetInt32(0),
                Date = reader.GetDateTime(1),
                Operation = reader.GetString(2),
                Username = reader.GetString(3),
                Details = await reader.IsDBNullAsync(4) ? null : reader.GetString(4)
            });
        }

        return logs;
    }
}
