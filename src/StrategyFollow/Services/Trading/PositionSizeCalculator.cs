using Microsoft.Extensions.Logging;
using StrategyFollow.Models;
using StrategyFollow.Services.Database;

namespace StrategyFollow.Services.Trading;

public class PositionSizeCalculator
{
    private readonly ILogger<PositionSizeCalculator> _logger;
    private readonly DatabaseService _dbService;
    private readonly Config.ConfigService _configService;

    public PositionSizeCalculator(
        ILogger<PositionSizeCalculator> logger,
        DatabaseService dbService,
        Config.ConfigService configService)
    {
        _logger = logger;
        _dbService = dbService;
        _configService = configService;
    }

    /// <summary>
    /// 根据以损定量计算开仓手数
    /// 公式: 手数 = 风险金额 / (止损距离 * 每点价值)
    /// </summary>
    /// <param name="item">策略品种</param>
    /// <param name="entryPrice">进场价格</param>
    /// <param name="stopLossPrice">止损价格</param>
    /// <returns>开仓手数</returns>
    public async Task<int> CalculateLotSizeAsync(StrategyItem item, decimal entryPrice, decimal stopLossPrice)
    {
        var riskAmount = await _configService.GetRiskAmountPerTradeAsync();
        return CalculateLotSize(item, entryPrice, stopLossPrice, riskAmount);
    }

    public int CalculateLotSize(StrategyItem item, decimal entryPrice, decimal stopLossPrice, decimal riskAmount)
    {
        if (entryPrice <= 0 || stopLossPrice <= 0 || riskAmount <= 0)
        {
            _logger.LogWarning("参数无效，使用默认手数1: entry={Entry}, stop={Stop}, risk={Risk}", 
                entryPrice, stopLossPrice, riskAmount);
            return 1;
        }

        // 计算止损距离（绝对值）
        var stopLossDistance = Math.Abs(entryPrice - stopLossPrice);
        
        if (stopLossDistance <= 0)
        {
            _logger.LogWarning("止损距离为0，使用默认手数1");
            return 1;
        }

        // 每点价值（期货通常是合约乘数 * 最小变动价位）
        // 这里简化为 price * 10，实际情况需要根据不同品种的合约乘数计算
        var pointValue = entryPrice * 10; // 默认按10倍计算
        
        // 计算理论手数
        var theoreticalLots = riskAmount / (stopLossDistance * pointValue);
        
        // 取整（向下取整，最少1手）
        var lots = Math.Max(1, (int)Math.Floor(theoreticalLots));
        
        _logger.LogInformation("以损定量计算: 风险金额={Risk}, 止损距离={Distance}, 每点价值={PointValue}, 计算手数={Lots}",
            riskAmount, stopLossDistance, pointValue, lots);
        
        return lots;
    }
}
