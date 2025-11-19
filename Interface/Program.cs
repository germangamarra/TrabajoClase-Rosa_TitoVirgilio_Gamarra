using Interface.Components;
using Microsoft.EntityFrameworkCore;
using Repository;
using Services;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddDbContext<SqlContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"),
        providerOptions => providerOptions.EnableRetryOnFailure()));

builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<CatalogRepository>();
builder.Services.AddScoped<CatalogService>();
builder.Services.AddScoped<DeteccionRepository>();
builder.Services.AddScoped<DetecDuplicateService>();
builder.Services.AddScoped<ItemService>();
builder.Services.AddSingleton<SessionManager>();
builder.Services.AddScoped<ClusterService>();
builder.Services.AddScoped<CsvService>();
builder.Services.AddScoped<AuditoryRepository>();
builder.Services.AddScoped<AuditService>();
builder.Services.AddScoped<ReservationRepository>();
builder.Services.AddScoped<ReservationService>();
builder.Services.AddScoped<ConfigRepository>();
builder.Services.AddScoped<ConfigService>();
builder.Services.AddScoped<NotificatoionRepository>();
builder.Services.AddScoped<NotificationService>();


var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    var db = scope.ServiceProvider.GetRequiredService<SqlContext>();
    try
    {
        if (db.Database.GetPendingMigrations().Any())
        {
            db.Database.Migrate();
        }
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Error al aplicar migraciones en el arranque.");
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


app.MapGet("/audit/export/csv", (DateTime from, DateTime to, AuditService audit) =>
{
    if (from > to)
        return Results.BadRequest("El rango de fechas es inválido (from > to).");

    var fromUtc = DateTime.SpecifyKind(from, DateTimeKind.Local).ToUniversalTime();
    var toUtc = DateTime.SpecifyKind(to, DateTimeKind.Local).ToUniversalTime();

    string csv = audit.ExportCsv(fromUtc, toUtc, ';');
    var bytes = Encoding.UTF8.GetBytes(csv);

    var fileName = $"audits_{fromUtc:yyyyMMddHHmmss}_{toUtc:yyyyMMddHHmmss}.csv";

    return Results.File(
        bytes,
        "text/csv; charset=utf-8",
        fileName
    );
});

app.MapGet("/audit/export/xlsx", (DateTime from, DateTime to, AuditService audit) =>
{
    if (from > to)
        return Results.BadRequest("El rango de fechas es inválido (from > to).");

    var fromUtc = DateTime.SpecifyKind(from, DateTimeKind.Local).ToUniversalTime();
    var toUtc = DateTime.SpecifyKind(to, DateTimeKind.Local).ToUniversalTime();

    byte[] xlsx = audit.ExportXlsx(fromUtc, toUtc);

    var fileName = $"audits_{fromUtc:yyyyMMddHHmmss}_{toUtc:yyyyMMddHHmmss}.xlsx";

    return Results.File(
        xlsx,
        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        fileName
    );
});

app.Run();
