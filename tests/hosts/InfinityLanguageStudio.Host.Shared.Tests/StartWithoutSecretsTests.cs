using FluentAssertions;
using System.Diagnostics;
using System.Reflection;

namespace InfinityLanguageStudio.Host.Shared.Tests;

// Starts the real programs: a host once built and passed every other test, yet could not start, because this library did not lie beside it.
public sealed class StartWithoutSecretsTests
{
    private static readonly TimeSpan TimeLimit = TimeSpan.FromSeconds(60);

    private static readonly string RepositoryRoot = typeof(StartWithoutSecretsTests).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
                                                                                    .Single(attribute => attribute.Key is "RepositoryRoot").Value!;

    [Theory]
    [InlineData("src/hosts/angular/InfinityLanguageStudio.Host.Angular")]
    [InlineData("src/hosts/default/InfinityLanguageStudio.Host")]
    public async Task Host_WithoutSecrets_StopsAndNamesThem(string project)
    {
        var (exitCode, errors) = await StartAsync(project);

        exitCode.Should().NotBe(0);
        errors.Should().Contain(HostConfig.Environment.Variable.WebApiAdmin.Password.SettingName)
              .And.Contain(HostConfig.Environment.Variable.Jwt.Key.SettingName);
    }

    [Fact]
    public async Task Server_WithoutSecrets_StopsAndNamesThem()
    {
        var (exitCode, errors) = await StartAsync("src/services/web-api/InfinityLanguageStudio.Service.WebApi.AspCore");

        exitCode.Should().NotBe(0);
        errors.Should().Contain(HostConfig.Environment.Variable.WebApiAdmin.Password.EnvVarName)
              .And.Contain(HostConfig.Environment.Variable.Jwt.Key.EnvVarName);
    }

    private static async Task<(int ExitCode, string Errors)> StartAsync(string project)
    {
        // This assembly lies in bin/<configuration>/<framework>, and so do the programs.
        var framework = new DirectoryInfo(AppContext.BaseDirectory);
        var program = Path.Combine(RepositoryRoot, project, "bin", framework.Parent!.Name, framework.Name, $"{Path.GetFileName(project)}.dll");

        // An empty folder of its own: the settings of whoever runs the tests are not read.
        var folder = Directory.CreateTempSubdirectory();

        try
        {
            var start = new ProcessStartInfo("dotnet")
            {
                ArgumentList = { program },
                WorkingDirectory = folder.FullName,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
            };

            start.Environment["DOTNET_ENVIRONMENT"] = "Production";
            start.Environment["ASPNETCORE_ENVIRONMENT"] = "Production";
            start.Environment[HostConfig.Environment.Variable.Resource.Client.Angular.Url.EnvVarName] = "http://localhost";
            start.Environment.Remove(HostConfig.Environment.Variable.WebApiAdmin.Password.EnvVarName);
            start.Environment.Remove(HostConfig.Environment.Variable.Jwt.Key.EnvVarName);

            using var process = Process.Start(start)!;
            using var timeLimit = new CancellationTokenSource(TimeLimit);

            try
            {
                var output = process.StandardOutput.ReadToEndAsync(timeLimit.Token);
                var errors = await process.StandardError.ReadToEndAsync(timeLimit.Token);
                await output;
                await process.WaitForExitAsync(timeLimit.Token);

                return (process.ExitCode, errors);
            }
            finally
            {
                if (!process.HasExited) process.Kill(entireProcessTree: true);
            }
        }
        finally
        {
            folder.Delete(recursive: true);
        }
    }
}
