namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个费率属性类型
/// </summary>
public enum RatioAttrType : byte
{
    /// <summary>
    ///交易费率
    /// </summary>
    Trade = (byte)'0',
    /// <summary>
    ///结算费率
    /// </summary>
    Settlement = (byte)'1',
}
