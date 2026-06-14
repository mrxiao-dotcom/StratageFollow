namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个事由类型
/// </summary>
public enum ReasonType : byte
{
    /// <summary>
    ///错单
    /// </summary>
    CD = (byte)'0',
    /// <summary>
    ///资金在途
    /// </summary>
    ZT = (byte)'1',
    /// <summary>
    ///其它
    /// </summary>
    QT = (byte)'2',
}
