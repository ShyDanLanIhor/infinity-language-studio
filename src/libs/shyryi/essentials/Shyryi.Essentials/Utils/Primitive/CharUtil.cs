namespace Shyryi.Essentials.Utils.Primitive;

public static class CharUtil
{
    public static bool IsWhiteSpace(this char character)
    {
        return char.IsWhiteSpace(character);
    }

    public static bool NotWhiteSpace(this char character)
    {
        return !char.IsWhiteSpace(character);
    }

    public static bool IsUpper(this char character)
    {
        return char.IsUpper(character);
    }

    public static bool NotUpper(this char character)
    {
        return !char.IsUpper(character);
    }

    public static bool IsLower(this char character)
    {
        return char.IsLower(character);
    }

    public static bool NotLower(this char character)
    {
        return !char.IsLower(character);
    }

    public static char ToUpper(this char character)
    {
        return char.ToUpper(character);
    }

    public static char ToLower(this char character)
    {
        return char.ToLower(character);
    }
}
