using Microsoft.Extensions.Configuration;
using MySqlConnector;

namespace SmartRecruitment.Data;

public class DatabaseConnection
{
    private readonly string _connectionString;

    public DatabaseConnection(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("DefaultConnection not found.");
    }

    // Retourne une connexion MySQL (à ouvrir/fermer par l'appelant)
    public MySqlConnection CreateConnection() => new MySqlConnection(_connectionString);

    // Teste si MySQL (XAMPP) est joignable
    public async Task<bool> TestConnectionAsync()
    {
        try
        {
            await using var connection = CreateConnection();
            await connection.OpenAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }
}