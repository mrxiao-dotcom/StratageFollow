namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个交割类型类型
/// </summary>
public enum DeliveryTypeType : byte
{
    /// <summary>
    ///手工交割
    /// </summary>
    HandDeliv = (byte)'1',
    /// <summary>
    ///到期交割
    /// </summary>
    PersonDeliv = (byte)'2',
}
