using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///市场行情
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcMarketDataField
{
    ///<summary>
    ///交易日
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string TradingDay;
    /// <summary>
    /// 保留的无效字段(合约代码)
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 31)]
    public string Reserve1;    //6.5.1以上
    ///<summary>
    ///交易所代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string ExchangeId;
    /// <summary>
    /// 保留的无效字段(合约在交易所的代码)
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 31)]
    public string Reserve2;    //6.5.1以上
    ///<summary>
    ///最新价
    ///</summary>
    public double LastPrice;
    ///<summary>
    ///上次结算价
    ///</summary>
    public double PreSettlementPrice;
    ///<summary>
    ///昨收盘
    ///</summary>
    public double PreClosePrice;
    ///<summary>
    ///昨持仓量
    ///</summary>
    public double PreOpenInterest;
    ///<summary>
    ///今开盘
    ///</summary>
    public double OpenPrice;
    ///<summary>
    ///最高价
    ///</summary>
    public double HighestPrice;
    ///<summary>
    ///最低价
    ///</summary>
    public double LowestPrice;
    ///<summary>
    ///数量
    ///</summary>
    public int Volume;
    ///<summary>
    ///成交金额
    ///</summary>
    public double Turnover;
    ///<summary>
    ///持仓量
    ///</summary>
    public double OpenInterest;
    ///<summary>
    ///今收盘
    ///</summary>
    public double ClosePrice;
    ///<summary>
    ///本次结算价
    ///</summary>
    public double SettlementPrice;
    ///<summary>
    ///涨停板价
    ///</summary>
    public double UpperLimitPrice;
    ///<summary>
    ///跌停板价
    ///</summary>
    public double LowerLimitPrice;
    ///<summary>
    ///昨虚实度
    ///</summary>
    public double PreDelta;
    ///<summary>
    ///今虚实度
    ///</summary>
    public double CurrDelta;
    ///<summary>
    ///最后修改时间
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string UpdateTime;
    ///<summary>
    ///最后修改毫秒
    ///</summary>
    public int UpdateMillisec;
    ///<summary>
    ///业务日期
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string ActionDay;
    ///<summary>
    ///合约代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string InstrumentId;
    ///<summary>
    ///合约在交易所的代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string ExchangeInstId;
}
