using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 做市商期权手续费率查询
/// </summary>
public class QryMMOptionInstrCommRateField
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
    /// 合约代码
    /// </summary>
    public string InstrumentId { get; set; } = string.Empty;

    /// <summary>
    /// 将当前对象转换为对应的CTP结构体
    /// </summary>
    /// <returns>转换后的CTP结构体</returns>
    public CThostFtdcQryMMOptionInstrCommRateField GetMapField()
    {
        return new CThostFtdcQryMMOptionInstrCommRateField
        {
            BrokerId = BrokerId,
            InvestorId = InvestorId,
            InstrumentId = InstrumentId,
            Reserve1 = InstrumentId
        };
    }
}
