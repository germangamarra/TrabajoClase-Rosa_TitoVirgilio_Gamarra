using Interface.Components;
using Microsoft.EntityFrameworkCore;
using Repository;
using Services;

var builder = WebApplication.CreateBuilder(args);

// Registrar servicios y DbContext ANTES de Build
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddDbContext<SqlContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"),
        providerOptions => providerOptions.EnableRetryOnFailure()));

// Repositories y services que usan EF → Scoped
builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<UserService>();

builder.Services.AddScoped<CatalogRepository>();
builder.Services.AddScoped<CatalogService>();

builder.Services.AddScoped<DeteccionRepository>();
builder.Services.AddScoped<DetecDuplicateService>();

builder.Services.AddScoped<ItemService>();

// Servicios que no usan EF pueden ser Singleton (aquí quedan Scoped)
builder.Services.AddScoped<SessionManager>();
builder.Services.AddScoped<ClusterService>();

// CsvService y AuditService si usan EF → Scoped
builder.Services.AddScoped<CsvService>();
builder.Services.AddScoped<AuditService>();

var app = builder.Build();

// Aplicar migraciones de forma controlada tras Build
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var db = services.GetRequiredService<SqlContext>();
        if (db.Database.GetPendingMigrations().Any())
        {
            db.Database.Migrate();
        }
    }
    catch (Exception ex)
    {
        Console.Error.WriteLine($"Error al aplicar migraciones: {ex.Message}");
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();