using Business.Models;

namespace Business.Repositories;

public interface IUserSettingsRepository
{
    UserSettings Get(int userId);
    void Save(int userId, UserSettings settings);
}
