namespace Shyryi.Extras.TextFormatting.Interfaces;

public interface IWordFormat
{
    public string Format(string word);
    public bool IsValid(string word);
}
