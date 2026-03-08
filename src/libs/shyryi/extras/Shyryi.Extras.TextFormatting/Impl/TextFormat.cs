using Shyryi.Essentials.Utils;
using Shyryi.Essentials.Utils.Primitive;
using Shyryi.Extras.TextFormatting.Interfaces;
using System.Reflection;

namespace Shyryi.Extras.TextFormatting.Impl;

public class TextFormat
{
    public char? Separator { get; init; }

    public IReadOnlyList<IWordFormat> FirstWordFormats { get; init; }

    public IReadOnlyList<IWordFormat> EveryWordFormats { get; init; }

    public TextFormat()
    {
        FirstWordFormats = Array.Empty<IWordFormat>();
        EveryWordFormats = Array.Empty<IWordFormat>();
    }

    private static readonly StringSplitOptions _wordSplitOptions = StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries;

    public IEnumerable<string> Split(string text)
    {
        if (text.IsNullOrWhiteSpace()) yield break;

        var firstWordProcessed = false;
        bool IsWordValid(string word) => firstWordProcessed
                                       ? IsEveryWordValid(word)
                                       : IsFirstWordValid(word);
        var wasValid = false;

        if (Separator.HasValue)
        {
            var words = text.Split(Separator.Value, _wordSplitOptions);

            foreach (var word in words)
            {
                if (IsWordValid(word))
                {
                    firstWordProcessed = true;
                }
                else yield break;
            }

            foreach (var word in words) yield return word;
            yield break;
        }
        var startIndex = 0;
        var currWord = string.Empty;
        var prevWord = string.Empty;
        for (var index = 0; index < text.Length; index++)
        {
            currWord = text.Substring(startIndex, index - startIndex + 1);

            if (wasValid)
            {
                if (!IsWordValid(currWord))
                {
                    firstWordProcessed = true;

                    yield return prevWord;

                    startIndex = index;
                    wasValid = false;

                    prevWord = string.Empty;
                    currWord = text.Substring(startIndex, index - startIndex + 1);
                }
            }
            else
            {
                wasValid = IsWordValid(currWord);
            }

            prevWord = currWord;
        }

        if (wasValid) yield return currWord;
    }

    private bool IsFirstWordValid(string word)
    {
        if (FirstWordFormats.NotNullNorEmpty())
        {
            foreach (var format in FirstWordFormats)
            {
                if (!format.IsValid(word)) return false;
            }

            return true;
        }

        return IsEveryWordValid(word);
    }

    private bool IsEveryWordValid(string word)
    {
        if (EveryWordFormats.NotNullNorEmpty())
        {
            foreach (var format in EveryWordFormats)
            {
                if (!format.IsValid(word)) return false;
            }

            return true;
        }

        return false;
    }

    public bool TryGetWords(string text, out string[] words)
    {
        words = Array.Empty<string>();
        var splittedWords = Split(text);

        var hasWords = false;
        foreach (var word in splittedWords)
        {
            hasWords = true;
        }
        if (!hasWords) return false;

        words = splittedWords.ToArray();
        return true;
    }

    public IEnumerable<string> FormatWords(IEnumerable<string> words)
    {
        var firstWordProcessed = false;
        string FormatWord(string word) => firstWordProcessed
                                        ? FormatEveryWord(word)
                                        : FormatFirstWord(word);

        foreach (var word in words)
        {
            var formattedWord = FormatWord(word);

            firstWordProcessed = true;

            yield return formattedWord;
        }
    }

    private string FormatFirstWord(string word)
    {
        if (FirstWordFormats.NotNullNorEmpty())
        {
            foreach (var format in FirstWordFormats)
            {
                word = format.Format(word);
            }

            return word;
        }

        return FormatEveryWord(word);
    }

    private string FormatEveryWord(string word)
    {
        if (EveryWordFormats.NotNullNorEmpty())
        {
            foreach (var format in EveryWordFormats)
            {
                word = format.Format(word);
            }

            return word;
        }

        return word;
    }

    public string FormatString(IEnumerable<string> words)
    {
        var formattedWords = FormatWords(words);

        var formattedText = Separator.HasValue
                          ? string.Join(Separator.Value, formattedWords)
                          : string.Concat(formattedWords);

        return formattedText;
    }

    public static class Existing
    {
        public static TextFormat[] Formats
        {
            get
            {
                var properties = typeof(Existing).GetProperties(BindingFlags.Public | BindingFlags.Static)
                                                .Where(field => field.PropertyType == typeof(TextFormat));

                var formats = properties.Select(property => (TextFormat)property.GetValue(null)!)
                                        .ToArray();

                return formats;
            }
        }

        public static TextFormat UpperCamelCase => new TextFormat
        {
            EveryWordFormats = new IWordFormat[]
            {
                LetterCaseWordFormat.Existing.FirstUpperThenLower,
            },
        };

        public static TextFormat LowerCamelCase => new TextFormat
        {
            FirstWordFormats = new IWordFormat[]
            {
                LetterCaseWordFormat.Existing.OnlyLower,
            },
            EveryWordFormats = new IWordFormat[]
            {
                LetterCaseWordFormat.Existing.FirstUpperThenLower,
            },
        };

        public static TextFormat UpperCaseSnakeCase => new TextFormat
        {
            Separator = '_',
            EveryWordFormats = new IWordFormat[]
            {
                LetterCaseWordFormat.Existing.OnlyUpper,
            },
        };

        public static TextFormat LowerCaseSnakeCase => new TextFormat
        {
            Separator = '_',
            EveryWordFormats = new IWordFormat[]
            {
                LetterCaseWordFormat.Existing.OnlyLower,
            },
        };

        public static TextFormat UpperCaseKebabCase => new TextFormat
        {
            Separator = '-',
            EveryWordFormats = new IWordFormat[]
            {
                LetterCaseWordFormat.Existing.OnlyUpper,
            },
        };

        public static TextFormat LowerCaseKebabCase => new TextFormat
        {
            Separator = '-',
            EveryWordFormats = new IWordFormat[]
            {
                LetterCaseWordFormat.Existing.OnlyLower,
            },
        };

        public static TextFormat RegularSentence => new TextFormat
        {
            Separator = ' ',
            FirstWordFormats = new IWordFormat[]
            {
                LetterCaseWordFormat.Existing.FirstUpperThenLower,
            },
            EveryWordFormats = new IWordFormat[]
            {
                LetterCaseWordFormat.Existing.OnlyLower,
            },
        };

        public static TextFormat DeclarativeSentence => new TextFormat
        {
            Separator = ' ',
            EveryWordFormats = new IWordFormat[]
            {
                LetterCaseWordFormat.Existing.FirstUpperThenLower,
            },
        };

        public static TextFormat UpperCaseSentence => new TextFormat
        {
            Separator = ' ',
            EveryWordFormats = new IWordFormat[]
            {
                LetterCaseWordFormat.Existing.OnlyUpper,
            },
        };

        public static TextFormat LowerCaseSentence => new TextFormat
        {
            Separator = ' ',
            EveryWordFormats = new IWordFormat[]
            {
                LetterCaseWordFormat.Existing.OnlyLower,
            },
        };
    }
}
