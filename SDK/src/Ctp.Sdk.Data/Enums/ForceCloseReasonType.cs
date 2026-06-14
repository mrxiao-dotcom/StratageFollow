namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个强平原因类型
/// </summary>
public enum ForceCloseReasonType : byte
{
    /// <summary>
    ///非强平
    /// </summary>
    NotForceClose = (byte)'0',
    /// <summary>
    ///资金不足
    /// </summary>
    LackDeposit = (byte)'1',
    /// <summary>
    ///客户超仓
    /// </summary>
    ClientOverPositionLimit = (byte)'2',
    /// <summary>
    ///会员超仓
    /// </summary>
    MemberOverPositionLimit = (byte)'3',
    /// <summary>
    ///持仓非整数倍
    /// </summary>
    NotMultiple = (byte)'4',
    /// <summary>
    ///违规
    /// </summary>
    Violation = (byte)'5',
    /// <summary>
    ///其它
    /// </summary>
    Other = (byte)'6',
    /// <summary>
    ///自然人临近交割
    /// </summary>
    PersonDeliv = (byte)'7'
}
