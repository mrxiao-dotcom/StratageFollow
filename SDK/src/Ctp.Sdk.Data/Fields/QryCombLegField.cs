using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 组合腿信息查询
/// </summary>
public class QryCombLegField
{
    /// <summary>
    /// 单腿合约代码
    /// </summary>
    public string LegInstrumentId { get; set; } = string.Empty;

    /// <summary>
    /// 将当前对象转换为CThostFtdcQryCombLegField对象
    /// </summary>
    /// <returns>转换后的CThostFtdcQryCombLegField对象</returns>
    public CThostFtdcQryCombLegField GetMapField()
    {
        return new CThostFtdcQryCombLegField
        {
            LegInstrumentId = LegInstrumentId
        };
    }
} 