using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// SPMM合约参数
/// </summary>
public class SPMMInstParamField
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
    /// SPMM合约保证金算法
    /// </summary>
    public InstMarginCalIDType InstMarginCalId { get; set; }
    /// <summary>
    /// 商品组代码
    /// </summary>
    public string CommodityId { get; set; } = string.Empty;
    /// <summary>
    /// 商品群代码
    /// </summary>
    public string CommodityGroupId { get; set; } = string.Empty;

    /// <summary>
    /// 默认构造函数
    /// </summary>
    public SPMMInstParamField() { }
    /// <summary>
    /// 结构体转换构造函数
    /// </summary>
    /// <param name="field">CThostFtdcSPMMInstParamField结构体</param>
    public SPMMInstParamField(CThostFtdcSPMMInstParamField field)
    {
        ExchangeId = field.ExchangeId;
        InstrumentId = field.InstrumentId;
        InstMarginCalId = field.InstMarginCalId;
        CommodityId = field.CommodityId;
        CommodityGroupId = field.CommodityGroupId;
    }
}