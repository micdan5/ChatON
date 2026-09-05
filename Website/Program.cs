using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OAuth;
using Microsoft.EntityFrameworkCore;
using OpenIddict.Abstractions;
using OpenIddict.EntityFrameworkCore;
using Webserver.Pages;
using Webserver.Services;
using Webserver.Backend;
using static OpenIddict.Abstractions.OpenIddictConstants;
using Microsoft.Extensions.DependencyInjection;
using OpenIddict.Abstractions;
using OpenIddict.Core;
using Webserver.Middleware;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://localhost:5144");

Configuration C = new Configuration();
// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

builder.Services.AddHostedService<DbMigrator>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
    {
        options.Cookie.Name = "ChatONSEC";
        options.LoginPath = "/Login";
        options.AccessDeniedPath = "/404";
    });

/* 
 dotnet tool install --global dotnet-ef --version 9.0.16
dotnet ef migrations add InitialOpenIddict --project . --startup-project .
dotnet ef migrations script -o MigrationScripts/0002-OpenIddictSchema.sql
*/

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseNpgsql(C.ReadConfigValue("Database:ConnectionString"));

    options.UseOpenIddict();
});

builder.Services.AddOpenIddict()
    .AddCore(options => options.UseEntityFrameworkCore().UseDbContext<ApplicationDbContext>())
    .AddServer(options =>
    {
        options.SetAuthorizationEndpointUris("/connect/authorize")
                .SetTokenEndpointUris("/connect/token")
                .AllowAuthorizationCodeFlow()
                .AllowRefreshTokenFlow()
                .AcceptAnonymousClients();
    });

builder.Services.AddOpenIddict().AddServer();

builder.Services.AddScoped<Users>();
builder.Services.AddScoped<ProfileImages>();
builder.Services.AddHttpClient<HttpService>();


var app = builder.Build();


using (var scope = app.Services.CreateScope())
{
    var sp = scope.ServiceProvider;
    var applicationManager = sp.GetRequiredService<IOpenIddictApplicationManager>();
    var authorizationManager = sp.GetRequiredService<IOpenIddictAuthorizationManager>();
    var scopeManager = sp.GetRequiredService<IOpenIddictScopeManager>();
    var tokenManager = sp.GetRequiredService<IOpenIddictTokenManager>();
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseStatusCodePagesWithRedirects("/{0}");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseMiddleware<RequestResponseLoggingMiddleware>();

app.UseStatusCodePagesWithRedirects("/{0}");

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages().WithStaticAssets();
app.MapStaticAssets();
app.UseEndpoints(endpoints =>
{
    endpoints.MapRazorPages();
    endpoints.MapControllers();
});


await using (var scope = app.Services.CreateAsyncScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await context.Database.EnsureCreatedAsync();
    var sp = scope.ServiceProvider;
    var manager = scope.ServiceProvider.GetRequiredService<IOpenIddictApplicationManager>();
    if (await manager.FindByClientIdAsync("service-worker") is null)
    {
        var applicationManager = sp.GetRequiredService<IOpenIddictApplicationManager>();
        if (await applicationManager.FindByClientIdAsync(C.ReadConfigValue("Settings:CLIENT_ID")) is null)
        {
            await manager.CreateAsync(new OpenIddictApplicationDescriptor
            {
                ClientId = C.ReadConfigValue("Settings:CLIENT_ID"),
                ClientSecret = C.ReadConfigValue("Settings:CLIENT_SECRET"),
                Permissions =
            {
                Permissions.Endpoints.Token,
                Permissions.GrantTypes.ClientCredentials
            }
            });
        }
    }
}

app.Run();




