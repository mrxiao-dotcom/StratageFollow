using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 深度行情
/// </summary>
public class DepthMarketDataField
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
    /// 申买价一
    /// </summary>
    public double BidPrice1 { get; set; }
    /// <summary>
    /// 申买量一
    /// </summary>
    public int BidVolume1 { get; set; }
    /// <summary>
    /// 申卖价一
    /// </summary>
    public double AskPrice1 { get; set; }
    /// <summary>
    /// 申卖量一
    /// </summary>
    public int AskVolume1 { get; set; }
    /// <summary>
    /// 申买价二
    /// </summary>
    public double BidPrice2 { get; set; }
    /// <summary>
    /// 申买量二
    /// </summary>
    public int BidVolume2 { get; set; }
    /// <summary>
    /// 申卖价二
    /// </summary>
    public double AskPrice2 { get; set; }
    /// <summary>
    /// 申卖量二
    /// </summary>
    public int AskVolume2 { get; set; }
    /// <summary>
    /// 申买价三
    /// </summary>
    public double BidPrice3 { get; set; }
    /// <summary>
    /// 申买量三
    /// </summary>
    public int BidVolume3 { get; set; }
    /// <summary>
    /// 申卖价三
    /// </summary>
    public double AskPrice3 { get; set; }
    /// <summary>
    /// 申卖量三
    /// </summary>
    public int AskVolume3 { get; set; }
    /// <summary>
    /// 申买价四
    /// </summary>
    public double BidPrice4 { get; set; }
    /// <summary>
    /// 申买量四
    /// </summary>
    public int BidVolume4 { get; set; }
    /// <summary>
    /// 申卖价四
    /// </summary>
    public double AskPrice4 { get; set; }
    /// <summary>
    /// 申卖量四
    /// </summary>
    public int AskVolume4 { get; set; }
    /// <summary>
    /// 申买价五
    /// </summary>
    public double BidPrice5 { get; set; }
    /// <summary>
    /// 申买量五
    /// </summary>
    public int BidVolume5 { get; set; }
    /// <summary>
    /// 申卖价五
    /// </summary>
    public double AskPrice5 { get; set; }
    /// <summary>
    /// 申卖量五
    /// </summary>
    public int AskVolume5 { get; set; }
    /// <summary>
    /// 当日均价
    /// </summary>
    public double AveragePrice { get; set; }
    /// <summary>
    /// 业务日期
    /// </summary>
    public string ActionDay { get; set; } = string.Empty;
    /// <summary>
    /// 合约在交易所的代码
    /// </summary>
    public string InstrumentId { get; set; } = string.Empty;
    /// <summary>
    /// 合约在交易所的代码
    /// </summary>
    public string ExchangeInstId { get; set; } = string.Empty;

    /// <summary>
    /// 构造函数
    /// </summary>
    public DepthMarketDataField() { }

    /// <summary>
    /// 构造函数
    /// </summary>
    public DepthMarketDataField(TradeVersion tradeVersion, CThostFtdcDepthMarketDataField depthMarketData)
    {
        TradingDay = depthMarketData.TradingDay;
        ExchangeId = depthMarketData.ExchangeId;
        LastPrice = depthMarketData.LastPrice;
        PreSettlementPrice = depthMarketData.PreSettlementPrice;
        PreClosePrice = depthMarketData.PreClosePrice;
        PreOpenInterest = depthMarketData.PreOpenInterest;
        OpenPrice = depthMarketData.OpenPrice;
        HighestPrice = depthMarketData.HighestPrice;
        LowestPrice = depthMarketData.LowestPrice;
        Volume = depthMarketData.Volume;
        Turnover = depthMarketData.Turnover;
        OpenInterest = depthMarketData.OpenInterest;
        ClosePrice = depthMarketData.ClosePrice;
        SettlementPrice = depthMarketData.SettlementPrice;
        UpperLimitPrice = depthMarketData.UpperLimitPrice;
        LowerLimitPrice = depthMarketData.LowerLimitPrice;
        PreDelta = depthMarketData.PreDelta;
        CurrDelta = depthMarketData.CurrDelta;
        UpdateTime = depthMarketData.UpdateTime;
        UpdateMillisec = depthMarketData.UpdateMillisec;
        BidPrice1 = depthMarketData.BidPrice1;
        BidVolume1 = depthMarketData.BidVolume1;
        AskPrice1 = depthMarketData.AskPrice1;
        AskVolume1 = depthMarketData.AskVolume1;
        BidPrice2 = depthMarketData.BidPrice2;
        BidVolume2 = depthMarketData.BidVolume2;
        AskPrice2 = depthMarketData.AskPrice2;
        AskVolume2 = depthMarketData.AskVolume2;
        BidPrice3 = depthMarketData.BidPrice3;
        BidVolume3 = depthMarketData.BidVolume3;
        AskPrice3 = depthMarketData.AskPrice3;
        AskVolume3 = depthMarketData.AskVolume3;
        BidPrice4 = depthMarketData.BidPrice4;
        BidVolume4 = depthMarketData.BidVolume4;
        AskPrice4 = depthMarketData.AskPrice4;
        AskVolume4 = depthMarketData.AskVolume4;
        BidPrice5 = depthMarketData.BidPrice5;
        BidVolume5 = depthMarketData.BidVolume5;
        AskPrice5 = depthMarketData.AskPrice5;
        AskVolume5 = depthMarketData.AskVolume5;
        AveragePrice = depthMarketData.AveragePrice;
        ActionDay = depthMarketData.ActionDay;
        InstrumentId = tradeVersion.PropertySelected(depthMarketData.Reserve1, depthMarketData.InstrumentId);
        ExchangeInstId = tradeVersion.PropertySelected(depthMarketData.Reserve2, depthMarketData.ExchangeInstId);
    }
}
