using Shyryi.Maui.Blazor.Base.Interfaces;
using System.Text.Json;

namespace Shyryi.Maui.Blazor.Base.Entities;

public class RazorViewConfiguration :
    IRazorViewConfiguration
{
    private string _configDir;

    public RazorViewConfiguration(string configDir)
    {
        _configDir = configDir;

        Directory.CreateDirectory(_configDir);

        var storageDir = Path.Combine(_configDir, "Storage");
        StorageProvider = new DataStorageProvider(storageDir);
    }

    public bool ConfigureDefaultText(string key, string text)
    {
        if (StorageProvider.HasKey(key))
        {
            return true;
        }

        return StorageProvider.StoreText(key, text);
    }

    public bool ConfigureDefaultValue<TValue>(string key, TValue value)
    {
        if (StorageProvider.HasKey(key))
        {
            return true;
        }

        return StorageProvider.StoreValue(key, value);
    }

    internal IRazorDataStorageProvider StorageProvider { get; set; }

    IRazorDataStorageProvider IRazorViewConfiguration.StorageProvider
    {
        get => StorageProvider;
    }
    public string? InitializedFailedReturnUrl { get; set; }

    public class DataStorageProvider :
        IRazorDataStorageProvider
    {
        private string _storageDir;

        public DataStorageProvider(string storageDir)
        {
            _storageDir = storageDir;

            Directory.CreateDirectory(storageDir);
        }

        public bool StoreText(string key, string text)
        {
            var path = Path.Combine(_storageDir, key);

            try
            {
                File.WriteAllText(path, text);
            }
            catch
            {
                return false;
            }

            return true;
        }

        public bool StoreValue<TValue>(string key, TValue value)
        {
            var path = Path.Combine(_storageDir, key);
            var json = JsonSerializer.Serialize(value);

            try
            {
                File.WriteAllText(path, json);
            }
            catch
            {
                return false;
            }

            return true;
        }

        public string Text(string key)
        {
            var path = Path.Combine(_storageDir, key);

            if (!File.Exists(path))
            {
                throw new InvalidOperationException("No stored data by given key");
            }

            var content = File.ReadAllText(path);

            return content;
        }

        public string? TextOrDefault(string key)
        {
            var path = Path.Combine(_storageDir, key);

            if (!File.Exists(path))
            {
                return default;
            }

            var content = string.Empty;

            try
            {
                content = File.ReadAllText(path);
            }
            catch
            {
                return default;
            }

            return content;
        }

        public string TextOrEmpty(string key)
        {
            var path = Path.Combine(_storageDir, key);

            if (!File.Exists(path))
            {
                return string.Empty;
            }

            var content = string.Empty;

            try
            {
                content = File.ReadAllText(path)
                       ?? string.Empty;
            }
            catch
            {
                return string.Empty;
            }

            return content;
        }

        public TValue Value<TValue>(string key)
        {
            var path = Path.Combine(_storageDir, key);

            if (!File.Exists(path))
            {
                throw new InvalidOperationException("No stored data by given key");
            }

            TValue? value = default;

            try
            {
                var content = File.ReadAllText(path);
                value = JsonSerializer.Deserialize<TValue>(content);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to deserialize stored data", ex);
            }

            if (value is null)
            {
                throw new InvalidOperationException("Deserialized value is null");
            }

            return value;
        }

        public TValue? ValueOrDefault<TValue>(string key)
        {
            var path = Path.Combine(_storageDir, key);

            if (!File.Exists(path))
            {
                return default;
            }

            TValue? value = default;

            try
            {
                var content = File.ReadAllText(path);
                value = JsonSerializer.Deserialize<TValue>(content);
            }
            catch
            {
                return default;
            }

            return value;
        }

        public bool HasKey(string key)
        {
            var path = Path.Combine(_storageDir, key);

            return File.Exists(path);
        }
    }
}
