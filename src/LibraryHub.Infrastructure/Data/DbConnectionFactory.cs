using System.Data.Common;
using LibraryHub.Application.Interfaces;
using Npgsql;
namespace LibraryHub.Infrastructure.Data;
public class DbConnectionFactory : IDbConnectionFactory
{
    private readonly string _connectionString;
    public DbConnectionFactory(string connectionString)
    {
        _connectionString = connectionString;
    }
    public DbConnection CreateConnection()
    {
        return new NpgsqlConnection(_connectionString);
    }
}