namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个资产管理客户类型类型
/// </summary>
public enum AssetmgrClientTypeType : byte
{
    /// <summary>
    ///个人资管客户
    /// </summary>
    Person = (byte)'1',
    /// <summary>
    ///单位资管客户
    /// </summary>
    Organ = (byte)'2',
    /// <summary>
    ///特殊单位资管客户
    /// </summary>
    SpecialOrgan = (byte)'4',
}
