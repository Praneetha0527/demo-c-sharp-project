using System.Text.Json;
using LibraryHub.Application.DTOs;

namespace LibraryHub.Application.Interfaces;

public enum LibraryModule { Category, Author, Book, Member, Role, Menu, User }

public interface ILibraryRepository
{
    Task<JsonElement> GetRecordsAsync(LibraryModule module);
    Task<int> SaveRecordAsync(LibraryModule module, int? id, LibraryRecordRequest request, int actorId);
    Task<JsonElement> GetBookOptionsAsync();
    Task<JsonElement> GetMenuOptionsAsync();
    Task<JsonElement> GetRoleOptionsAsync();
    Task AssignRolesAsync(int userId, int[] roleIds, int actorId);
    Task ResetPasswordAsync(int userId, ResetPasswordRequest request, int actorId);
    Task<JsonElement> GetDashboardAsync();
    Task<JsonElement> GetIssuesAsync(bool returns);
    Task<JsonElement> GetIssueOptionsAsync();
    Task<int> CreateIssueAsync(CreateIssueRequest request, int actorId);
    Task UpdateIssueAsync(int id, UpdateIssueRequest request, int actorId);
    Task ReturnIssueAsync(int id, ReturnIssueRequest request, int actorId);
    Task<JsonElement> GetPermissionsAsync(int roleId);
    Task SavePermissionAsync(int roleId, int menuId, UpdatePermissionRequest request,
        int actorId, bool create);
    Task<JsonElement> GetAuditAsync(string[] menuCodes, long? before, int? recordId);
}
