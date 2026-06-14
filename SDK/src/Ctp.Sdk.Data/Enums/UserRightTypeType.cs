namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个客户权限类型类型
/// </summary>
public enum UserRightTypeType : byte
{
    /// <summary>
    ///登录
    /// </summary>
    Logon = (byte)'1',
    /// <summary>
    ///银期转帐
    /// </summary>
    Transfer = (byte)'2',
    /// <summary>
    ///邮寄结算单
    /// </summary>
    EMail = (byte)'3',
    /// <summary>
    ///传真结算单
    /// </summary>
    Fax = (byte)'4',
    /// <summary>
    ///条件单
    /// </summary>
    ConditionOrder = (byte)'5',
}
