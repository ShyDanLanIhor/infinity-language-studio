namespace Shyryi.Maui.Blazor.Base.Interfaces;

public interface IRazorDataStorageProvider
{
    public string Text(string key);

    public string Text<TKey>(TKey key)
        where TKey : Enum
    {
        return Text(key.ToString());
    }

    public string? TextOrDefault(string key);

    public string? TextOrDefault<TKey>(TKey key)
        where TKey : Enum
    {
        return TextOrDefault(key.ToString());
    }

    public string TextOrEmpty(string key);

    public string TextOrEmpty<TKey>(TKey key)
        where TKey : Enum
    {
        return TextOrEmpty(key.ToString());
    }

    public TValue Value<TValue>(string key);

    public TValue Value<TKey, TValue>(TKey key)
        where TKey : Enum
    {
        return Value<TValue>(key.ToString());
    }

    public TValue? ValueOrDefault<TValue>(string key);

    public TValue? ValueOrDefault<TKey, TValue>(TKey key)
        where TKey : Enum
    {
        return ValueOrDefault<TValue>(key.ToString());
    }

    public bool StoreText(string key, string text);

    public bool StoreText<TKey>(TKey key, string text)
        where TKey : Enum
    {
        return StoreText(key.ToString(), text);
    }

    public bool StoreValue<TValue>(string key, TValue value);

    public bool StoreValue<TKey, TValue>(TKey key, TValue value)
        where TKey : Enum
    {
        return StoreValue(key.ToString(), value);
    }

    public bool HasKey(string key);

    public bool HasKey<TKey>(TKey key)
        where TKey : Enum
    {
        return HasKey(key.ToString());
    }
}
