# .NET 10.0 Upgrade Plan

## Execution Steps

Execute steps below sequentially one by one in the order they are listed.

1. Validate that an .NET 10.0 SDK required for this upgrade is installed on the machine and if not, help to get it installed.
2. Ensure that the SDK version specified in global.json files is compatible with the .NET 10.0 upgrade.
3. Upgrade src\libs\shyryi\outres\Shyryi.Outres.Gen\Shyryi.Outres.Gen.csproj
4. Upgrade src\libs\shyryi\essentials\Shyryi.Essentials\Shyryi.Essentials.csproj
5. Upgrade src\libs\shyryi\outres\Shyryi.Outres\Shyryi.Outres.csproj
6. Upgrade src\libs\shyryi\bases\core\shared\Shyryi.Shared.Base\Shyryi.Shared.Base.csproj
7. Upgrade src\libs\shyryi\bases\core\app\Shyryi.App.Base\Shyryi.App.Base.csproj
8. Upgrade src\libs\shyryi\bases\core\domain\Shyryi.Domain.Base\Shyryi.Domain.Base.csproj
9. Upgrade src\libs\shyryi\bases\core\infra\Shyryi.Infra.Base\Shyryi.Infra.Base.csproj
10. Upgrade src\hosts\InfinityLanguageStudio.Host.Shared\InfinityLanguageStudio.Host.Shared.csproj
11. Upgrade src\libs\shyryi\bases\web-api\Shyryi.WebApi.Base\Shyryi.WebApi.Base.csproj
12. Upgrade src\core\main\InfinityLanguageStudio.Main.Shared\InfinityLanguageStudio.Main.Shared.csproj
13. Upgrade src\libs\shyryi\bases\web-api\Shyryi.WebApi.Base.AspNetCore\Shyryi.WebApi.Base.AspNetCore.csproj
14. Upgrade src\libs\shyryi\bases\core\infra\Shyryi.Infra.Base.EFCore\Shyryi.Infra.Base.EFCore.csproj
15. Upgrade src\core\main\InfinityLanguageStudio.Main.Domain\InfinityLanguageStudio.Main.Domain.csproj
16. Upgrade src\core\main\InfinityLanguageStudio.Main.App\InfinityLanguageStudio.Main.App.csproj
17. Upgrade src\hosts\default\InfinityLanguageStudio.Host.ServiceDefaults\InfinityLanguageStudio.Host.ServiceDefaults.csproj
18. Upgrade src\libs\shyryi\bases\web-api\Shyryi.WebApi.Base.AspNetCore.EFCore\Shyryi.WebApi.Base.AspNetCore.EFCore.csproj
19. Upgrade src\core\main\InfinityLanguageStudio.Main.Infra\InfinityLanguageStudio.Main.Infra.csproj
20. Upgrade src\services\web-api\InfinityLanguageStudio.Service.WebApi.AspCore\InfinityLanguageStudio.Service.WebApi.AspCore.csproj
21. Upgrade src\clients\web\InfinityLanguageStudio.Client.Web.Blazor\InfinityLanguageStudio.Client.Web.Blazor.csproj
22. Upgrade src\services\web-api\InfinityLanguageStudio.Service.WebApi.AspCore.DbInitializer\InfinityLanguageStudio.Service.WebApi.AspCore.DbInitializer.csproj
23. Upgrade src\hosts\default\InfinityLanguageStudio.Host\InfinityLanguageStudio.Host.csproj
24. Upgrade src\libs\shyryi\testing\Shyryi.Testing.Assertions\Shyryi.Testing.Assertions.csproj
25. Upgrade src\libs\shyryi\bases\maui\Shyryi.Maui.Base\Shyryi.Maui.Base.csproj
26. Upgrade src\hosts\strapi\InfinityLanguageStudio.Host.Strapi\InfinityLanguageStudio.Host.Strapi.csproj
27. Upgrade tests\services\web-api\InfinityLanguageStudio.Tests.Service.WebApi\InfinityLanguageStudio.Tests.Service.WebApi.csproj
28. Upgrade tests\libs\shyryi\outres\Shyryi.Outres.Tests\Shyryi.Outres.Tests.csproj
29. Upgrade tests\libs\shyryi\testing\Shyryi.Testing.Assertions.Tests\Shyryi.Testing.Assertions.Tests.csproj
30. Upgrade tests\libs\shyryi\bases\core\infra\Shyryi.Infra.Base.EFCore.Tests\Shyryi.Infra.Base.EFCore.Tests.csproj
31. Upgrade src\libs\shyryi\bases\maui\Shyryi.Maui.Wpf.Base\Shyryi.Maui.Wpf.Base.csproj
32. Upgrade src\libs\shyryi\bases\maui\Shyryi.Maui.Blazor.Base\Shyryi.Maui.Blazor.Base.csproj
33. Upgrade tests\libs\shyryi\essentials\Shyryi.Essentials.Tests\Shyryi.Essentials.Tests.csproj

## Settings

This section contains settings and data used by execution steps.

### Excluded projects

Table below contains projects that do belong to the dependency graph for selected projects and should not be included in the upgrade.

| Project name                                   | Description                 |
|:-----------------------------------------------|:---------------------------:|

### Aggregate NuGet packages modifications across all projects

NuGet packages used across all selected projects or their dependencies that need version update in projects that reference them.

| Package Name                              | Current Version           | New Version | Description                                                     |
|:------------------------------------------|:-------------------------:|:-----------:|:----------------------------------------------------------------|
| Aspire.Hosting.AppHost                    | 9.3.0;13.0.0              | 13.0.1      | Recommended for .NET 10.0                                       |
| Aspire.Hosting.NodeJs                     | 9.5.1                     | 9.5.2       | Recommended update                                              |
| Aspire.Hosting.PostgreSQL                 | 9.3.0;13.0.0              | 13.0.1      | Recommended for .NET 10.0                                       |
| Aspire.Hosting.Redis                      | 9.3.0                     | 13.0.1      | Recommended for .NET 10.0                                       |
| Aspire.Hosting.Testing                    | 9.0.0                     | 13.0.1      | Deprecated version, update required                             |
| Aspire.Npgsql.EntityFrameworkCore.PostgreSQL | 9.5.1;9.5.2             | 13.0.1      | Recommended for .NET 10.0                                       |
| Microsoft.AspNetCore.Authentication.JwtBearer | 8.0.0                  | 10.0.0      | Recommended for .NET 10.0                                       |
| Microsoft.AspNetCore.Components.Web       | 8.0.11                    | 10.0.0      | Recommended for .NET 10.0                                       |
| Microsoft.AspNetCore.Identity.EntityFrameworkCore | 8.0.0             | 10.0.0      | Recommended for .NET 10.0                                       |
| Microsoft.AspNetCore.OpenApi              | 8.0.19                    | 10.0.0      | Recommended for .NET 10.0                                       |
| Microsoft.EntityFrameworkCore             | 8.0.0;9.0.0               | 10.0.0      | Recommended for .NET 10.0                                       |
| Microsoft.EntityFrameworkCore.InMemory    | 9.0.0                     | 10.0.0      | Recommended for .NET 10.0                                       |
| Microsoft.EntityFrameworkCore.Proxies     | 9.0.9                     | 10.0.0      | Recommended for .NET 10.0                                       |
| Microsoft.EntityFrameworkCore.Relational  | 8.0.0;9.0.0               | 10.0.0      | Recommended for .NET 10.0                                       |
| Microsoft.Extensions.DependencyInjection.Abstractions | 9.0.0         | 10.0.0      | Recommended for .NET 10.0                                       |
| Microsoft.Extensions.Http                 | 9.0.0                     | 10.0.0      | Recommended for .NET 10.0                                       |
| Microsoft.Extensions.Http.Resilience      | 9.0.0                     | 10.0.0      | Recommended for .NET 10.0                                       |
| Microsoft.Extensions.ServiceDiscovery     | 9.0.0                     | 10.0.0      | Deprecated version, update required                             |
| OpenTelemetry.Instrumentation.AspNetCore  | 1.9.0                     | 1.14.0      | Recommended update                                               |
| OpenTelemetry.Instrumentation.Http        | 1.9.0                     | 1.14.0      | Recommended update                                               |
| System.CodeDom                            | 9.0.0                     | 10.0.0      | Recommended for .NET 10.0                                       |

### Project upgrade details
This section contains details about each project upgrade and modifications that need to be done in the project.

#### src\\libs\\shyryi\\outres\\Shyryi.Outres.Gen\\Shyryi.Outres.Gen.csproj modifications

Project properties changes:
  - Target framework should be changed to `net10.0`

NuGet packages changes:
  - System.CodeDom should be updated from `9.0.0` to `10.0.0` (recommended for .NET 10.0)

#### src\\libs\\shyryi\\essentials\\Shyryi.Essentials\\Shyryi.Essentials.csproj modifications

Project properties changes:
  - Target framework should be changed from `net8.0` to `net10.0`

#### src\\libs\\shyryi\\outres\\Shyryi.Outres\\Shyryi.Outres.csproj modifications

Project properties changes:
  - Target framework should be changed from `net8.0` to `net10.0`

#### src\\libs\\shyryi\\bases\\core\\shared\\Shyryi.Shared.Base\\Shyryi.Shared.Base.csproj modifications

Project properties changes:
  - Target framework should be changed from `net8.0` to `net10.0`

#### src\\libs\\shyryi\\bases\\core\\app\\Shyryi.App.Base\\Shyryi.App.Base.csproj modifications

Project properties changes:
  - Target framework should be changed from `net8.0` to `net10.0`

NuGet packages changes:
  - Microsoft.Extensions.DependencyInjection.Abstractions should be updated from `9.0.0` to `10.0.0` (recommended for .NET 10.0)
  - Microsoft.Extensions.Http should be updated from `9.0.0` to `10.0.0` (recommended for .NET 10.0)

#### src\\libs\\shyryi\\bases\\core\\domain\\Shyryi.Domain.Base\\Shyryi.Domain.Base.csproj modifications

Project properties changes:
  - Target framework should be changed from `net8.0` to `net10.0`

#### src\\libs\\shyryi\\bases\\core\\infra\\Shyryi.Infra.Base\\Shyryi.Infra.Base.csproj modifications

Project properties changes:
  - Target framework should be changed from `net8.0` to `net10.0`

#### src\\hosts\\InfinityLanguageStudio.Host.Shared\\InfinityLanguageStudio.Host.Shared.csproj modifications

Project properties changes:
  - Target framework should be changed from `net8.0` to `net10.0`

#### src\\libs\\shyryi\\bases\\web-api\\Shyryi.WebApi.Base\\Shyryi.WebApi.Base.csproj modifications

Project properties changes:
  - Target framework should be changed from `net8.0` to `net10.0`

#### src\\core\\main\\InfinityLanguageStudio.Main.Shared\\InfinityLanguageStudio.Main.Shared.csproj modifications

Project properties changes:
  - Target framework should be changed from `net8.0` to `net10.0`

#### src\\libs\\shyryi\\bases\\web-api\\Shyryi.WebApi.Base.AspNetCore\\Shyryi.WebApi.Base.AspNetCore.csproj modifications

Project properties changes:
  - Target framework should be changed from `net8.0` to `net10.0`

NuGet packages changes:
  - Microsoft.AspNetCore.OpenApi should be updated from `8.0.19` to `10.0.0` (recommended for .NET 10.0)

#### src\\libs\\shyryi\\bases\\core\\infra\\Shyryi.Infra.Base.EFCore\\Shyryi.Infra.Base.EFCore.csproj modifications

Project properties changes:
  - Target framework should be changed from `net8.0` to `net10.0`

NuGet packages changes:
  - Microsoft.EntityFrameworkCore should be updated from `9.0.0` to `10.0.0` (recommended for .NET 10.0)
  - Microsoft.EntityFrameworkCore.Relational should be updated from `9.0.0` to `10.0.0` (recommended for .NET 10.0)

#### src\\core\\main\\InfinityLanguageStudio.Main.Domain\\InfinityLanguageStudio.Main.Domain.csproj modifications

Project properties changes:
  - Target framework should be changed from `net8.0` to `net10.0`

#### src\\core\\main\\InfinityLanguageStudio.Main.App\\InfinityLanguageStudio.Main.App.csproj modifications

Project properties changes:
  - Target framework should be changed from `net8.0` to `net10.0`

#### src\\hosts\\default\\InfinityLanguageStudio.Host.ServiceDefaults\\InfinityLanguageStudio.Host.ServiceDefaults.csproj modifications

Project properties changes:
  - Target framework should be changed from `net8.0` to `net10.0`

NuGet packages changes:
  - Microsoft.Extensions.Http.Resilience should be updated from `9.0.0` to `10.0.0` (recommended for .NET 10.0)
  - Microsoft.Extensions.ServiceDiscovery should be updated from `9.0.0` to `10.0.0` (deprecated version, update required)
  - OpenTelemetry.Instrumentation.AspNetCore should be updated from `1.9.0` to `1.14.0` (recommended update)
  - OpenTelemetry.Instrumentation.Http should be updated from `1.9.0` to `1.14.0` (recommended update)

#### src\\libs\\shyryi\\bases\\web-api\\Shyryi.WebApi.Base.AspNetCore.EFCore\\Shyryi.WebApi.Base.AspNetCore.EFCore.csproj modifications

Project properties changes:
  - Target framework should be changed from `net8.0` to `net10.0`

NuGet packages changes:
  - Microsoft.EntityFrameworkCore should be updated from `8.0.0` to `10.0.0` (recommended for .NET 10.0)
  - Microsoft.EntityFrameworkCore.Relational should be updated from `8.0.0` to `10.0.0` (recommended for .NET 10.0)

#### src\\core\\main\\InfinityLanguageStudio.Main.Infra\\InfinityLanguageStudio.Main.Infra.csproj modifications

Project properties changes:
  - Target framework should be changed from `net8.0` to `net10.0`

NuGet packages changes:
  - Microsoft.AspNetCore.Identity.EntityFrameworkCore should be updated from `8.0.0` to `10.0.0` (recommended for .NET 10.0)
  - Microsoft.EntityFrameworkCore.Proxies should be updated from `9.0.9` to `10.0.0` (recommended for .NET 10.0)

#### src\\services\\web-api\\InfinityLanguageStudio.Service.WebApi.AspCore\\InfinityLanguageStudio.Service.WebApi.AspCore.csproj modifications

Project properties changes:
  - Target framework should be changed from `net8.0` to `net10.0`

NuGet packages changes:
  - Aspire.Npgsql.EntityFrameworkCore.PostgreSQL should be updated from `9.5.1` to `13.0.1` (recommended for .NET 10.0)
  - Microsoft.AspNetCore.Authentication.JwtBearer should be updated from `8.0.0` to `10.0.0` (recommended for .NET 10.0)

#### src\\clients\\web\\InfinityLanguageStudio.Client.Web.Blazor\\InfinityLanguageStudio.Client.Web.Blazor.csproj modifications

Project properties changes:
  - Target framework should be changed from `net8.0` to `net10.0`

NuGet packages changes:
  - Aspire.StackExchange.Redis.OutputCaching should be updated from `9.0.0` to `13.0.1` (deprecated version, update required)

#### src\\services\\web-api\\InfinityLanguageStudio.Service.WebApi.AspCore.DbInitializer\\InfinityLanguageStudio.Service.WebApi.AspCore.DbInitializer.csproj modifications

Project properties changes:
  - Target framework should be changed from `net8.0` to `net10.0`

NuGet packages changes:
  - Aspire.Npgsql.EntityFrameworkCore.PostgreSQL should be updated from `9.5.2` to `13.0.1` (recommended for .NET 10.0)
  - Microsoft.AspNetCore.Identity.EntityFrameworkCore should be updated from `8.0.0` to `10.0.0` (recommended for .NET 10.0)

#### src\\hosts\\default\\InfinityLanguageStudio.Host\\InfinityLanguageStudio.Host.csproj modifications

Project properties changes:
  - Target framework should be changed from `net8.0` to `net10.0`

NuGet packages changes:
  - Aspire.Hosting.AppHost should be updated from `9.3.0` to `13.0.1` (recommended for .NET 10.0)
  - Aspire.Hosting.NodeJs should be updated from `9.5.1` to `9.5.2` (recommended update)
  - Aspire.Hosting.PostgreSQL should be updated from `9.3.0` to `13.0.1` (recommended for .NET 10.0)
  - Aspire.Hosting.Redis should be updated from `9.3.0` to `13.0.1` (recommended for .NET 10.0)

#### src\\libs\\shyryi\\testing\\Shyryi.Testing.Assertions\\Shyryi.Testing.Assertions.csproj modifications

Project properties changes:
  - Target framework should be changed from `net8.0` to `net10.0`

#### src\\libs\\shyryi\\bases\\maui\\Shyryi.Maui.Base\\Shyryi.Maui.Base.csproj modifications

Project properties changes:
  - Target frameworks should be changed from `net8.0-android;net8.0-ios;net8.0-maccatalyst;net8.0-windows10.0.19041.0` to `net8.0-android;net8.0-ios;net8.0-maccatalyst;net8.0-windows10.0.19041.0;net10.0-windows`

#### src\\hosts\\strapi\\InfinityLanguageStudio.Host.Strapi\\InfinityLanguageStudio.Host.Strapi.csproj modifications

Project properties changes:
  - Target framework should be changed from `net8.0` to `net10.0`

NuGet packages changes:
  - Aspire.Hosting.AppHost should be updated from `13.0.0` to `13.0.1` (recommended update)
  - Aspire.Hosting.NodeJs should be updated from `9.5.1` to `9.5.2` (recommended update)
  - Aspire.Hosting.PostgreSQL should be updated from `13.0.0` to `13.0.1` (recommended update)

#### tests\\services\\web-api\\InfinityLanguageStudio.Tests.Service.WebApi\\InfinityLanguageStudio.Tests.Service.WebApi.csproj modifications

Project properties changes:
  - Target framework should be changed from `net8.0` to `net10.0`

NuGet packages changes:
  - Aspire.Hosting.Testing should be updated from `9.0.0` to `13.0.1` (deprecated version, update required)

#### tests\\libs\\shyryi\\outres\\Shyryi.Outres.Tests\\Shyryi.Outres.Tests.csproj modifications

Project properties changes:
  - Target framework should be changed from `net8.0` to `net10.0`

NuGet packages changes:
  - Microsoft.EntityFrameworkCore should be updated from `9.0.0` to `10.0.0` (recommended for .NET 10.0)
  - Microsoft.EntityFrameworkCore.InMemory should be updated from `9.0.0` to `10.0.0` (recommended for .NET 10.0)

#### tests\\libs\\shyryi\\testing\\Shyryi.Testing.Assertions.Tests\\Shyryi.Testing.Assertions.Tests.csproj modifications

Project properties changes:
  - Target framework should be changed from `net8.0` to `net10.0`

#### tests\\libs\\shyryi\\bases\\core\\infra\\Shyryi.Infra.Base.EFCore.Tests\\Shyryi.Infra.Base.EFCore.Tests.csproj modifications

Project properties changes:
  - Target framework should be changed from `net8.0` to `net10.0`

NuGet packages changes:
  - Microsoft.EntityFrameworkCore should be updated from `9.0.0` to `10.0.0` (recommended for .NET 10.0)
  - Microsoft.EntityFrameworkCore.InMemory should be updated from `9.0.0` to `10.0.0` (recommended for .NET 10.0)

#### src\\libs\\shyryi\\bases\\maui\\Shyryi.Maui.Wpf.Base\\Shyryi.Maui.Wpf.Base.csproj modifications

Project properties changes:
  - Target frameworks should be changed from `net8.0-android;net8.0-ios;net8.0-maccatalyst;net8.0-windows10.0.19041.0` to `net8.0-android;net8.0-ios;net8.0-maccatalyst;net8.0-windows10.0.19041.0;net10.0-windows`

#### src\\libs\\shyryi\\bases\\maui\\Shyryi.Maui.Blazor.Base\\Shyryi.Maui.Blazor.Base.csproj modifications

Project properties changes:
  - Target framework should be changed from `net8.0` to `net10.0`

NuGet packages changes:
  - Microsoft.AspNetCore.Components.Web should be updated from `8.0.11` to `10.0.0` (recommended for .NET 10.0)

#### tests\\libs\\shyryi\\essentials\\Shyryi.Essentials.Tests\\Shyryi.Essentials.Tests.csproj modifications

Project properties changes:
  - Target framework should be changed from `net8.0` to `net10.0`
