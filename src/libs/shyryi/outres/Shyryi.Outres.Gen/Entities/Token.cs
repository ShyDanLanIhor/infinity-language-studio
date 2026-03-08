namespace Shyryi.Outres.Gen.Entities;

public class Token
{
    public string Pattern
    {
        get => $"{_left}([^:]+){_right}";
    }

    private string _left = TokenDefaults.Left;

    public string Left
    {
        get => _left;
        set
        {
            _left = value;
        }
    }

    private string _right = TokenDefaults.Right;

    public string Right
    {
        get => _right;
        set
        {
            _right = value;
        }
    }

    private string _key = TokenDefaults.Key;

    public string Key
    {
        get => _key;
        set
        {
            _key = value;
        }
    }

    public Token() { }

    public Token(string key)
    {
        _key = key;
    }

    public Token(string left, string key, string right)
    {
        _left = left;
        _key = key;
        _right = right;
    }

    public static implicit operator Token(string key)
    {
        return new Token(key);
    }

    public static explicit operator string(Token token)
    {
        return $"{token.Left}{token.Key}{token.Right}";
    }
}

public static class TokenDefaults
{
    public const string Right = "-:>";
    public const string Left = "<:-";
    public const string Key = "key";
}
