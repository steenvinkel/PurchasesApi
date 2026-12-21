using System.Linq;
using System.Text.Json;
using Business.Models;
using Business.Repositories;
using DataAccess.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories;

public sealed class UserSettingsRepository(PurchasesContext context) : IUserSettingsRepository
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public UserSettings Get(int userId)
    {
        var json = context.Set<UserSettingsRow>().AsNoTracking()
            .Where(row => row.UserId == userId).Select(row => row.SettingsJson).SingleOrDefault();
        return json is null ? new UserSettings() : JsonSerializer.Deserialize<UserSettings>(json, JsonOptions)!;
    }

    public void Save(int userId, UserSettings settings)
    {
        var json = JsonSerializer.Serialize(settings, JsonOptions);
        context.Database.ExecuteSqlInterpolated($"""
            INSERT INTO user_settings (user_id, settings_json) VALUES ({userId}, {json})
            ON DUPLICATE KEY UPDATE settings_json = {json}
            """);
    }
}
