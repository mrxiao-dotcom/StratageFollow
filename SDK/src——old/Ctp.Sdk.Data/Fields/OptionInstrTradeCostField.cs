using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 期权交易成本
/// </summary>
public class OptionInstrTradeCostField
{
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 投资者代码
    /// </summary>
    public string InvestorId { get; set; } = string.Empty;
    /// <summary>
    /// 投机套保标志
    /// </summary>
    public HedgeFlagType HedgeFlag { get; set; }
    /// <summary>
    /// 期权合约保证金不变部分
    /// </summary>
    public double FixedMargin { get; set; }
    /// <summary>
    /// 期权合约最小保证金
    /// </summary>
    public double MiniMargin { get; set; }
    /// <summary>
    /// 期权合约权利金
    /// </summary>
    public double Royalty { get; set; }
    /// <summary>
    /// 交易所期权合约保证金不变部分
    /// </summary>
    public double ExchFixedMargin { get; set; }
    /// <summary>
    /// 交易所期权合约最小保证金
    /// </summary>
    public double ExchMiniMargin { get; set; }
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 投资单元代码
    /// </summary>
    public string InvestUnitId { get; set; } = string.Empty;
    /// <summary>
    /// 合约代码
    /// </summary>
    public string InstrumentId { get; set; } = string.Empty;

    /// <summary>
    /// 初始化期权交易成本的详细内容
    /// </summary>
    public OptionInstrTradeCostField()
    {
    }

    /// <summary>
    /// 从CTP结构体初始化期权交易成本的详细内容
    /// </summary>
    /// <param name="tradeVersion">交易版本</param>
    /// <param name="field">CTP结构体</param>
    public OptionInstrTradeCostField(TradeVersion tradeVersion, CThostFtdcOptionInstrTradeCostField field)
    {
        BrokerId = field.BrokerId;
        InvestorId = field.InvestorId;
        HedgeFlag = field.HedgeFlag;
        FixedMargin = field.FixedMargin;
        MiniMargin = field.MiniMargin;
        Royalty = field.Royalty;
        ExchFixedMargin = field.ExchFixedMargin;
        ExchMiniMargin = field.ExchMiniMargin;
        ExchangeId = field.ExchangeId;
        InvestUnitId = field.InvestUnitId;
        InstrumentId = tradeVersion.PropertySelected(field.Reserve1, field.InstrumentId);
    }
}
