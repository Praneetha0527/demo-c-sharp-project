using System.Text;
using LibraryHub.Application.Interfaces;
namespace LibraryHub.Infrastructure.Security;
public class PasswordService : IPasswordService
{
    private const int WorkFactor = 12;
    private const int MaxPasswordBytes = 72;
    public string HashPassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
        {
            throw new ArgumentException(
                "Password is required.",
                nameof(password));
        }

        if (Encoding.UTF8.GetByteCount(password)
            > MaxPasswordBytes)
        {
            throw new ArgumentException(
                "Password cannot exceed 72 bytes.",
                nameof(password));
        }
        return BCrypt.Net.BCrypt.HashPassword(
            password,
            workFactor: WorkFactor);
    }
    public bool VerifyPassword(
        string password,
        string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(password) ||
            string.IsNullOrWhiteSpace(passwordHash))
        {
            return false;
        }
        if (Encoding.UTF8.GetByteCount(password)
            > MaxPasswordBytes)
        {
            return false;
        }
        try
        {
            return BCrypt.Net.BCrypt.Verify(
                password,
                passwordHash);
        }
        catch (BCrypt.Net.SaltParseException)
        {
            return false;
        }
    }
}