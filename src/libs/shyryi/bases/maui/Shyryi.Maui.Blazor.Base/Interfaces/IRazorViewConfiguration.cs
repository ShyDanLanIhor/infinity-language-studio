namespace Shyryi.Maui.Blazor.Base.Interfaces;

public interface IRazorViewConfiguration
{
    public bool ConfigureDefaultText(string key, string text);

    public bool ConfigureDefaultText<TKey>(TKey key, string text)
        where TKey : Enum
    {
        return ConfigureDefaultText(key.ToString(), text);
    }

    public bool ConfigureDefaultValue<TValue>(string key, TValue value);

    public bool ConfigureDefaultValue<TKey, TValue>(TKey key, TValue value)
        where TKey : Enum
    {
        return ConfigureDefaultValue(key.ToString(), value);
    }

    internal IRazorDataStorageProvider StorageProvider { get; }
}
