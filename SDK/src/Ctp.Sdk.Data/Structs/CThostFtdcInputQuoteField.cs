using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///输入的报价
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcInputQuoteField
{
    ///<summary>
    ///经纪公司代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string BrokerId;
    ///<summary>
    ///投资者代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 13)]
    public string InvestorId;
    /// <summary>
    /// 保留的无效字段(合约代码)
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 31)]
    public string Reserve1;    //6.5.1以上
    ///<summary>
    ///报价引用
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 13)]
    public string QuoteRef;
    ///<summary>
    ///用户代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)]
    public string UserId;
    ///<summary>
    ///卖价格
    ///</summary>
    public double AskPrice;
    ///<summary>
    ///买价格
    ///</summary>
    public double BidPrice;
    ///<summary>
    ///卖数量
    ///</summary>
    public int AskVolume;
    ///<summary>
    ///买数量
    ///</summary>
    public int BidVolume;
    ///<summary>
    ///请求编号
    ///</summary>
    public int RequestId;
    ///<summary>
    ///业务单元
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 21)]
    public string BusinessUnit;
    ///<summary>
    ///卖开平标志
    ///</summary>
    public HedgeFlagType AskOffsetFlag;
    ///<summary>
    ///买开平标志
    ///</summary>
    public HedgeFlagType BidOffsetFlag;
    ///<summary>
    ///卖投机套保标志
    ///</summary>
    public HedgeFlagType AskHedgeFlag;
    ///<summary>
    ///买投机套保标志
    ///</summary>
    public HedgeFlagType BidHedgeFlag;
    ///<summary>
    ///衍生卖报单引用
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 13)]
    public string AskOrderRef;
    ///<summary>
    ///衍生买报单引用
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 13)]
    public string BidOrderRef;
    ///<summary>
    ///应价编号
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 21)]
    public string ForQuoteSysId;
    ///<summary>
    ///交易所代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string ExchangeId;
    ///<summary>
    ///投资单元代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 17)]
    public string InvestUnitId;
    ///<summary>
    ///交易编码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string ClientId;
    /// <summary>
    /// 保留的无效字段(IP地址)
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)]
    public string Reserve2;    //6.5.1以上
    ///<summary>
    ///Mac地址
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 21)]
    public string MacAddress;
    ///<summary>
    ///合约代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string InstrumentId;
    ///<summary>
    ///IP地址
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 33)]
    public string IPAddress;
    /// <summary>
    /// 被顶单编号
    /// </summary>
	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 21)]
    public string ReplaceSysId;
    /// <summary>
    /// 有效期类型
    /// </summary>
	public TimeConditionType TimeCondition;
    /// <summary>
    /// 报单回显字段
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 13)]
    public string OrderMemo;
    /// <summary>
    /// session上请求计数 api自动维护
    /// </summary>
    public int SessionReqSeq;
}
