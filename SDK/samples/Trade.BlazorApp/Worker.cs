using Ctp.Sdk.Data.Fields;
using Trade.Client.Core;

namespace Trade.BlazorApp;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly TraderStore _traderStore;

    public Worker(ILogger<Worker> logger, TraderStore traderStore)
    {
        _logger = logger;

        _traderStore = traderStore;
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("API°æ±¾£º{Version}", _traderStore.GetApiVersion());

        return Task.CompletedTask;
    }
}
