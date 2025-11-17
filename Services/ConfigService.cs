using Repository;

namespace Services;

public class ConfigService
{
    private readonly ConfigRepository _repo;

    public ConfigService(ConfigRepository repo)
    {
        _repo = repo;
    }

    public string GetDefaultPassword()
    {
        return _repo.GetDefaultPassword();
    }

    public void SetDefaultPassword(string password)
    {
        _repo.SetDefaultPassword(password);
    }
}