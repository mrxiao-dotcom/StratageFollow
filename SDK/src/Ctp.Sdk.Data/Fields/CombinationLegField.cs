using Ctp.Sdk.Data.Enums;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 组合交易合约的单腿
/// </summary>
public class CombinationLegField
{
    /// <summary>
    /// 组合合约代码
    /// </summary>
    public string CombInstrumentId { get; set; } = string.Empty;
    /// <summary>
    /// 单腿编号
    /// </summary>
    public int LegId { get; set; }
    /// <summary>
    /// 单腿合约代码
    /// </summary>
    public string LegInstrumentId { get; set; } = string.Empty;
    /// <summary>
    /// 买卖方向
    /// </summary>
    public DirectionType Direction { get; set; }
    /// <summary>
    /// 单腿乘数
    /// </summary>
    public int LegMultiple { get; set; }
    /// <summary>
    /// 派生层数
    /// </summary>
    public int ImplyLevel { get; set; }
}
