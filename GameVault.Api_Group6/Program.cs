using GameVault.Api.Data;
using GameVault.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Alison - Register DBContext and identity services
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddIdentity<AppUser, IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>();

// TODO (Teammate 2): AddIdentity<AppUser, IdentityRole>().AddEntityFrameworkStores<AppDbContext>()
// TODO (Teammate 2): AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(...)
// TODO (Teammate 1): AddScoped<IStudioRepository, StudioRepository>() and the other two repositories

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// TODO (Teammate 2): IncludeXmlComments and a Bearer security definition for the Swagger Authorize button
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Alison - Seed the database
using (var scope = app.Services.CreateScope()) { 
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>(); 
    await GameDataSeeder.SeedAsync(db);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Order matters: authentication before authorization.
// TODO (Teammate 2): app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
