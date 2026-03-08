using System.Diagnostics.CodeAnalysis;

namespace Shyryi.Essentials.Utils.Primitive;

public static class StringUtil
{
    public static bool IsNullOrWhiteSpace([NotNullWhen(false)] this string? src)
    {
        return string.IsNullOrWhiteSpace(src);
    }

    public static bool NotNullNorWhiteSpace([NotNullWhen(true)] this string? src)
    {
        return !string.IsNullOrWhiteSpace(src);
    }

    public static string EnsureStartsWith(this string src, string start)
    {
        if (src.StartsWith(start))
        {
            return src;
        }

        return $"{start}{src}";
    }

    public static string EnsureEndsWith(this string src, string end)
    {
        if (src.EndsWith(end))
        {
            return src;
        }

        return $"{src}{end}";
    }

    public static string TrimStart(this string src, string start)
    {
        if (!src.StartsWith(start))
        {
            return src;
        }

        return src.Substring(start.Length);
    }

    public static string TrimEnd(this string src, string end)
    {
        if (!src.EndsWith(end))
        {
            return src;
        }

        return src.Substring(0, src.Length - end.Length);
    }

    public static string SubstringTo(this string src, string str)
    {
        var lastDotIndex = src.LastIndexOf(str);

        if (lastDotIndex is -1)
        {
            return src;
        }

        return src.Substring(0, lastDotIndex);
    }

    public static string SubstringFrom(this string src, string str)
    {
        var lastDotIndex = src.LastIndexOf(str);

        if (lastDotIndex is -1)
        {
            return src;
        }

        return src.Substring(lastDotIndex);
    }

    public static string Remove(this string src, string str)
    {
        return src.Replace(str, string.Empty);
    }
}

