using MediaLib.Web;
using MediaLib.Web.Auth;
using MediaLib.Web.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("https://localhost:7273/") });
builder.Services.AddScoped<ApiClient>();
builder.Services.AddAuthorizationCore();
builder.Services.AddScoped<JwtAuthenticationStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(provider => provider.GetRequiredService<JwtAuthenticationStateProvider>());
builder.Services.AddScoped<IAuthApiService, AuthApiService>();
builder.Services.AddScoped<ILivreApiService, LivreApiService>();
builder.Services.AddScoped<ICatalogueApiService, CatalogueApiService>();
builder.Services.AddScoped<IEmpruntApiService, EmpruntApiService>();
builder.Services.AddScoped<IAdminApiService, AdminApiService>();

await builder.Build().RunAsync();
