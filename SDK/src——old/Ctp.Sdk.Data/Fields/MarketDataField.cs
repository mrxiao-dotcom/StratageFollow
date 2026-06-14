namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 市场行情
/// </summary>
public class MarketDataField
{
    /// <summary>
    /// 交易日
    /// </summary>
    public string TradingDay { get; set; } = string.Empty;
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 最新价
    /// </summary>
    public double LastPrice { get; set; }
    /// <summary>
    /// 上次结算价
    /// </summary>
    public double PreSettlementPrice { get; set; }
    /// <summary>
    /// 昨收盘
    /// </summary>
    public double PreClosePrice { get; set; }
    /// <summary>
    /// 昨持仓量
    /// </summary>
    public double PreOpenInterest { get; set; }
    /// <summary>
    /// 今开盘
    /// </summary>
    public double OpenPrice { get; set; }
    /// <summary>
    /// 最高价
    /// </summary>
    public double HighestPrice { get; set; }
    /// <summary>
    /// 最低价
    /// </summary>
    public double LowestPrice { get; set; }
    /// <summary>
    /// 数量
    /// </summary>
    public int Volume { get; set; }
    /// <summary>
    /// 成交金额
    /// </summary>
    public double Turnover { get; set; }
    /// <summary>
    /// 持仓量
    /// </summary>
    public double OpenInterest { get; set; }
    /// <summary>
    /// 今收盘
    /// </summary>
    public double ClosePrice { get; set; }
    /// <summary>
    /// 本次结算价
    /// </summary>
    public double SettlementPrice { get; set; }
    /// <summary>
    /// 涨停板价
    /// </summary>
    public double UpperLimitPrice { get; set; }
    /// <summary>
    /// 跌停板价
    /// </summary>
    public double LowerLimitPrice { get; set; }
    /// <summary>
    /// 昨虚实度
    /// </summary>
    public double PreDelta { get; set; }
    /// <summary>
    /// 今虚实度
    /// </summary>
    public double CurrDelta { get; set; }
    /// <summary>
    /// 最后修改时间
    /// </summary>
    public string UpdateTime { get; set; } = string.Empty;
    /// <summary>
    /// 最后修改毫秒
    /// </summary>
    public int UpdateMillisec { get; set; }
    /// <summary>
    /// 业务日期
    /// </summary>
    public string ActionDay { get; set; } = string.Empty;
    /// <summary>
    /// 合约代码
    /// </summary>
    public string InstrumentId { get; set; } = string.Empty;
    /// <summary>
    /// 合约在交易所的代码
    /// </summary>
    public string ExchangeInstId { get; set; } = string.Empty;
}
