namespace Shyryi.Extras.TextFormatting.Impl;

public readonly struct TextFormattingState
{
    public string Text { get; }

    public TextFormattingState(string text)
    {
        Text = text;
    }
}
