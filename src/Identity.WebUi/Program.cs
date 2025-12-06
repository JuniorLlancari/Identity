using Blazored.SessionStorage;
using Identity.WebUi.App;
using Identity.WebUi.Modules.Auth.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor.Services;
using Scrutor;
using System.Reflection;
var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

{
    var config = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
    builder.Services.AddSingleton<IConfiguration>(config);
    builder.Services.AddSingleton(sp => new HttpClient { BaseAddress = new Uri(config.GetValue<string>("UrlServicios:UrlApiBackend")!) });
}

builder.Services.AddBlazoredSessionStorage();
builder.Services.AddMudServices();

builder.Services.Scan(selector => selector
    .FromAssemblies(Assembly.GetExecutingAssembly())
    .AddClasses(false)
    .UsingRegistrationStrategy(RegistrationStrategy.Skip)
    .AsMatchingInterface()
    .WithScopedLifetime());

builder.Services.AddOidcAuthentication(options =>
{
    options.ProviderOptions.Authority = "https://localhost:5051";
    options.ProviderOptions.ClientId = "Cliente02";
    options.ProviderOptions.ResponseType = "code";

    options.ProviderOptions.DefaultScopes.Clear();
    options.ProviderOptions.DefaultScopes.Add("openid");
    options.ProviderOptions.DefaultScopes.Add("profile");
    options.ProviderOptions.DefaultScopes.Add("email");
    options.ProviderOptions.DefaultScopes.Add("api1");

    options.ProviderOptions.RedirectUri = "https://localhost:5041/login-callback";
    options.ProviderOptions.PostLogoutRedirectUri = "https://localhost:5041/";
});



builder.Services.AddScoped<AuthProviderService>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp => sp.GetRequiredService<AuthProviderService>());

builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddAuthorizationCore();

await builder.Build().RunAsync();
