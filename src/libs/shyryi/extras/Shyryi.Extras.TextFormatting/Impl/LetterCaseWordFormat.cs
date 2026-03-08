using Shyryi.Essentials.Utils.Primitive;
using Shyryi.Extras.TextFormatting.Enums;
using Shyryi.Extras.TextFormatting.Interfaces;
using System.Text;

namespace Shyryi.Extras.TextFormatting.Impl;

public readonly struct LetterCaseWordFormat :
    IWordFormat
{
    public static class Existing
    {
        public static readonly LetterCaseWordFormat OnlyUpper = new(item => WordLetterCase.Upper);
        public static readonly LetterCaseWordFormat OnlyLower = new(item => WordLetterCase.Lower);
        public static readonly LetterCaseWordFormat FirstUpperThenLower = new(item => item.Index <= 0 ? WordLetterCase.Upper : WordLetterCase.Lower);
    }

    public readonly struct SelectorItem
    {
        public string Word { get; }
        public char Character { get; }
        public int Index { get; }

        public SelectorItem(string word, char character, int index)
        {
            Word = word;
            Character = character;
            Index = index;
        }
    }

    public delegate WordLetterCase CharacterCaseSelector(SelectorItem item);

    private static readonly CharacterCaseSelector DefaultSelector = item => WordLetterCase.Unspecified;

    public CharacterCaseSelector Selector { get; }

    public LetterCaseWordFormat(CharacterCaseSelector? selector = null)
    {
        Selector = selector ?? DefaultSelector;
    }

    private WordLetterCase SelectLetterCase(string word, char character, int index)
        => Selector.Invoke(new SelectorItem(word, character, index));

    public string Format(string word)
    {
        var stringBuilder = new StringBuilder(word.Length);

        var index = 0;
        foreach (var character in word)
        {
            var newCharacter = character;

            var letterCase = SelectLetterCase(word, character, index);
            switch (letterCase)
            {
                case WordLetterCase.Upper:
                    if (!char.IsLetter(character)) break;
                    newCharacter = character.ToUpper();
                    break;
                case WordLetterCase.Lower:
                    if (!char.IsLetter(character)) break;
                    newCharacter = character.ToLower();
                    break;
            }

            stringBuilder.Append(newCharacter);

            index++;
        }

        var formattedWord = stringBuilder.ToString();

        return formattedWord;
    }

    public bool IsValid(string word)
    {
        var index = 0;
        foreach (var character in word)
        {
            var letterCase = SelectLetterCase(word, character, index);
            switch (letterCase)
            {
                case WordLetterCase.Upper:
                    if (char.IsLetter(character) && character.NotUpper()) return false;
                    break;
                case WordLetterCase.Lower:
                    if (char.IsLetter(character) && character.NotLower()) return false;
                    break;
            }

            index++;
        }

        return true;
    }
}
