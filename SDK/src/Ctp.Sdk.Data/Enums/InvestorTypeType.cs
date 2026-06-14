namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个投资者类型类型
/// </summary>
public enum InvestorTypeType : byte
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
    ///投资基金
    /// </summary>
    Fund = (byte)'2',
    /// <summary>
    ///特殊法人
    /// </summary>
    SpecialOrgan = (byte)'3',
    /// <summary>
    ///资管户
    /// </summary>
    Asset = (byte)'4',
}
