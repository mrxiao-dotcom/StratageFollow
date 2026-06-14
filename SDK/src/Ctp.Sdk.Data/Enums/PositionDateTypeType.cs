namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个持仓日期类型类型
/// </summary>
public enum PositionDateTypeType : byte
{
    /// <summary>
    ///使用历史持仓
    /// </summary>
    UseHistory = (byte)'1',
    /// <summary>
    ///不使用历史持仓
    /// </summary>
    NoUseHistory = (byte)'2',
}
