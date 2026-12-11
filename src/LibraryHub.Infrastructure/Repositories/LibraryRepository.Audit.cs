using System.Text.Json;

namespace LibraryHub.Infrastructure.Repositories;

public partial class LibraryRepository
{
    public Task<JsonElement> GetAuditAsync(string[] menuCodes, long? before, int? recordId) =>
        ReadJsonAsync("""
            SELECT COALESCE(jsonb_agg(to_jsonb(log) ORDER BY audit_id DESC), '[]')::text
            FROM (
                SELECT a.*, u.username, m.menu_name, m.menu_code
                FROM public.audit_logs a JOIN public.users u USING (user_id)
                JOIN public.menus m USING (menu_id)
                WHERE m.menu_code = ANY(@MenuCodes)
                    AND (CAST(@Before AS bigint) IS NULL OR a.audit_id < @Before)
                    AND (CAST(@RecordId AS text) IS NULL OR a.record_id = @RecordId)
                ORDER BY a.audit_id DESC
                LIMIT 50
            ) log
            """, new { MenuCodes = menuCodes, Before = before, RecordId = recordId?.ToString() });
}
