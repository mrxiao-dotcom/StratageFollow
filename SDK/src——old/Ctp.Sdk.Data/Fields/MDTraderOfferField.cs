using Ctp.Sdk.Data.Enums;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 交易所行情报盘机
/// </summary>
public class MDTraderOfferField
{
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 交易所交易员代码
    /// </summary>
    public string TraderId { get; set; } = string.Empty;
    /// <summary>
    /// 会员代码
    /// </summary>
    public string ParticipantId { get; set; } = string.Empty;
    /// <summary>
    /// 密码
    /// </summary>
    public string Password { get; set; } = string.Empty;
    /// <summary>
    /// 安装编号
    /// </summary>
    public int InstallId { get; set; }
    /// <summary>
    /// 本地报单编号
    /// </summary>
    public string OrderLocalId { get; set; } = string.Empty;
    /// <summary>
    /// 交易所交易员连接状态
    /// </summary>
    public TraderConnectStatusType TraderConnectStatus { get; set; }
    /// <summary>
    /// 发出连接请求的日期
    /// </summary>
    public string ConnectRequestDate { get; set; } = string.Empty;
    /// <summary>
    /// 发出连接请求的时间
    /// </summary>
    public string ConnectRequestTime { get; set; } = string.Empty;
    /// <summary>
    /// 上次报告日期
    /// </summary>
    public string LastReportDate { get; set; } = string.Empty;
    /// <summary>
    /// 上次报告时间
    /// </summary>
    public string LastReportTime { get; set; } = string.Empty;
    /// <summary>
    /// 完成连接日期
    /// </summary>
    public string ConnectDate { get; set; } = string.Empty;
    /// <summary>
    /// 完成连接时间
    /// </summary>
    public string ConnectTime { get; set; } = string.Empty;
    /// <summary>
    /// 启动日期
    /// </summary>
    public string StartDate { get; set; } = string.Empty;
    /// <summary>
    /// 启动时间
    /// </summary>
    public string StartTime { get; set; } = string.Empty;
    /// <summary>
    /// 交易日
    /// </summary>
    public string TradingDay { get; set; } = string.Empty;
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 本席位最大成交编号
    /// </summary>
    public string MaxTradeId { get; set; } = string.Empty;
    /// <summary>
    /// 本席位最大报单备拷
    /// </summary>
    public string MaxOrderMessageReference { get; set; } = string.Empty;
}
