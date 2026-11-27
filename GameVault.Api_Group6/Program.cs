var builder = WebApplication.CreateBuilder(args);

// TODO (Teammate 1): AddDbContext<AppDbContext>(UseSqlite(...)) with GameVaultDB_Group6.db
// TODO (Teammate 2): AddIdentity<AppUser, IdentityRole>().AddEntityFrameworkStores<AppDbContext>()
// TODO (Teammate 2): AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(...)
// TODO (Teammate 1): AddScoped<IStudioRepository, StudioRepository>() and the other two repositories

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// TODO (Teammate 2): IncludeXmlComments and a Bearer security definition for the Swagger Authorize button
builder.Services.AddSwaggerGen();

var app = builder.Build();

// TODO (Teammate 1): Migrate() the database, then await GameDataSeeder.SeedAsync(db);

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
