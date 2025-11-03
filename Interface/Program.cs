using Interface.Components;
using Microsoft.EntityFrameworkCore;
using Repository;
using Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// DbContext: un solo contexto si usás una base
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

// Servicios que no usan EF pueden ser Singleton
builder.Services.AddSingleton<SessionManager>();
builder.Services.AddScoped<ClusterService>();

// Si CsvService o AuditService usan EF o CatalogService → Scoped
builder.Services.AddScoped<CsvService>();
builder.Services.AddScoped<AuditService>();

var app = builder.Build();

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