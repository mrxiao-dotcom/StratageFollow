using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 投资者产品RULE保证金
/// </summary>
public class InvestorProdRULEMarginField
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
    /// 品种代码
    /// </summary>
    public string ProdFamilyCode { get; set; } = string.Empty;
    /// <summary>
    /// 合约类型
    /// </summary>
    public InstrumentClassType InstrumentClass { get; set; }
    /// <summary>
    /// 商品群号
    /// </summary>
    public int CommodityGroupId { get; set; }
    /// <summary>
    /// 买标准持仓
    /// </summary>
    public double BStdPosition { get; set; }
    /// <summary>
    /// 卖标准持仓
    /// </summary>
    public double SStdPosition { get; set; }
    /// <summary>
    /// 买标准开仓冻结
    /// </summary>
    public double BStdOpenFrozen { get; set; }
    /// <summary>
    /// 卖标准开仓冻结
    /// </summary>
    public double SStdOpenFrozen { get; set; }
    /// <summary>
    /// 买标准平仓冻结
    /// </summary>
    public double BStdCloseFrozen { get; set; }
    /// <summary>
    /// 卖标准平仓冻结
    /// </summary>
    public double SStdCloseFrozen { get; set; }
    /// <summary>
    /// 品种内对锁标准持仓
    /// </summary>
    public double IntraProdStdPosition { get; set; }
    /// <summary>
    /// 品种内单腿标准持仓
    /// </summary>
    public double NetStdPosition { get; set; }
    /// <summary>
    /// 品种间对锁标准持仓
    /// </summary>
    public double InterProdStdPosition { get; set; }
    /// <summary>
    /// 单腿标准持仓
    /// </summary>
    public double SingleStdPosition { get; set; }
    /// <summary>
    /// 品种内对锁保证金
    /// </summary>
    public double IntraProdMargin { get; set; }
    /// <summary>
    /// 品种间对锁保证金
    /// </summary>
    public double InterProdMargin { get; set; }
    /// <summary>
    /// 跨品种单腿保证金
    /// </summary>
    public double SingleMargin { get; set; }
    /// <summary>
    /// 非组合合约保证金
    /// </summary>
    public double NonCombMargin { get; set; }
    /// <summary>
    /// 附加保证金
    /// </summary>
    public double AddOnMargin { get; set; }
    /// <summary>
    /// 交易所保证金
    /// </summary>
    public double ExchMargin { get; set; }
    /// <summary>
    /// 附加冻结保证金
    /// </summary>
    public double AddOnFrozenMargin { get; set; }
    /// <summary>
    /// 开仓冻结保证金
    /// </summary>
    public double OpenFrozenMargin { get; set; }
    /// <summary>
    /// 平仓冻结保证金
    /// </summary>
    public double CloseFrozenMargin { get; set; }
    /// <summary>
    /// 品种保证金
    /// </summary>
    public double Margin { get; set; }
    /// <summary>
    /// 冻结保证金
    /// </summary>
    public double FrozenMargin { get; set; }

    /// <summary>
    /// 默认构造函数
    /// </summary>
    public InvestorProdRULEMarginField() { }
    /// <summary>
    /// 结构体转换构造函数
    /// </summary>
    /// <param name="field">CThostFtdcInvestorProdRULEMarginField结构体</param>
    public InvestorProdRULEMarginField(CThostFtdcInvestorProdRULEMarginField field)
    {
        ExchangeId = field.ExchangeId;
        BrokerId = field.BrokerId;
        InvestorId = field.InvestorId;
        ProdFamilyCode = field.ProdFamilyCode;
        InstrumentClass = field.InstrumentClass;
        CommodityGroupId = field.CommodityGroupId;
        BStdPosition = field.BStdPosition;
        SStdPosition = field.SStdPosition;
        BStdOpenFrozen = field.BStdOpenFrozen;
        SStdOpenFrozen = field.SStdOpenFrozen;
        BStdCloseFrozen = field.BStdCloseFrozen;
        SStdCloseFrozen = field.SStdCloseFrozen;
        IntraProdStdPosition = field.IntraProdStdPosition;
        NetStdPosition = field.NetStdPosition;
        InterProdStdPosition = field.InterProdStdPosition;
        SingleStdPosition = field.SingleStdPosition;
        IntraProdMargin = field.IntraProdMargin;
        InterProdMargin = field.InterProdMargin;
        SingleMargin = field.SingleMargin;
        NonCombMargin = field.NonCombMargin;
        AddOnMargin = field.AddOnMargin;
        ExchMargin = field.ExchMargin;
        AddOnFrozenMargin = field.AddOnFrozenMargin;
        OpenFrozenMargin = field.OpenFrozenMargin;
        CloseFrozenMargin = field.CloseFrozenMargin;
        Margin = field.Margin;
        FrozenMargin = field.FrozenMargin;
    }
}