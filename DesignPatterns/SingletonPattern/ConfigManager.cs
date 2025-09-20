namespace DesignPatterns.SingletonPattern;

public class ConfigManager
{
    private Dictionary<String, Object> _settings = new Dictionary<String, Object>();
    private static ConfigManager _instance = new ConfigManager();

    private ConfigManager()
    {
    }

    public static ConfigManager GetInstance()
    {
        return _instance;
    }

    public void Set(String key, Object value)
    {
        _settings[key] = value;
    }

    public Object Get(String key)
    {
        return _settings[key];
    }
}