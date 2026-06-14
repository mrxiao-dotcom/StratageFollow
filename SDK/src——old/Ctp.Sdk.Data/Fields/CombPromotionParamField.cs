using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 组合优惠比例
/// </summary>
public class CombPromotionParamField
{
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 合约代码
    /// </summary>
    public string InstrumentId { get; set; } = string.Empty;
    /// <summary>
    /// 投机套保标志
    /// </summary>
    public string CombHedgeFlag { get; set; } = string.Empty;
    /// <summary>
    /// 期权组合保证金比例
    /// </summary>
    public double Xparameter { get; set; }

    /// <summary>
    /// 构造函数
    /// </summary>
    public CombPromotionParamField() { }

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="combPromotionParam"></param>
    public CombPromotionParamField(CThostFtdcCombPromotionParamField combPromotionParam)
    {
        ExchangeId = combPromotionParam.ExchangeId;
        InstrumentId = combPromotionParam.InstrumentId;
        CombHedgeFlag = combPromotionParam.CombHedgeFlag;
        Xparameter = combPromotionParam.Xparameter;
    }
}
