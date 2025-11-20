using Domain;

namespace Repository;

public class ConfigRepository
{
    private readonly SqlContext _context;

    public ConfigRepository(SqlContext context)
    {
        _context = context;
    }

    public string GetDefaultPassword()
    {
        var cfg = _context.Configs.FirstOrDefault();
        return cfg?.DefaultPassword ?? "";
    }

    public void SetDefaultPassword(string password)
    {
        var cfg = _context.Configs.FirstOrDefault();

        if (cfg == null)
        {
            cfg = new Config { DefaultPassword = password };
            _context.Configs.Add(cfg);
        }
        else
        {
            cfg.DefaultPassword = password;
            _context.Configs.Update(cfg);
        }

        _context.SaveChanges();
    }
}