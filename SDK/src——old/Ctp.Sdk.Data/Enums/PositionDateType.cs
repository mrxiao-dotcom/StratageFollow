namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// TFtdcPositionDateType是一个持仓日期类型
/// </summary>
public enum PositionDateType : byte
{
    /// <summary>
    /// 今日持仓
    /// </summary>
    Today = (byte)'1',
    /// <summary>
    /// 历史持仓
    /// </summary>
    History = (byte)'2'
}
