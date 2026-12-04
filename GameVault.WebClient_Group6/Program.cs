using GameVault.WebClient.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// Session stores the JWT, email and role after login (server-side, keyed by a cookie).
builder.Services.AddHttpContextAccessor();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(60);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// TODO: AddHttpClient("GameVaultApi", c => c.BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"]!));
// TODO: replace the fake with the real service:
//   builder.Services.AddScoped<IGameVaultApiService, GameVaultApiService>();
builder.Services.AddSingleton<IGameVaultApiService, FakeGameVaultApiService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseSession();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();