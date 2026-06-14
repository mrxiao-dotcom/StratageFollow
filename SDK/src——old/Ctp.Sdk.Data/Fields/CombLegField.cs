using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 组合腿信息
/// </summary>
public class CombLegField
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

    /// <summary>
    /// 默认构造函数
    /// </summary>
    public CombLegField() { }
    /// <summary>
    /// 结构体转换构造函数
    /// </summary>
    /// <param name="field">CThostFtdcCombLegField结构体</param>
    public CombLegField(CThostFtdcCombLegField field)
    {
        CombInstrumentId = field.CombInstrumentId;
        LegId = field.LegId;
        LegInstrumentId = field.LegInstrumentId;
        Direction = field.Direction;
        LegMultiple = field.LegMultiple;
        ImplyLevel = field.ImplyLevel;
    }
} 