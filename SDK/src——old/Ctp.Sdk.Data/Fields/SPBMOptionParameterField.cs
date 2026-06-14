using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// SPBM期权合约保证金参数
/// </summary>
public class SPBMOptionParameterField
{
    /// <summary>
    /// 交易日
    /// </summary>
    public string TradingDay { get; set; } = string.Empty;
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 合约代码
    /// </summary>
    public string InstrumentId { get; set; } = string.Empty;
    /// <summary>
    /// 品种代码
    /// </summary>
    public string ProdFamilyCode { get; set; } = string.Empty;
    /// <summary>
    /// 期货合约因子
    /// </summary>
    public int Cvf { get; set; }
    /// <summary>
    /// 期权冲抵价格
    /// </summary>
    public double DownPrice { get; set; }
    /// <summary>
    /// Delta值
    /// </summary>
    public double Delta { get; set; }
    /// <summary>
    /// 卖方期权风险转换最低值
    /// </summary>
    public double SlimiDelta { get; set; }
    /// <summary>
    /// 昨结算价
    /// </summary>
    public double PreSettlementPrice { get; set; }

    /// <summary>
    /// 构造函数
    /// </summary>
    public SPBMOptionParameterField() { }
    /// <summary>
    /// 构造函数
    /// </summary>
    public SPBMOptionParameterField(CThostFtdcSPBMOptionParameterField spbmOptionParameter)
    {
        TradingDay = spbmOptionParameter.TradingDay;
        ExchangeId = spbmOptionParameter.ExchangeId;
        InstrumentId = spbmOptionParameter.InstrumentId;
        ProdFamilyCode = spbmOptionParameter.ProdFamilyCode;
        Cvf = spbmOptionParameter.Cvf;
        DownPrice = spbmOptionParameter.DownPrice;
        Delta = spbmOptionParameter.Delta;
        SlimiDelta = spbmOptionParameter.SlimiDelta;
        PreSettlementPrice = spbmOptionParameter.PreSettlementPrice;
    }
}
