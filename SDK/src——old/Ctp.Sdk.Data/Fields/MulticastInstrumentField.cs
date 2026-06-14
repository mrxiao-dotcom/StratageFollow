namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// MulticastInstrument
/// </summary>
public class MulticastInstrumentField
{
    /// <summary>
    /// 主题号
    /// </summary>
    public int TopicId { get; set; }
    /// <summary>
    /// 合约编号
    /// </summary>
    public int InstrumentNo { get; set; }
    /// <summary>
    /// 基准价
    /// </summary>
    public double CodePrice { get; set; }
    /// <summary>
    /// 合约数量乘数
    /// </summary>
    public int VolumeMultiple { get; set; }
    /// <summary>
    /// 最小变动价位
    /// </summary>
    public double PriceTick { get; set; }
    /// <summary>
    /// 合约代码
    /// </summary>
    public string InstrumentId { get; set; } = string.Empty;
}
