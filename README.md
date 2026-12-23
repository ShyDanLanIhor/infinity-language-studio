# Infinity Language Studio

A web application for a language school. Visitors read the news and sign up, students see their own lessons, teachers plan lessons from templates, and an administrator manages teachers and news.

The server is written in C# with ASP.NET Core and the website in Angular. .NET Aspire starts them together with a PostgreSQL database.

## One contract for the server and the C# client

Each of the 16 data services of the server is a C# interface. This is the whole contract of the lessons, [`ILessonService.cs`](src/core/main/InfinityLanguageStudio.Main.Shared/IServices/ILessonService.cs):

```csharp
public interface ILessonService :
    IEntityCrudService<LessonDto, Guid>,
    INamableIdInfoService<LessonDto, Guid>
{
    public Task<IRunResult<LessonDto[]>> GetByUserId(LessonQuery.GetByUserId request, CancellationToken cancellationToken = default);
}
```

The rest follows from it:

- **Addresses.** The server reads the interfaces when it starts, and the method above becomes `lesson/get-by-user-id`. The HTTP method follows from the kind of request: a query without parameters is a GET, a partial change is a PATCH, any other change that can safely be repeated is a PUT, and everything else is a POST. When a request has no handler, the server does not start.
- **The client.** A source generator writes it from the same interfaces while the program is built. The calls of the Angular website are written by hand.
- **Access.** Each address has exactly one rule, and the rules stand in one file, [`IlsWebApiEndpoints.cs`](src/services/web-api/InfinityLanguageStudio.Service.WebApi.AspCore/Endpoints/IlsWebApiEndpoints.cs). Which records a user may see is decided by the handlers, so a student reads only their own lessons.

Signing up and signing in stay in an ordinary controller.

## Folders

```
src/
├─ clients/   the generated C# client, the Angular website, a trial page in Blazor
├─ core/      what the school is about: entities, service interfaces, the database
├─ services/  the web server
├─ hosts/     .NET Aspire: starts the database, the server and a website together
└─ libs/      libraries that know nothing about the school
tests/        the same folders as in src
```

The main libraries:

| Library | What it does |
|---|---|
| `Shyryi.Outres` | results with a state, a message and a value |
| `Shyryi.Extras.Mediator` | hands a request to its handler |
| `Shyryi.Extras.Patching` | carries and applies a change of a few properties of an object |
| `Shyryi.WebApi.*` | server addresses and a typed client from interfaces |
| `Shyryi.UI.MVVM.*` | view models that depend on no UI framework, and adapters for Avalonia |

## How to run it

You need the .NET 10 SDK with the .NET 8 runtime, Node.js 22 or newer, and Docker.

1. Go to the program that starts everything:

   ```
   cd src/hosts/angular/InfinityLanguageStudio.Host.Angular
   ```

2. Choose the name and the password of the administrator and the key that signs the tokens. The password and the key have no default value, and the program does not start without them.

   ```
   dotnet user-secrets set "WebApiService:Administrator:UserName" "<name>"
   dotnet user-secrets set "WebApiService:Administrator:Password" "<password>"
   dotnet user-secrets set "WebApiService:Jwt:Key" "<any text of 32 characters or more>"
   ```

3. Start it:

   ```
   dotnet run
   ```

The console prints the address of the Aspire dashboard, and the dashboard shows the addresses of the website and of the server. The first start takes longer, because it downloads the image of the database and the packages of the website. No e-mails are sent by default.

## Tests

From the root of the repository:

```
dotnet test InfinityLanguageStudio.sln
```

They need neither Docker nor a database. Among other things they start the programs without secrets and expect them to stop, compare the addresses of the data services with a list, and read each kind of record through the whole server from a database in memory.

## State of the project

The website covers signing up, profiles, lessons, lesson templates, news and users. Planning lessons ahead from a schedule is in the code and not on the website yet. The next client is a desktop application with Avalonia, and the base of its view models is ready.
