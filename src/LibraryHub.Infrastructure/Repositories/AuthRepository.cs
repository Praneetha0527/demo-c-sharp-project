using Dapper;
using LibraryHub.Application.Interfaces;
using LibraryHub.Domain.Entities;
namespace LibraryHub.Infrastructure.Repositories;
public class AuthRepository : IAuthRepository
{
    private readonly IDbConnectionFactory _dbConnectionFactory;
    public AuthRepository(
        IDbConnectionFactory dbConnectionFactory)
    {
        _dbConnectionFactory = dbConnectionFactory;
    }

    // 1. Retrieve user by username
    public async Task<User?> GetUserByUsernameAsync(string username)
    {
        const string sql = """
            SELECT
                user_id AS UserId,
                username AS Username,
                full_name AS FullName,
                email AS Email,
                password_hash AS PasswordHash,
                is_active AS IsActive,
                must_change_password AS MustChangePassword,
                last_login_at AS LastLoginAt,
                created_at AS CreatedAt,
                updated_at AS UpdatedAt
            FROM public.users
            WHERE LOWER(TRIM(username)) = LOWER(@Username);
""";

        await using var connection = _dbConnectionFactory.CreateConnection();
        await connection.OpenAsync();
        return await connection.QuerySingleOrDefaultAsync<User>(sql,new { Username = username });
    }

    // 2. Retrieve user by ID
    public async Task<User?> GetUserByIdAsync(int userId)
    {
        const string sql = """
            SELECT
                user_id AS UserId,
                username AS Username,
                full_name AS FullName,
                email AS Email,
                password_hash AS PasswordHash,
                is_active AS IsActive,
                must_change_password AS MustChangePassword,
                last_login_at AS LastLoginAt,
                created_at AS CreatedAt,
                updated_at AS UpdatedAt
            FROM public.users
            WHERE user_id = @UserId;
            """;

        await using var connection = _dbConnectionFactory.CreateConnection();
        await connection.OpenAsync();
        return await connection.QuerySingleOrDefaultAsync<User>(sql,new { UserId = userId });
    }

    // 3. Retrieve assigned active roles
    public async Task<IReadOnlyList<string>> GetUserRolesAsync(int userId)
    {
        const string sql = """
            SELECT DISTINCT r.role_name
            FROM public.user_roles ur
            INNER JOIN public.roles r
                ON ur.role_id = r.role_id
            INNER JOIN public.users u
                ON ur.user_id = u.user_id
            WHERE ur.user_id = @UserId
                AND r.is_active = TRUE
                AND u.is_active = TRUE
            ORDER BY r.role_name;
            """;

        await using var connection = _dbConnectionFactory.CreateConnection();
        await connection.OpenAsync();
        var roles = await connection.QueryAsync<string>(sql,new { UserId = userId });
        return roles.ToList();
    }

    // 4. Update successful login time
    public async Task UpdateLastLoginAsync(int userId)
    {
        const string sql = """
            UPDATE public.users
            SET last_login_at = CURRENT_TIMESTAMP
            WHERE user_id = @UserId
                AND is_active = TRUE;
            """;

        await using var connection = _dbConnectionFactory.CreateConnection();
        await connection.OpenAsync();
        await connection.ExecuteAsync(sql,new { UserId = userId });
    }

    // 5. Update user password
    public async Task<bool> UpdatePasswordAsync(
        int userId,
        string currentPasswordHash,
        string newPasswordHash)
    {
        const string sql = """
            UPDATE public.users
            SET
                password_hash = @NewPasswordHash,
                must_change_password = FALSE,
                updated_at = CURRENT_TIMESTAMP
            WHERE user_id = @UserId
                AND is_active = TRUE
                AND password_hash = @CurrentPasswordHash;
            """;

        await using var connection = _dbConnectionFactory.CreateConnection();
        await connection.OpenAsync();
        await using var transaction = await connection.BeginTransactionAsync();
        var previousMustChange = await connection.QuerySingleOrDefaultAsync<bool?>("""
            SELECT must_change_password FROM public.users
            WHERE user_id = @UserId AND is_active AND password_hash = @CurrentPasswordHash
            FOR UPDATE
            """, new { UserId = userId, CurrentPasswordHash = currentPasswordHash }, transaction);
        if (previousMustChange is null)
            return false;

        var affectedRows = await connection.ExecuteAsync(sql,new
            {
                UserId = userId,
                CurrentPasswordHash = currentPasswordHash,
                NewPasswordHash = newPasswordHash
            }, transaction);
        if (affectedRows != 1)
            return false;

        await AuditWriter.WriteAsync(transaction, userId, "USER_MANAGEMENT",
            "CHANGE_PASSWORD", "users", userId.ToString(),
            oldValues: System.Text.Json.JsonSerializer.Serialize(new { must_change_password = previousMustChange.Value }),
            newValues: """{"must_change_password":false}""");
        await transaction.CommitAsync();
        return true;
    }
}