using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 投资者品种RCAMS保证金
/// </summary>
public class InvestorProdRCAMSMarginField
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
    /// 组合产品代码
    /// </summary>
    public string CombProductId { get; set; } = string.Empty;
    /// <summary>
    /// 投套标志
    /// </summary>
    public HedgeFlagType HedgeFlag { get; set; }
    /// <summary>
    /// 产品群代码
    /// </summary>
    public string ProductGroupId { get; set; } = string.Empty;
    /// <summary>
    /// 品种组合前风险
    /// </summary>
    public double RiskBeforeDiscount { get; set; }
    /// <summary>
    /// 合约对冲风险
    /// </summary>
    public double IntraInstrRisk { get; set; }
    /// <summary>
    /// 品种买持仓风险
    /// </summary>
    public double BPosRisk { get; set; }
    /// <summary>
    /// 品种卖持仓风险
    /// </summary>
    public double SPosRisk { get; set; }
    /// <summary>
    /// 品种内对冲风险
    /// </summary>
    public double IntraProdRisk { get; set; }
    /// <summary>
    /// 品种净持仓风险
    /// </summary>
    public double NetRisk { get; set; }
    /// <summary>
    /// 品种间对冲风险
    /// </summary>
    public double InterProdRisk { get; set; }
    /// <summary>
    /// 空头期权风险调整
    /// </summary>
    public double ShortOptRiskAdj { get; set; }
    /// <summary>
    /// 空头期权权利金
    /// </summary>
    public double OptionRoyalty { get; set; }
    /// <summary>
    /// 大边组合平仓冻结保证金
    /// </summary>
    public double MMSACloseFrozenMargin { get; set; }
    /// <summary>
    /// 策略组合平仓/行权冻结保证金
    /// </summary>
    public double CloseCombFrozenMargin { get; set; }
    /// <summary>
    /// 平仓/行权冻结保证金
    /// </summary>
    public double CloseFrozenMargin { get; set; }
    /// <summary>
    /// 大边组合开仓冻结保证金
    /// </summary>
    public double MMSAOpenFrozenMargin { get; set; }
    /// <summary>
    /// 交割月期货开仓冻结保证金
    /// </summary>
    public double DeliveryOpenFrozenMargin { get; set; }
    /// <summary>
    /// 开仓冻结保证金
    /// </summary>
    public double OpenFrozenMargin { get; set; }
    /// <summary>
    /// 投资者冻结保证金
    /// </summary>
    public double UseFrozenMargin { get; set; }
    /// <summary>
    /// 大边组合交易所持仓保证金
    /// </summary>
    public double MMSAExchMargin { get; set; }
    /// <summary>
    /// 交割月期货交易所持仓保证金
    /// </summary>
    public double DeliveryExchMargin { get; set; }
    /// <summary>
    /// 策略组合交易所保证金
    /// </summary>
    public double CombExchMargin { get; set; }
    /// <summary>
    /// 交易所持仓保证金
    /// </summary>
    public double ExchMargin { get; set; }
    /// <summary>
    /// 投资者持仓保证金
    /// </summary>
    public double UseMargin { get; set; }

    /// <summary>
    /// 默认构造函数
    /// </summary>
    public InvestorProdRCAMSMarginField() { }
    /// <summary>
    /// 结构体转换构造函数
    /// </summary>
    /// <param name="field">CThostFtdcInvestorProdRCAMSMarginField结构体</param>
    public InvestorProdRCAMSMarginField(CThostFtdcInvestorProdRCAMSMarginField field)
    {
        ExchangeId = field.ExchangeId;
        BrokerId = field.BrokerId;
        InvestorId = field.InvestorId;
        CombProductId = field.CombProductId;
        HedgeFlag = field.HedgeFlag;
        ProductGroupId = field.ProductGroupId;
        RiskBeforeDiscount = field.RiskBeforeDiscount;
        IntraInstrRisk = field.IntraInstrRisk;
        BPosRisk = field.BPosRisk;
        SPosRisk = field.SPosRisk;
        IntraProdRisk = field.IntraProdRisk;
        NetRisk = field.NetRisk;
        InterProdRisk = field.InterProdRisk;
        ShortOptRiskAdj = field.ShortOptRiskAdj;
        OptionRoyalty = field.OptionRoyalty;
        MMSACloseFrozenMargin = field.MMSACloseFrozenMargin;
        CloseCombFrozenMargin = field.CloseCombFrozenMargin;
        CloseFrozenMargin = field.CloseFrozenMargin;
        MMSAOpenFrozenMargin = field.MMSAOpenFrozenMargin;
        DeliveryOpenFrozenMargin = field.DeliveryOpenFrozenMargin;
        OpenFrozenMargin = field.OpenFrozenMargin;
        UseFrozenMargin = field.UseFrozenMargin;
        MMSAExchMargin = field.MMSAExchMargin;
        DeliveryExchMargin = field.DeliveryExchMargin;
        CombExchMargin = field.CombExchMargin;
        ExchMargin = field.ExchMargin;
        UseMargin = field.UseMargin;
    }
}