namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个结算状态类型
/// </summary>
public enum SettlementStatusType : byte
{
    /// <summary>
    ///初始
    /// </summary>
    Initialize = (byte)'0',
    /// <summary>
    ///结算中
    /// </summary>
    Settlementing = (byte)'1',
    /// <summary>
    ///已结算
    /// </summary>
    Settlemented = (byte)'2',
    /// <summary>
    ///结算完成
    /// </summary>
    Finished = (byte)'3',
}
