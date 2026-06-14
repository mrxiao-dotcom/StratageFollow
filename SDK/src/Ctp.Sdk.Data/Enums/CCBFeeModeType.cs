namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个建行收费模式类型
/// </summary>
public enum CCBFeeModeType : byte
{
    /// <summary>
    ///按金额扣收
    /// </summary>
    ByAmount = (byte)'1',
    /// <summary>
    ///按月扣收
    /// </summary>
    ByMonth = (byte)'2',
}
