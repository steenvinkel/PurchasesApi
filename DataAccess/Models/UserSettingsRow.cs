namespace DataAccess.Models;

public sealed class UserSettingsRow
{
    public int UserId { get; set; }
    public string SettingsJson { get; set; } = "{}";
}
