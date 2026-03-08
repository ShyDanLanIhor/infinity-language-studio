using InfinityLanguageStudio.Host.Shared;
using IlsWebApiProj = Projects.InfinityLanguageStudio_Service_WebApi_AspCore;
using IlsBlazorWebApi = Projects.InfinityLanguageStudio_Client_Web_Blazor;

var builder = DistributedApplication.CreateBuilder(args);

var cache = builder.AddRedis(HostConfig.Resource.Cache.Redis.ResourceName);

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
                                               builder.Configuration["WebApiService:Administrator:Password"]
                                            ?? HostConfig.Environment.Variable.WebApiAdmin.Password.DefaultValue)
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

var blazorWebClient = builder.AddProject<IlsBlazorWebApi>(HostConfig.Resource.Client.Blazor.ResourceName)
                             .WithExternalHttpEndpoints()
                             .WithReference(cache)
                             .WaitFor(cache)
                             .WithReference(ilsWebApiService)
                             .WaitFor(ilsWebApiService);

var webapiserviceEndpoint = ilsWebApiService.GetEndpoint("http");
var blazorWebClientEndpoint = blazorWebClient.GetEndpoint("http");

ilsWebApiService.WithEnvironment(HostConfig.Environment.Variable.Jwt.Key.EnvVarName,
                                 builder.Configuration["WebApiService:Jwt:Key"]
                              ?? HostConfig.Environment.Variable.Jwt.Key.DefaultValue)
                .WithEnvironment(HostConfig.Environment.Variable.Jwt.Issuer.EnvVarName,
                                 webapiserviceEndpoint)
                .WithEnvironment(HostConfig.Environment.Variable.Resource.Client.Angular.Url.EnvVarName,
                                 blazorWebClientEndpoint);

var app = builder.Build();

await app.RunAsync();
