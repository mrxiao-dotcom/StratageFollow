using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// RCAMS策略组合持仓
/// </summary>
public class RCAMSInvestorCombPositionField
{
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 投资者代码
    /// </summary>
    public string InvestorId { get; set; } = string.Empty;
    /// <summary>
    /// 合约代码
    /// </summary>
    public string InstrumentId { get; set; } = string.Empty;
    /// <summary>
    /// 投套标志
    /// </summary>
    public HedgeFlagType HedgeFlag { get; set; }
    /// <summary>
    /// 持仓多空方向
    /// </summary>
    public PosiDirectionType PosiDirection { get; set; }
    /// <summary>
    /// 组合合约代码
    /// </summary>
    public string CombInstrumentId { get; set; } = string.Empty;
    /// <summary>
    /// 单腿编号
    /// </summary>
    public int LegId { get; set; }
    /// <summary>
    /// 交易所组合合约代码
    /// </summary>
    public string ExchangeInstId { get; set; } = string.Empty;
    /// <summary>
    /// 持仓量
    /// </summary>
    public int TotalAmt { get; set; }
    /// <summary>
    /// 交易所保证金
    /// </summary>
    public double ExchMargin { get; set; }
    /// <summary>
    /// 投资者保证金
    /// </summary>
    public double Margin { get; set; }

    /// <summary>
    /// 默认构造函数
    /// </summary>
    public RCAMSInvestorCombPositionField() { }
    /// <summary>
    /// 结构体转换构造函数
    /// </summary>
    /// <param name="field">CThostFtdcRCAMSInvestorCombPositionField结构体</param>
    public RCAMSInvestorCombPositionField(CThostFtdcRCAMSInvestorCombPositionField field)
    {
        ExchangeId = field.ExchangeId;
        BrokerId = field.BrokerId;
        InvestorId = field.InvestorId;
        InstrumentId = field.InstrumentId;
        HedgeFlag = field.HedgeFlag;
        PosiDirection = field.PosiDirection;
        CombInstrumentId = field.CombInstrumentId;
        LegId = field.LegId;
        ExchangeInstId = field.ExchangeInstId;
        TotalAmt = field.TotalAmt;
        ExchMargin = field.ExchMargin;
        Margin = field.Margin;
    }
}