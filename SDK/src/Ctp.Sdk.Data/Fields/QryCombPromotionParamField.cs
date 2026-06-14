using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 查询组合优惠比例
/// </summary>
public class QryCombPromotionParamField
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
    /// 获取映射字段
    /// </summary>
    /// <returns></returns>
    public CThostFtdcQryCombPromotionParamField GetMapField()
    {
        return new CThostFtdcQryCombPromotionParamField
        {
            ExchangeId = ExchangeId,
            InstrumentId = InstrumentId
        };
    }
}
