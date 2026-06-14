using Microsoft.Extensions.Logging;

namespace StrategyFollow.Services.Trading;

public class PositionMonitor : IDisposable
{
    private readonly ILogger<PositionMonitor> _logger;
    private readonly Database.DatabaseService _dbService;
    private readonly Ctp.CtpService _ctpService;
    
    private bool _isRunning;
    private readonly Dictionary<string, Models.Position> _monitoredPositions = new();

    public event EventHandler<Models.Position>? OnPositionUpdated;
    public event EventHandler<Models.Position>? OnPositionClosed;

    public PositionMonitor(
        ILogger<PositionMonitor> logger,
        Database.DatabaseService dbService,
        Ctp.CtpService ctpService)
    {
        _logger = logger;
        _dbService = dbService;
        _ctpService = ctpService;

        _ctpService.OnMarketDataReceived += HandleMarketData;
    }

    public void Start()
    {
        if (_isRunning) return;
        
        _isRunning = true;
        _logger.LogInformation("持仓监控已启动");
    }

    public void Stop()
    {
        _isRunning = false;
        _logger.LogInformation("持仓监控已停止");
    }

    public async Task LoadPositionsAsync()
    {
        var positions = await _dbService.GetPositionsAsync("持仓中");
        foreach (var pos in positions)
        {
            _monitoredPositions[pos.InstrumentId] = pos;
        }
        
        _logger.LogInformation("加载持仓数量: {Count}", _monitoredPositions.Count);
    }

    public void AddMonitor(Models.Position position)
    {
        _monitoredPositions[position.InstrumentId] = position;
        _ctpService.Subscribe(new[] { position.InstrumentId });
    }

    public void RemoveMonitor(string instrumentId)
    {
        if (_monitoredPositions.Remove(instrumentId))
        {
            _ctpService.Unsubscribe(new[] { instrumentId });
        }
    }

    private async void HandleMarketData(object? sender, Ctp.MarketDataEventArgs e)
    {
        if (!_isRunning) return;
        
        if (!_monitoredPositions.TryGetValue(e.InstrumentId, out var position))
            return;

        try
        {
            position.FloatingProfit = CalculateFloatingProfit(position, e.LastPrice);
            OnPositionUpdated?.Invoke(this, position);

            await CheckExitConditions(position, e.LastPrice);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "处理持仓监控数据异常");
        }
    }

    private decimal CalculateFloatingProfit(Models.Position position, decimal currentPrice)
    {
        var direction = position.Direction == "买" ? 1 : -1;
        return (currentPrice - position.OpenPrice) * direction * position.OpenQuantity * 10;
    }

    private Task CheckExitConditions(Models.Position position, decimal currentPrice)
    {
        var isLong = position.Direction == "买";
        
        return Task.CompletedTask;
    }

    public void Dispose()
    {
        _ctpService.OnMarketDataReceived -= HandleMarketData;
        _monitoredPositions.Clear();
    }
}
