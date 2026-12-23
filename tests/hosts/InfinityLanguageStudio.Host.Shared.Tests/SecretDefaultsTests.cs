using FluentAssertions;
using Microsoft.Extensions.Configuration;
using System.Data.Common;
using System.Reflection;
using System.Text.RegularExpressions;

namespace InfinityLanguageStudio.Host.Shared.Tests;

// The repository is public: a value that stands in it is known to everyone. The messages name the place, never the value.
public sealed class SecretDefaultsTests
{
    private static readonly Regex SecretName = new("(Password|Key|Keys|Salt|Secret)$");

    private static readonly string TemplatesFolder = Path.Combine(AppContext.BaseDirectory, "Templates");

    public static TheoryData<string> Templates => new(Directory.EnumerateFiles(TemplatesFolder, "*.json", SearchOption.AllDirectories)
                                                               .Select(path => Path.GetRelativePath(TemplatesFolder, path)));

    [Fact]
    public void HostConfig_VariableHoldingSecret_HasNoDefaultValue()
    {
        var secrets = NestedTypes(typeof(HostConfig)).Where(type => SecretName.IsMatch(type.Name))
                                                     .ToArray();

        secrets.Should().Contain([typeof(HostConfig.Environment.Variable.WebApiAdmin.Password), typeof(HostConfig.Environment.Variable.Jwt.Key)]);

        secrets.Where(type => type.GetField("DefaultValue")?.GetValue(null) is not null)
               .Select(type => type.FullName)
               .Should().BeEmpty();
    }

    [Theory]
    [MemberData(nameof(Templates))]
    public void SettingsTemplate_SecretTheProgramRequires_HasNoValue(string template)
    {
        var settings = new ConfigurationBuilder().AddJsonFile(Path.Combine(TemplatesFolder, template)).Build();

        string[] secretNames = ["WebApiService:Administrator:Password", "WebApiService:Jwt:Key"];

        secretNames.Where(name => !string.IsNullOrEmpty(settings[name]))
                   .Should().BeEmpty();
    }

    [Theory]
    [MemberData(nameof(Templates))]
    public void SettingsTemplate_ConnectionString_HasNoPassword(string template)
    {
        var settings = new ConfigurationBuilder().AddJsonFile(Path.Combine(TemplatesFolder, template)).Build();

        settings.GetSection("ConnectionStrings").GetChildren()
                .Where(connection => HasPassword(connection.Value))
                .Select(connection => connection.Key)
                .Should().BeEmpty();
    }

    private static bool HasPassword(string? connectionString)
    {
        var parts = new DbConnectionStringBuilder { ConnectionString = connectionString };

        return parts.TryGetValue("Password", out var password) && password is string { Length: > 0 };
    }

    private static IEnumerable<Type> NestedTypes(Type type)
        => type.GetNestedTypes(BindingFlags.Public).SelectMany(nested => NestedTypes(nested).Prepend(nested));
}
