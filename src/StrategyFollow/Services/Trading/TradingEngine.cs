using Microsoft.Extensions.Logging;
using StrategyFollow.Models;
using StrategyFollow.Services.Database;
using StrategyFollow.Services.Notifications;

namespace StrategyFollow.Services.Trading;

public class TradingEngine : IDisposable
{
    private readonly ILogger<TradingEngine> _logger;
    private readonly DatabaseService _dbService;
    private readonly Ctp.CtpService _ctpService;
    private readonly Api.StrategyApiService _apiService;
    private readonly FeishuNotificationService _feishuService;
    private readonly PositionSizeCalculator _positionSizeCalculator;

    private bool _isMonitoring;
    private readonly Dictionary<string, StrategyItem> _monitoredItems = new();
    private readonly Dictionary<string, Position> _openPositions = new();

    public event EventHandler<PositionOpenedEventArgs>? OnPositionOpened;
    public event EventHandler<PositionClosedEventArgs>? OnPositionClosed;
    public event EventHandler<string>? OnLogMessage;
    public event EventHandler<TriggeredEventArgs>? OnSignalTriggered;

    public bool IsMonitoring => _isMonitoring;

    public TradingEngine(
        ILogger<TradingEngine> logger,
        DatabaseService dbService,
        Ctp.CtpService ctpService,
        Api.StrategyApiService apiService,
        FeishuNotificationService feishuService,
        PositionSizeCalculator positionSizeCalculator)
    {
        _logger = logger;
        _dbService = dbService;
        _ctpService = ctpService;
        _apiService = apiService;
        _feishuService = feishuService;
        _positionSizeCalculator = positionSizeCalculator;

        _ctpService.OnMarketDataReceived += HandleMarketData;
    }

    public async Task InitializeAsync()
    {
        _logger.LogInformation("交易引擎初始化...");

        // 只加载未触发的监控品种
        var monitoredItems = await _dbService.GetActiveMonitoredItemsAsync();
        foreach (var item in monitoredItems)
        {
            _monitoredItems[item.ContractCode] = item;
        }

        var holdingPositions = await _dbService.GetPositionsAsync(PositionStatus.Holding);
        foreach (var pos in holdingPositions)
        {
            _openPositions[pos.InstrumentId] = pos;
        }

        _logger.LogInformation("交易引擎初始化完成，监控品种: {Count}", _monitoredItems.Count);
    }

    public async Task StartMonitoringAsync()
    {
        if (_isMonitoring)
        {
            _logger.LogWarning("交易引擎已在运行中");
            return;
        }

        _logger.LogInformation("启动交易引擎...");
        _isMonitoring = true;

        var instrumentIds = _monitoredItems.Values
            .Select(i => i.ContractCode)
            .Concat(_openPositions.Keys)
            .Distinct()
            .ToList();

        _ctpService.Subscribe(instrumentIds);
        
        await RefreshMonitoredItemsAsync();
        
        OnLogMessage?.Invoke(this, "交易引擎已启动");
        _logger.LogInformation("交易引擎已启动，订阅合约: {Count}", instrumentIds.Count);
    }

    public void StopMonitoring()
    {
        if (!_isMonitoring) return;

        _logger.LogInformation("停止交易引擎...");
        _isMonitoring = false;

        _ctpService.Unsubscribe(_monitoredItems.Values.Select(i => i.ContractCode));
        
        OnLogMessage?.Invoke(this, "交易引擎已停止");
        _logger.LogInformation("交易引擎已停止");
    }

    public async Task RefreshMonitoredItemsAsync()
    {
        var today = DateTime.Today;
        var strategies = await _dbService.GetStrategiesAsync(today);

        foreach (var strategy in strategies)
        {
            if (strategy.Items.Count == 0)
            {
                strategy.Items = await _dbService.GetStrategyItemsAsync(strategy.Id);
            }

            foreach (var item in strategy.Items)
            {
                if (!_monitoredItems.ContainsKey(item.ContractCode))
                {
                    _monitoredItems[item.ContractCode] = item;

                    var existingPosition = _openPositions.Values
                        .FirstOrDefault(p => p.StrategyItemId == item.Id && p.Status == PositionStatus.Monitoring);

                    if (existingPosition == null)
                    {
                        var position = new Position
                        {
                            StrategyItemId = item.Id,
                            StrategyId = strategy.Id,
                            OrderId = $"MON{DateTime.Now:yyyyMMddHHmmssfff}",
                            InstrumentId = item.ContractCode,
                            Direction = item.Direction == "做多" ? "买" : "卖",
                            OpenPrice = 0,
                            OpenQuantity = 0,
                            OpenDate = DateTime.Today,
                            OpenTime = DateTime.Now.TimeOfDay,
                            Status = PositionStatus.Monitoring
                        };

                        await _dbService.SavePositionAsync(position);
                        _logger.LogInformation("创建监控记录: {ContractCode} {Direction}", item.ContractCode, item.Direction);
                    }
                }
            }
        }
    }

    private async void HandleMarketData(object? sender, Ctp.MarketDataEventArgs e)
    {
        if (!_isMonitoring) return;

        try
        {
            await CheckEntryConditionsAsync(e);
            await CheckExitConditionsAsync(e);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "处理行情数据异常: {InstrumentId}", e.InstrumentId);
        }
    }

    private async Task CheckEntryConditionsAsync(Ctp.MarketDataEventArgs e)
    {
        if (!_monitoredItems.TryGetValue(e.InstrumentId, out var item))
            return;

        var price = e.LastPrice;
        if (price <= 0) return;

        var inRange = price >= item.EntryRangeMin && price <= item.EntryRangeMax;
        
        if (!inRange) return;

        // 检查是否已触发
        if (item.IsTriggered)
        {
            // 已触发，等待开仓
            var existingPosition = _openPositions.Values
                .FirstOrDefault(p => p.StrategyItemId == item.Id && p.Status == PositionStatus.Monitoring);

            if (existingPosition != null)
            {
                await OpenPositionAsync(existingPosition, price);
            }
            return;
        }

        // 触发信号：价格达到进场条件
        await _dbService.UpdateItemTriggerStatusAsync(item.Id, true, price);
        item.IsTriggered = true;
        item.CurrentPrice = price;
        item.TriggerTime = DateTime.Now;

        // 创建监控记录（待开仓）
        var position = new Position
        {
            StrategyItemId = item.Id,
            StrategyId = item.StrategyId,
            OrderId = $"MON{DateTime.Now:yyyyMMddHHmmssfff}",
            InstrumentId = item.ContractCode,
            Direction = item.Direction == "做多" ? "买" : "卖",
            OpenPrice = 0,
            OpenQuantity = 0,
            OpenDate = DateTime.Today,
            OpenTime = DateTime.Now.TimeOfDay,
            Status = PositionStatus.Monitoring
        };

        await _dbService.SavePositionAsync(position);

        OnSignalTriggered?.Invoke(this, new TriggeredEventArgs
        {
            StrategyItemId = item.Id,
            InstrumentId = item.ContractCode,
            Direction = item.Direction,
            CurrentPrice = price,
            EntryPrice = item.EntryRangeMin,
            TriggerTime = DateTime.Now
        });

        OnLogMessage?.Invoke(this, $"信号触发: {item.ContractCode} {item.Direction} 价格:{price}");
        _logger.LogInformation("信号触发: {ContractCode} {Direction} 价格:{Price}", item.ContractCode, item.Direction, price);
    }

    public async Task<Position> OpenPositionAsync(Position monitoringPosition, decimal price)
    {
        var item = _monitoredItems.Values.FirstOrDefault(i => i.Id == monitoringPosition.StrategyItemId);
        if (item == null)
        {
            throw new InvalidOperationException($"未找到策略品种: {monitoringPosition.StrategyItemId}");
        }

        // 使用策略自带的止损价格（如果没有则使用进场价的2%作为默认值）
        decimal stopLossPrice;
        if (item.StopLoss.HasValue && item.StopLoss.Value > 0)
        {
            stopLossPrice = item.StopLoss.Value;
        }
        else
        {
            stopLossPrice = price * (item.Direction == "做多" ? 0.98m : 1.02m);
        }

        // 使用以损定量计算开仓手数
        var lots = await _positionSizeCalculator.CalculateLotSizeAsync(item, price, stopLossPrice);

        var orderRequest = new Ctp.OrderRequest
        {
            InstrumentId = item.ContractCode,
            Direction = item.Direction == "做多" ? "买" : "卖",
            Volume = lots,
            OffsetFlag = "开"
        };

        var orderId = await _ctpService.SendOrderAsync(orderRequest);

        var position = new Position
        {
            StrategyItemId = monitoringPosition.StrategyItemId,
            StrategyId = monitoringPosition.StrategyId,
            OrderId = orderId,
            InstrumentId = item.ContractCode,
            Direction = item.Direction == "做多" ? "买" : "卖",
            OpenPrice = price,
            OpenQuantity = lots,
            OpenDate = DateTime.Today,
            OpenTime = DateTime.Now.TimeOfDay,
            Status = PositionStatus.Holding,
            StopLoss = stopLossPrice,
            Commission = CalculateCommission(price, lots)
        };

        var id = await _dbService.SavePositionAsync(position);
        position.Id = id;

        _openPositions[position.InstrumentId] = position;

        // 从监控列表移除
        _monitoredItems.Remove(item.ContractCode);

        // 更新策略品种状态为已开仓
        await _dbService.UpdateItemOpenedStatusAsync(item.Id, true);

        OnPositionOpened?.Invoke(this, new PositionOpenedEventArgs { Position = position });
        OnLogMessage?.Invoke(this, $"开仓: {position.InstrumentId} {position.Direction} {price} x{lots}手");
        
        _logger.LogInformation("开仓: {InstrumentId} {Direction} {Price} x{Lots}手", position.InstrumentId, position.Direction, price, lots);

        // 发送飞书通知
        await _feishuService.SendOpenedAsync(item.ContractCode, item.Direction, price, lots, stopLossPrice);
        
        return position;
    }

    public async Task ClosePositionAsync(Position position, string reason, decimal price)
    {
        var orderRequest = new Ctp.OrderRequest
        {
            InstrumentId = position.InstrumentId,
            Direction = position.Direction == "买" ? "卖" : "买",
            Volume = position.OpenQuantity,
            OffsetFlag = "平"
        };

        await _ctpService.SendOrderAsync(orderRequest);

        var closingProfit = CalculateProfit(position, price);
        
        position.Status = reason;
        position.ClosePrice = price;
        position.CloseDate = DateTime.Today;
        position.CloseTime = DateTime.Now.TimeOfDay;
        position.CloseReason = reason;
        position.FloatingProfit = closingProfit;
        position.Commission += CalculateCommission(price, position.OpenQuantity);

        await _dbService.UpdatePositionAsync(position);

        _openPositions.Remove(position.InstrumentId);

        OnPositionClosed?.Invoke(this, new PositionClosedEventArgs 
        { 
            Position = position, 
            Reason = reason, 
            Profit = closingProfit 
        });
        
        OnLogMessage?.Invoke(this, $"平仓: {position.InstrumentId} {reason} 盈亏: {closingProfit:F2}");
        
        _logger.LogInformation("平仓: {InstrumentId} {Reason} 盈亏: {Profit}", 
            position.InstrumentId, reason, closingProfit);
    }

    private async Task CheckExitConditionsAsync(Ctp.MarketDataEventArgs e)
    {
        if (!_openPositions.TryGetValue(e.InstrumentId, out var position))
            return;

        var item = _monitoredItems.Values.FirstOrDefault(i => i.Id == position.StrategyItemId);
        if (item == null)
        {
            var strategyItem = await _dbService.GetStrategyItemsAsync(position.StrategyItemId);
            if (strategyItem.Count > 0)
            {
                item = strategyItem[0];
            }
        }

        if (item == null) return;

        var price = e.LastPrice;
        var isLong = position.Direction == "买";

        position.FloatingProfit = CalculateProfit(position, price);
        await _dbService.UpdatePositionAsync(position);

        if (item.StopLoss.HasValue)
        {
            var hitStopLoss = isLong ? price <= item.StopLoss.Value : price >= item.StopLoss.Value;
            if (hitStopLoss)
            {
                await ClosePositionAsync(position, PositionStatus.ClosedByStopLoss, price);
                return;
            }
        }

        if (item.TakeProfit.HasValue)
        {
            var hitTakeProfit = isLong ? price >= item.TakeProfit.Value : price <= item.TakeProfit.Value;
            if (hitTakeProfit)
            {
                await ClosePositionAsync(position, PositionStatus.ClosedByTakeProfit, price);
            }
        }
    }

    private decimal CalculateProfit(Position position, decimal currentPrice)
    {
        var direction = position.Direction == "买" ? 1 : -1;
        var priceDiff = (currentPrice - position.OpenPrice) * direction;
        return priceDiff * position.OpenQuantity * 10;
    }

    private decimal CalculateCommission(decimal price, int volume)
    {
        return price * volume * 10 * 0.0001m;
    }

    public void Dispose()
    {
        _ctpService.OnMarketDataReceived -= HandleMarketData;
        StopMonitoring();
    }
}

public class PositionOpenedEventArgs : EventArgs
{
    public Position Position { get; set; } = null!;
}

public class PositionClosedEventArgs : EventArgs
{
    public Position Position { get; set; } = null!;
    public string Reason { get; set; } = string.Empty;
    public decimal Profit { get; set; }
}

public class TriggeredEventArgs : EventArgs
{
    public int StrategyItemId { get; set; }
    public string InstrumentId { get; set; } = string.Empty;
    public string Direction { get; set; } = string.Empty;
    public decimal CurrentPrice { get; set; }
    public decimal EntryPrice { get; set; }
    public DateTime TriggerTime { get; set; }
}
