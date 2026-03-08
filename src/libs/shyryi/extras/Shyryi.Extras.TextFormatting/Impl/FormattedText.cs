namespace Shyryi.Extras.TextFormatting.Impl;

public readonly struct FormattedText
{
    public string Text { get; }

    public TextFormat Format { get; }

    public FormattedText(string text, TextFormat format)
    {
        Text = text;
        Format = format;
    }

    public bool TryGetWords(out string[] words) => Format.TryGetWords(Text, out words);

    public bool TryFormatText(TextFormat newFormat, out FormattedText formattedText)
    {
        if (!TryGetWords(out var words))
        {
            formattedText = default;
            return false;
        }

        var str = newFormat.FormatString(words);

        formattedText = new FormattedText(str, newFormat);
        return true;
    }
}
