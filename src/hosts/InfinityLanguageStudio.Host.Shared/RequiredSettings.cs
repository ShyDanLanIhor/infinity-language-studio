namespace InfinityLanguageStudio.Host.Shared;

/// <summary>
/// Settings the program does not start without. A secret has no default value, because everyone who reads the code would know it.
/// </summary>
public static class RequiredSettings
{
    /// <param name="place">Where the settings are read from: the message sends whoever starts the program there.</param>
    public static void EnsureSet(string place, Func<string, string?> readValue, params string[] names)
    {
        var missingNames = names.Where(name => string.IsNullOrWhiteSpace(readValue(name)))
                                .ToArray();

        if (missingNames.Length > 0) throw new InvalidOperationException($"The program does not start without these settings: {string.Join(", ", missingNames)}. Set them in {place}.");
    }
}
