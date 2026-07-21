using risk_calculator_webapp.Components;
using risk_calculator_webapp;

var builder = WebApplication.CreateBuilder(args);

// Add Blazor Server services
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Register business logic services from App_Code
builder.Services.AddSingleton<RiskCalculator>();
builder.Services.AddScoped<MonteCarloService>();
builder.Services.AddScoped<RiskAlertService>();

// Register scoped state service to replace Session/ViewState usage
builder.Services.AddScoped<SimulationStateService>();

// Required for RiskAlertService session-based alert storage
builder.Services.AddHttpContextAccessor();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();
app.UseSession();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
