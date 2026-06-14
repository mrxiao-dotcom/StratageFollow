using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// SPBM期权合约保证金参数查询
/// </summary>
public class QrySPBMOptionParameterField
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
    /// 品种代码
    /// </summary>
    public string ProdFamilyCode { get; set; } = string.Empty;

    /// <summary>
    /// 获取映射字段
    /// </summary>
    public CThostFtdcQrySPBMOptionParameterField GetMapField()
    {
        return new CThostFtdcQrySPBMOptionParameterField
        {
            ExchangeId = ExchangeId,
            InstrumentId = InstrumentId,
            ProdFamilyCode = ProdFamilyCode
        };
    }
}
