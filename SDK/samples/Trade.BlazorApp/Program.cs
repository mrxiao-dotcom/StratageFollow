using Serilog;
using Trade.BlazorApp;
using Trade.BlazorApp.Components;
using Trade.Client.Core;
using Trade.Client.Core.Settings;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddHostedService<Worker>();

var ctpSetting = builder.Configuration.GetSection(nameof(ClientSetting)).Get<ClientSetting>();

builder.Services.AddSingleton<ClientSetting>(ctpSetting ?? new());

builder.Services.AddSingleton<ITradeClient, TradeClient>();
builder.Services.AddSingleton<TraderStore>();

builder.Services.AddSerilog((services, loggerConfiguration) => loggerConfiguration
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console());

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();


app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
