using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace UaiDasTpn3Pt2.DataAccess;

public class DatabaseConnection
{
    private readonly string _connectionString;

    public DatabaseConnection()
    {
        IConfigurationRoot configuration = new ConfigurationBuilder()
            .AddEnvironmentVariables()
            .Build();

        string server = configuration["DB_SERVER"] ?? "localhost,1433";
        string database = configuration["DB_DATABASE"] ?? "UaiDasTpn3Pt2";
        string username = configuration["DB_USERNAME"] ?? "sa";
        string password = configuration["DB_PASSWORD"] ?? "YourPassword123!";
        string trustServerCertificate = configuration["DB_TRUST_CERTIFICATE"] ?? "true";

        _connectionString = $"Server={server};Database={database};User Id={username};Password={password};TrustServerCertificate={trustServerCertificate};";
    }

    public SqlConnection GetConnection()
    {
        return new SqlConnection(_connectionString);
    }
}
