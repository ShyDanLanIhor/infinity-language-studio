using InfinityLanguageStudio.Host.Shared;
using IlsWebApiProj = Projects.InfinityLanguageStudio_Service_WebApi_AspCore;

var builder = DistributedApplication.CreateBuilder(args);

// Publishing writes only the names of the secrets, so their values are needed for a run alone.
if (builder.ExecutionContext.IsRunMode)
{
    RequiredSettings.EnsureSet("the user secrets of this host or its appsettings.json",
                               name => builder.Configuration[name],
                               HostConfig.Environment.Variable.WebApiAdmin.Password.SettingName,
                               HostConfig.Environment.Variable.Jwt.Key.SettingName);
}

var administratorPassword = builder.AddParameterFromConfiguration("administrator-password",
                                                                  HostConfig.Environment.Variable.WebApiAdmin.Password.SettingName,
                                                                  secret: true);

var jwtKey = builder.AddParameterFromConfiguration("jwt-key",
                                                   HostConfig.Environment.Variable.Jwt.Key.SettingName,
                                                   secret: true);

var postgres = builder.AddPostgres(HostConfig.Resource.Database.Postgres.ResourceName)
                      .WithPgAdmin();

var ilsDb = postgres.AddDatabase(HostConfig.Resource.Database.Ils.ResourceName);

var ilsWebApiService = builder.AddProject<IlsWebApiProj>(HostConfig.Resource.Api.AspCore.Ils.ResourceName)
                              .WithReference(ilsDb)
                              .WaitFor(ilsDb)
                              .WithExternalHttpEndpoints()
                              .WithEnvironment(HostConfig.Environment.Variable.WebApiAdmin.UserName.EnvVarName,
                                               builder.Configuration["WebApiService:Administrator:UserName"]
                                            ?? HostConfig.Environment.Variable.WebApiAdmin.UserName.DefaultValue)
                              .WithEnvironment(HostConfig.Environment.Variable.WebApiAdmin.Password.EnvVarName,
                                               administratorPassword)
                              .WithEnvironment(HostConfig.Environment.Variable.WebApiAdmin.Email.EnvVarName,
                                               builder.Configuration["WebApiService:Administrator:Email"])
                              .WithEnvironment(HostConfig.Environment.Variable.DefaultSmtpClient.Host.EnvVarName,
                                               builder.Configuration["WebApiService:SmtpClient:Host"])
                              .WithEnvironment(HostConfig.Environment.Variable.DefaultSmtpClient.Port.EnvVarName,
                                               builder.Configuration["WebApiService:SmtpClient:Port"])
                              .WithEnvironment(HostConfig.Environment.Variable.DefaultSmtpClient.UserName.EnvVarName,
                                               builder.Configuration["WebApiService:SmtpClient:UserName"])
                              .WithEnvironment(HostConfig.Environment.Variable.DefaultSmtpClient.Password.EnvVarName,
                                               builder.Configuration["WebApiService:SmtpClient:Password"])
                              .WithEnvironment(HostConfig.Environment.Variable.Google.JSMaps.ApiKey.EnvVarName,
                                               builder.Configuration["WebApiService:Google:Maps:ApiKey"])
                              .WithEnvironment(HostConfig.Environment.Variable.App.State.EnvVarName,
                                               builder.Configuration["WebApiService:App:State"]
                                            ?? HostConfig.Environment.Variable.App.State.DefaultValue);

var angularWebClient = builder.AddJavaScriptApp(HostConfig.Resource.Client.Angular.ResourceName,
                                                HostConfig.Resource.Client.Angular.ProjectPath,
                                                "start")
                              .WithReference(ilsWebApiService)
                              .WaitFor(ilsWebApiService)
                              .WithHttpEndpoint(env: "PORT")
                              .WithExternalHttpEndpoints()
                              .PublishAsDockerFile();

var angularEndpoint = angularWebClient.GetEndpoint("http");
var webapiserviceEndpoint = ilsWebApiService.GetEndpoint("https");

ilsWebApiService.WithEnvironment(HostConfig.Environment.Variable.Resource.Client.Angular.Url.EnvVarName,
                                 angularEndpoint)
                .WithEnvironment(HostConfig.Environment.Variable.Jwt.Key.EnvVarName,
                                 jwtKey)
                .WithEnvironment(HostConfig.Environment.Variable.Jwt.Issuer.EnvVarName,
                                 webapiserviceEndpoint)
                .WithEnvironment(HostConfig.Environment.Variable.Jwt.Audience.EnvVarName,
                                 angularEndpoint);

var app = builder.Build();

await app.RunAsync();