using System.Text.Json;

namespace Shyryi.Essentials.Utils;
public static class JsonSerializerUtil
{
    public static bool TryDeserialize<TValue>(string json, JsonSerializerOptions options, out TValue? value)
    {
        try
        {
            value = JsonSerializer.Deserialize<TValue>(json, options);
            return true;
        }
        catch (JsonException)
        {
            value = default;
            return false;
        }
        catch
        {
            throw;
        }
    }

    public static bool TryDeserialize(string json, Type type, JsonSerializerOptions options, out object? value)
    {
        try
        {
            value = JsonSerializer.Deserialize(json, type, options);
            return true;
        }
        catch (JsonException)
        {
            value = default;
            return false;
        }
        catch
        {
            throw;
        }
    }

    public static object? DeserializeFromTypeOrGeneric<TValue>(string json, Type? type, JsonSerializerOptions options)
    {
        var value = type is null ? null : JsonSerializer.Deserialize(json, type, options);

        value ??= JsonSerializer.Deserialize<TValue>(json, options);

        return value;
    }

    public static bool TryDeserializeFromTypeOrGeneric<TValue>(string json, Type? type, JsonSerializerOptions options, out object? value)
    {
        if (type is not null)
        {
            if (TryDeserialize(json, type, options, out var valueFromType))
            {
                value = valueFromType;
                return true;
            }
        }

        if (TryDeserialize<TValue>(json, options, out var valueFromGeneric))
        {
            value = valueFromGeneric;
            return true;
        }

        value = default;
        return false;
    }

    public static bool TryDeserialize<TValue>(Stream json, JsonSerializerOptions options, out TValue? value)
    {
        try
        {
            value = JsonSerializer.Deserialize<TValue>(json, options);
            return true;
        }
        catch (JsonException)
        {
            value = default;
            return false;
        }
        catch
        {
            throw;
        }
    }

    public static bool TryDeserialize(Stream json, Type type, JsonSerializerOptions options, out object? value)
    {
        try
        {
            value = JsonSerializer.Deserialize(json, type, options);
            return true;
        }
        catch (JsonException)
        {
            value = default;
            return false;
        }
        catch
        {
            throw;
        }
    }

    public static object? DeserializeFromTypeOrGeneric<TValue>(Stream json, Type? type, JsonSerializerOptions options)
    {
        var value = type is null ? null : JsonSerializer.Deserialize(json, type, options);

        value ??= JsonSerializer.Deserialize<TValue>(json, options);

        return value;
    }

    public static bool TryDeserializeFromTypeOrGeneric<TValue>(Stream json, Type? type, JsonSerializerOptions options, out object? value)
    {
        if (type is not null)
        {
            if (TryDeserialize(json, type, options, out var valueFromType))
            {
                value = valueFromType;
                return true;
            }
        }

        if (TryDeserialize<TValue>(json, options, out var valueFromGeneric))
        {
            value = valueFromGeneric;
            return true;
        }

        value = default;
        return false;
    }
}
