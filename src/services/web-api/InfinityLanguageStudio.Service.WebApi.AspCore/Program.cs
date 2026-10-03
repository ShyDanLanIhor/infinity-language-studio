using InfinityLanguageStudio.Host.ServiceDefaults;
using InfinityLanguageStudio.Host.Shared;
using InfinityLanguageStudio.Main.App.IData;
using InfinityLanguageStudio.Main.Domain.Entities;
using InfinityLanguageStudio.Main.Infra.Data;
using InfinityLanguageStudio.Main.Infra.Dtos;
using InfinityLanguageStudio.Main.Infra.Entities;
using InfinityLanguageStudio.Main.Shared.Dtos;
using InfinityLanguageStudio.Service.WebApi.AspCore.Repos;
using InfinityLanguageStudio.Service.WebApi.AspCore.Services;
using InfinityLanguageStudio.Service.WebApi.AspCore.Services.IServices;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Shyryi.Essentials.Enums;
using Shyryi.Extras.Mediator.Utils;
using Shyryi.Infra.Base.Utils;
using Shyryi.WebApi.Base.AspNetCore.Filters;
using Shyryi.WebApi.Base.AspNetCore.Utils;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json.Serialization;

var clientUrl = Environment.GetEnvironmentVariable(HostConfig.Environment.Variable.Resource.Client.Angular.Url.EnvVarName);
if (clientUrl is null) throw new ArgumentNullException(nameof(clientUrl));

RequiredSettings.EnsureSet("the environment variables",
                           Environment.GetEnvironmentVariable,
                           HostConfig.Environment.Variable.WebApiAdmin.UserName.EnvVarName,
                           HostConfig.Environment.Variable.WebApiAdmin.Password.EnvVarName,
                           HostConfig.Environment.Variable.Jwt.Key.EnvVarName);

var builder = WebApplication.CreateBuilder(args);

// Add service defaults & Aspire client integrations.
builder.AddServiceDefaults();

// Add services to the container.
builder.Services.AddProblemDetails();

builder.AddNpgsqlDbContext<IlsDbContext>(HostConfig.Resource.Database.Ils.ResourceName,
       configureDbContextOptions: config =>
       {
           config.UseLazyLoadingProxies()
                 .EnableSensitiveDataLogging();
       });

builder.Services.AddScoped<IIlsDbDataContext, IlsDbDataContext>();

builder.Services.AddIdentity<AppUser, AppRole>(config =>
                {
                    config.User.RequireUniqueEmail = true;

                    config.Password.RequiredLength = 8;
                    config.Password.RequireDigit = true;
                    config.Password.RequireLowercase = true;
                    config.Password.RequireUppercase = true;
                    config.Password.RequireNonAlphanumeric = true;

                    config.SignIn.RequireConfirmedAccount = false;
                })
                .AddEntityFrameworkStores<IlsDbContext>()
                .AddDefaultTokenProviders();

builder.Services.AddAuthentication(config =>
                {
                    config.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                    config.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                })
                .AddJwtBearer(config =>
                {
                    var jwtKey = Environment.GetEnvironmentVariable(HostConfig.Environment.Variable.Jwt.Key.EnvVarName);
                    if (jwtKey is null) throw new ArgumentNullException(nameof(jwtKey));

                    var jwtKeyBytes = Encoding.UTF8.GetBytes(jwtKey);
                    var securityKey = new SymmetricSecurityKey(jwtKeyBytes);

                    var jwtIssuer = Environment.GetEnvironmentVariable(HostConfig.Environment.Variable.Jwt.Issuer.EnvVarName);
                    var jwtAudience = Environment.GetEnvironmentVariable(HostConfig.Environment.Variable.Jwt.Audience.EnvVarName);

                    config.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,

                        IssuerSigningKey = securityKey,
                        ValidIssuer = jwtIssuer,
                        ValidAudience = jwtAudience,
                    };
                });

builder.Services.AddOutresActionResultProvider();

builder.Services.AddScoped<IEmailService, EmailService>();

// Custom handlers of this assembly (and handlers derived from the generic ones) take precedence over the AddEntities defaults.
builder.Services.AddMediator(typeof(Program).Assembly);

builder.Services.AddEntities<IIlsDbDataContext>(entities =>
                {
                    entities.Add<AppPerson, AppPersonDto, Guid>().WithPersonNamingIdInfo();
                    entities.Add<AppRole, AppRoleDto, Guid>().WithIdInfo();
                    entities.Add<AppUser, AppUserDto, Guid>().WithProvidedNameIdInfo().UseInjection<AppUserInjectionService>();
                    entities.Add<CalendarLesson, CalendarLessonDto, Guid>().WithNamableIdInfo();
                    entities.Add<CustomCalendarLesson, CustomCalendarLessonDto, Guid>().WithNamableIdInfo();
                    entities.Add<DailyCalendarLesson, DailyCalendarLessonDto, Guid>().WithNamableIdInfo();
                    entities.Add<LearningGroup, LearningGroupDto, Guid>().WithNamedIdInfo();
                    entities.Add<Lesson, LessonDto, Guid>().WithNamableIdInfo();
                    entities.Add<LessonSchedule, LessonScheduleDto, Guid>().WithNamedIdInfo();
                    entities.Add<LessonTemplate, LessonTemplateDto, Guid>().WithNamedIdInfo();
                    entities.Add<MonthlyCalendarLesson, MonthlyCalendarLessonDto, Guid>().WithNamableIdInfo();
                    entities.Add<Person, PersonDto, Guid>().WithPersonNamingIdInfo();
                    entities.Add<Publication, PublicationDto, Guid>().WithNamableIdInfo().UseRepo<PublicationRepo>();
                    entities.Add<WeekDay, WeekDayDto, int>().WithProvidedNameEnumedIdInfo<DayOfWeek>();
                    entities.Add<WeeklyCalendarLesson, WeeklyCalendarLessonDto, Guid>().WithNamableIdInfo();
                    entities.Add<YearMonth, YearMonthDto, int>().WithProvidedNameEnumedIdInfo<MonthOfYear>();
                });

builder.Services.AddControllers(config =>
                {
                    config.AddServiceProxyControllers();
                    config.Filters.Add<ReturnTypeHeaderFilter>();
                })
                .AddEntityControllers()
                .AddJsonOptions(config =>
                {
                    config.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;

                    config.JsonSerializerOptions.Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping;
                });

builder.Services.AddAuthorization();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(config =>
                {
                    config.CustomSchemaIds(type =>
                    {
                        string BuildId(Type t)
                        {
                            if (t.IsArray) return $"{BuildId(t.GetElementType()!)}Array";

                            var nullableUnderlying = Nullable.GetUnderlyingType(t);
                            if (nullableUnderlying is not null) return $"{BuildId(nullableUnderlying)}Nullable";

                            if (t.IsGenericType)
                            {
                                var name = t.Name;
                                var tick = name.IndexOf('`');
                                if (tick >= 0) name = name[..tick];

                                var args = string.Join("And", t.GetGenericArguments().Select(BuildId));

                                return $"{name}Of{args}";
                            }

                            return (t.FullName ?? t.Name)
                                .Replace(".", "")
                                .Replace("+", "");
                        }

                        return BuildId(type);
                    });
                });

builder.Services.AddCors();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<IlsDbContext>();
    await db.Database.EnsureCreatedAsync();
}

app.UseDeveloperExceptionPage();

app.UseRouting();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseCors(config =>
   {
       config.WithOrigins(clientUrl)
             .AllowAnyMethod()
             .AllowAnyHeader()
             .AllowCredentials();
   });

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapDefaultEndpoints();

await app.RunAsync();
