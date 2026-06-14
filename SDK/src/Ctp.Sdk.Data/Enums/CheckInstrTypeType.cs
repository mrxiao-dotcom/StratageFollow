namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个合约比较类型类型
/// </summary>
public enum CheckInstrTypeType : byte
{
    /// <summary>
    ///合约交易所不存在
    /// </summary>
    HasExch = (byte)'0',
    /// <summary>
    ///合约本系统不存在
    /// </summary>
    HasATP = (byte)'1',
    /// <summary>
    ///合约比较不一致
    /// </summary>
    HasDiff = (byte)'2',
}
