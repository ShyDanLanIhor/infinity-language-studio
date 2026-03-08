using Shyryi.Outres.Gen.Entities;
using System;
using System.Collections.Generic;

namespace Shyryi.Outres.Gen.Extensions;

public static class StringExtensions
{
    public static string ReplaceTokens(this string input, Dictionary<Token, string> dictionary)
    {
        if (input == null) throw new ArgumentNullException(nameof(input));
        if (dictionary == null) throw new ArgumentNullException(nameof(dictionary));

        foreach (var pair in dictionary)
        {
            input = input.ReplaceToken(pair.Key, pair.Value);
        }

        return input;
    }

    public static string ReplaceToken(this string input, Token token, string value)
    {
        if (input == null) throw new ArgumentNullException(nameof(input));
        if (token == null) throw new ArgumentNullException(nameof(token));
        if (value == null) throw new ArgumentNullException(nameof(value));

        return input.Replace((string)token, value);
    }
}
