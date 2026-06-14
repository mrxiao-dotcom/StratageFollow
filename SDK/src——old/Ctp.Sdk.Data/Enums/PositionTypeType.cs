namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个持仓类型类型
/// </summary>
public enum PositionTypeType : byte
{
    /// <summary>
    ///净持仓
    /// </summary>
    Net = (byte)'1',
    /// <summary>
    ///综合持仓
    /// </summary>
    Gross = (byte)'2',
}
