namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个密码类型类型
/// </summary>
public enum FBTPassWordTypeType : byte
{
    /// <summary>
    ///查询
    /// </summary>
    Query = (byte)'0',
    /// <summary>
    ///取款
    /// </summary>
    Fetch = (byte)'1',
    /// <summary>
    ///转帐
    /// </summary>
    Transfer = (byte)'2',
    /// <summary>
    ///交易
    /// </summary>
    Trade = (byte)'3',
}
