using Interface.Components;
using Microsoft.EntityFrameworkCore;
using Services;
using Repository;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddDbContext<SqlContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString(name: "UserConnection"),
        providerOptions => providerOptions.EnableRetryOnFailure()));

builder.Services.AddSingleton<UserRepository>();
builder.Services.AddSingleton<UserService>();

builder.Services.AddScoped<ItemService>();

builder.Services.AddDbContext<SqlContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("CatalogConnection"),
        providerOptions => providerOptions.EnableRetryOnFailure()));

builder.Services.AddSingleton<CatalogRepository>();
builder.Services.AddSingleton<CatalogService>();

builder.Services.AddSingleton<DeteccionRepository>();
builder.Services.AddSingleton<DetecDuplicateService>();

builder.Services.AddSingleton<SessionManager>();

builder.Services.AddSingleton<ClusterService>();

builder.Services.AddSingleton<CsvService>();

builder.Services.AddSingleton<AuditService>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();