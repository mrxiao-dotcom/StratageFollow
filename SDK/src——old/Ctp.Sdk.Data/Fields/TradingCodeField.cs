using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 交易编码
/// </summary>
public class TradingCodeField
{
    /// <summary>
    /// 投资者代码
    /// </summary>
    public string InvestorId { get; set; } = string.Empty;
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 客户代码
    /// </summary>
    public string ClientId { get; set; } = string.Empty;
    /// <summary>
    /// 是否活跃
    /// </summary>
    public int IsActive { get; set; }
    /// <summary>
    /// 交易编码类型
    /// </summary>
    public ClientIdTypeType ClientIdType { get; set; }
    /// <summary>
    /// 营业部编号
    /// </summary>
    public string BranchId { get; set; } = string.Empty;
    /// <summary>
    /// 业务类型
    /// </summary>
    public BizTypeType BizType { get; set; }
    /// <summary>
    /// 投资单元代码
    /// </summary>
    public string InvestUnitId { get; set; } = string.Empty;

    /// <summary>
    /// 构造函数
    /// </summary>
    public TradingCodeField() { }

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="tradingCode"></param>
    public TradingCodeField(CThostFtdcTradingCodeField tradingCode)
    {
        InvestorId = tradingCode.InvestorId;
        BrokerId = tradingCode.BrokerId;
        ExchangeId = tradingCode.ExchangeId;
        ClientId = tradingCode.ClientId;
        IsActive = tradingCode.IsActive;
        ClientIdType = tradingCode.ClientIdType;
        BranchId = tradingCode.BranchId;
        BizType = tradingCode.BizType;
        InvestUnitId = tradingCode.InvestUnitId;
    }
}
