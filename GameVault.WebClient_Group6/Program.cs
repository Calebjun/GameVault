var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// TODO (Teammate 3): AddHttpClient("GameVaultApi", c => c.BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"]!));
// TODO (Teammate 3): AddDistributedMemoryCache(), AddSession(...), AddHttpContextAccessor()
// TODO (Teammate 3): AddScoped<IGameVaultApiService, GameVaultApiService>()

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// TODO (Teammate 3): app.UseSession();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
