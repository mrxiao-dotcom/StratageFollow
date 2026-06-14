namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个客户类型类型
/// </summary>
public enum ClientTypeType : byte
{
    /// <summary>
    ///所有
    /// </summary>
    All = (byte)'0',
    /// <summary>
    ///个人
    /// </summary>
    Person = (byte)'1',
    /// <summary>
    ///单位
    /// </summary>
    Company = (byte)'2',
    /// <summary>
    ///其他
    /// </summary>
    Other = (byte)'3',
    /// <summary>
    ///特殊法人
    /// </summary>
    SpecialOrgan = (byte)'4',
    /// <summary>
    ///资管户
    /// </summary>
    Asset = (byte)'5',
}
