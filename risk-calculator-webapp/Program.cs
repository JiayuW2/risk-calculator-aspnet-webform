using risk_calculator_webapp;
using risk_calculator_webapp.Components;

var builder = WebApplication.CreateBuilder(args);

// Add Blazor Server services (modern .NET 8+ pattern).
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Register application services in DI.
builder.Services.AddScoped<RiskCalculator>();
builder.Services.AddScoped<MonteCarloService>();
builder.Services.AddMemoryCache();
builder.Services.AddScoped<RiskAlertService>();

builder.Services.AddHttpContextAccessor();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
