namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个用户类型类型
/// </summary>
public enum UserTypeType : byte
{
    /// <summary>
    ///投资者
    /// </summary>
    Investor = (byte)'0',
    /// <summary>
    ///操作员
    /// </summary>
    Operator = (byte)'1',
    /// <summary>
    ///管理员
    /// </summary>
    SuperUser = (byte)'2'
}
