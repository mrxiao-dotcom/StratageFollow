namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个资产管理客户类型类型
/// </summary>
public enum DAClientTypeType : byte
{
    /// <summary>
    ///自然人
    /// </summary>
    Person = (byte)'0',
    /// <summary>
    ///法人
    /// </summary>
    Company = (byte)'1',
    /// <summary>
    ///其他
    /// </summary>
    Other = (byte)'2',
}
