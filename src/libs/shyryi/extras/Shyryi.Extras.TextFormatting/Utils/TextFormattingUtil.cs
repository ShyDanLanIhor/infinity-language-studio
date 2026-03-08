using Shyryi.Extras.TextFormatting.Impl;
using System.Diagnostics.CodeAnalysis;

namespace Shyryi.Extras.TextFormatting.Utils;

public static class TextFormattingUtil
{
    public static TextFormattingState StartFormatting(this string str)
        => new TextFormattingState(str);

    public static bool TryGetFormattedText(this TextFormattingState state, TextFormat format, [NotNullWhen(true)] out FormattedText text)
    {
        text = default;

        if (!format.TryGetWords(state.Text, out var words))
        {
            text = default;
            return false;
        }

        text = new FormattedText(state.Text, format);
        return true;
    }

    public static IEnumerable<FormattedText> GetGuessedFormattedTexts(this TextFormattingState state)
    {
        var formats = TextFormat.Existing.Formats;
        foreach (var format in formats)
        {
            if (!state.TryGetFormattedText(format, out var text)) continue;

            yield return text;
        }
    }

    public static bool TryGuessFormattedText(this TextFormattingState state, [NotNullWhen(true)] out FormattedText text)
    {
        var guessedText = default(FormattedText?);
        text = default;

        var formats = TextFormat.Existing.Formats;
        foreach (var format in formats)
        {
            if (!state.TryGetFormattedText(format, out var formattedText))
            {
                if (guessedText.HasValue)
                {
                    guessedText = null;
                    return false;
                }
                else continue;
            }

            guessedText = formattedText;
        }

        if (guessedText is null) return false;

        text = guessedText.Value;
        return true;
    }
}
