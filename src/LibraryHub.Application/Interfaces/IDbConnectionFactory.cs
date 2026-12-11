using System.Data.Common;
namespace LibraryHub.Application.Interfaces;
public interface IDbConnectionFactory
{
    DbConnection CreateConnection();
}