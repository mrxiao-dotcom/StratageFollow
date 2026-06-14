namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// QryMulticastInstrument
/// </summary>
public class QryMulticastInstrumentField
{
    /// <summary>
    /// 主题号
    /// </summary>
    public int TopicId { get; set; }
    /// <summary>
    /// 合约代码
    /// </summary>
    public string InstrumentId { get; set; } = string.Empty;
}
