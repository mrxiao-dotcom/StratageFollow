namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个是否受可提比例限制类型
/// </summary>
public enum AllWithoutTradeType : byte
{
    /// <summary>
    ///无仓无成交不受可提比例限制
    /// </summary>
    Enable = (byte)'0',
    /// <summary>
    ///受可提比例限制
    /// </summary>
    Disable = (byte)'2',
    /// <summary>
    ///无仓不受可提比例限制
    /// </summary>
    NoHoldEnable = (byte)'3',
}
