using InfinityLanguageStudio.Client.Web.Blazor;
using InfinityLanguageStudio.Client.Web.Blazor.Components;
using InfinityLanguageStudio.Host.ServiceDefaults;
using InfinityLanguageStudio.Host.Shared;
using InfinityLanguageStudio.Main.App.IServices;
using Shyryi.App.Base.Utils;

var builder = WebApplication.CreateBuilder(args);

// Add service defaults & Aspire client integrations.
builder.AddServiceDefaults();
builder.AddRedisOutputCache(HostConfig.Resource.Cache.Redis.ResourceName);

// Add services to the container.
builder.Services.AddRazorComponents()
       .AddInteractiveServerComponents();

var webApiUri = new Uri($"https+http://{HostConfig.Resource.Api.AspCore.Ils.ResourceName}");

builder.Services.AddHttpClient<WeatherApiClient>(client =>
       {
           // This URL uses "https+http://" to indicate HTTPS is preferred over HTTP.
           // Learn more about service discovery scheme resolution at https://aka.ms/dotnet/sdschemes.
           client.BaseAddress = webApiUri;
       });

builder.Services.AddServiceProxy(options =>
       {
           options.AddHttpClient(client =>
           {
               client.BaseAddress = webApiUri;
           });

           options.AddService<IPersonService>();
       });

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

//app.UseOutputCache();

app.MapRazorComponents<App>()
   .AddInteractiveServerRenderMode();

app.MapDefaultEndpoints();

app.Run();
