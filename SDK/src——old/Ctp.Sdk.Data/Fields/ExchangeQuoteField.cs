using Ctp.Sdk.Data.Enums;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 交易所报价信息
/// </summary>
public class ExchangeQuoteField
{
    /// <summary>
    /// 卖价格
    /// </summary>
    public double AskPrice { get; set; }
    /// <summary>
    /// 买价格
    /// </summary>
    public double BidPrice { get; set; }
    /// <summary>
    /// 卖数量
    /// </summary>
    public int AskVolume { get; set; }
    /// <summary>
    /// 买数量
    /// </summary>
    public int BidVolume { get; set; }
    /// <summary>
    /// 请求编号
    /// </summary>
    public int RequestId { get; set; }
    /// <summary>
    /// 业务单元
    /// </summary>
    public string BusinessUnit { get; set; } = string.Empty;
    /// <summary>
    /// 卖开平标志
    /// </summary>
    public OffsetFlagType AskOffsetFlag { get; set; }
    /// <summary>
    /// 买开平标志
    /// </summary>
    public OffsetFlagType BidOffsetFlag { get; set; }
    /// <summary>
    /// 卖投机套保标志
    /// </summary>
    public HedgeFlagType AskHedgeFlag { get; set; }
    /// <summary>
    /// 买投机套保标志
    /// </summary>
    public HedgeFlagType BidHedgeFlag { get; set; }
    /// <summary>
    /// 本地报价编号
    /// </summary>
    public string QuoteLocalId { get; set; } = string.Empty;
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 会员代码
    /// </summary>
    public string ParticipantId { get; set; } = string.Empty;
    /// <summary>
    /// 客户代码
    /// </summary>
    public string ClientId { get; set; } = string.Empty;
    /// <summary>
    /// 交易所交易员代码
    /// </summary>
    public string TraderId { get; set; } = string.Empty;
    /// <summary>
    /// 安装编号
    /// </summary>
    public int InstallId { get; set; }
    /// <summary>
    /// 报价提示序号
    /// </summary>
    public int NotifySequence { get; set; }
    /// <summary>
    /// 报价提交状态
    /// </summary>
    public OrderSubmitStatusType OrderSubmitStatus { get; set; }
    /// <summary>
    /// 交易日
    /// </summary>
    public string TradingDay { get; set; } = string.Empty;
    /// <summary>
    /// 结算编号
    /// </summary>
    public int SettlementId { get; set; }
    /// <summary>
    /// 报价编号
    /// </summary>
    public string QuoteSysId { get; set; } = string.Empty;
    /// <summary>
    /// 报单日期
    /// </summary>
    public string InsertDate { get; set; } = string.Empty;
    /// <summary>
    /// 插入时间
    /// </summary>
    public string InsertTime { get; set; } = string.Empty;
    /// <summary>
    /// 撤销时间
    /// </summary>
    public string CancelTime { get; set; } = string.Empty;
    /// <summary>
    /// 报价状态
    /// </summary>
    public OrderStatusType QuoteStatus { get; set; }
    /// <summary>
    /// 结算会员编号
    /// </summary>
    public string ClearingPartId { get; set; } = string.Empty;
    /// <summary>
    /// 序号
    /// </summary>
    public int SequenceNo { get; set; }
    /// <summary>
    /// 卖方报单编号
    /// </summary>
    public string AskOrderSysId { get; set; } = string.Empty;
    /// <summary>
    /// 买方报单编号
    /// </summary>
    public string BidOrderSysId { get; set; } = string.Empty;
    /// <summary>
    /// 应价编号
    /// </summary>
    public string ForQuoteSysId { get; set; } = string.Empty;
    /// <summary>
    /// 营业部编号
    /// </summary>
    public string BranchId { get; set; } = string.Empty;
    /// <summary>
    /// Mac地址
    /// </summary>
    public string MacAddress { get; set; } = string.Empty;
    /// <summary>
    /// 合约在交易所的代码
    /// </summary>
    public string ExchangeInstId { get; set; } = string.Empty;
    /// <summary>
    /// IP地址
    /// </summary>
    public string IPAddress { get; set; } = string.Empty;
}
