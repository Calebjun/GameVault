// Author: Layan Khalaf
// Purpose: Registers the named HttpClient, Session and GameVaultApiService (requirement 9).

using GameVault.WebClient.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// Named HttpClient for the Web API (base URL from appsettings.json -> "ApiBaseUrl")
builder.Services.AddHttpClient(GameVaultApiService.ClientName, client =>
{
    client.BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"]!);
});

// Session stores the JWT on the server; HttpContextAccessor lets the service read it
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(60);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
builder.Services.AddHttpContextAccessor();

// Controllers ask for IGameVaultApiService and get GameVaultApiService
builder.Services.AddScoped<IGameVaultApiService, GameVaultApiService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// Must run before any controller or view uses HttpContext.Session
app.UseSession();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();