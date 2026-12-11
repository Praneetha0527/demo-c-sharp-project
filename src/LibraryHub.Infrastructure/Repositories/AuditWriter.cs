using System.Data.Common;
using Dapper;

namespace LibraryHub.Infrastructure.Repositories;

internal static class AuditWriter
{
    internal static async Task WriteAsync(
        DbTransaction transaction, int actorId, string menuCode, string action,
        string entity, string recordId, string? oldValues = null, string? newValues = null)
    {
        const string sql = """
            INSERT INTO public.audit_logs
                (user_id, menu_id, action_type, entity_name, record_id, description, old_values, new_values)
            VALUES
                (@ActorId, (SELECT menu_id FROM public.menus WHERE menu_code = @MenuCode),
                 @Action, @Entity, @RecordId, @Description, CAST(@OldValues AS jsonb), CAST(@NewValues AS jsonb));
            """;

        await transaction.Connection!.ExecuteAsync(sql, new
        {
            ActorId = actorId,
            MenuCode = menuCode,
            Action = action,
            Entity = entity,
            RecordId = recordId,
            Description = $"{action.Replace('_', ' ')} {entity} #{recordId}",
            OldValues = oldValues,
            NewValues = newValues
        }, transaction);
    }
}
