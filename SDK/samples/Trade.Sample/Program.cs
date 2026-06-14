using Serilog;
using Trade.Client.Core;
using Trade.Client.Core.Settings;
using Trade.Sample;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddHostedService<Worker>();

var ctpSetting = builder.Configuration.GetSection(nameof(ClientSetting)).Get<ClientSetting>();

builder.Services.AddSingleton<ClientSetting>(ctpSetting ?? new());

builder.Services.AddSingleton<ITradeClient, TradeClient>();

builder.Services.AddSerilog((services, loggerConfiguration) => loggerConfiguration
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console());

var host = builder.Build();

host.Run();
