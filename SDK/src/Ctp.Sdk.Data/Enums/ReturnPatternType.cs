namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个返还模式类型
/// </summary>
public enum ReturnPatternType : byte
{
    /// <summary>
    ///按成交手数
    /// </summary>
    ByVolume = (byte)'1',
    /// <summary>
    ///按留存手续费
    /// </summary>
    ByFeeOnHand = (byte)'2',
}
