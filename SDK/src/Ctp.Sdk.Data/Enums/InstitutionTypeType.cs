namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个机构类别类型
/// </summary>
public enum InstitutionTypeType : byte
{
    /// <summary>
    ///银行
    /// </summary>
    Bank = (byte)'0',
    /// <summary>
    ///期商
    /// </summary>
    Future = (byte)'1',
    /// <summary>
    ///券商
    /// </summary>
    Store = (byte)'2',
}
