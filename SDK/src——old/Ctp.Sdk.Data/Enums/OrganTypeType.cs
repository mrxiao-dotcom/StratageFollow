namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个机构类型类型
/// </summary>
public enum OrganTypeType : byte
{
    /// <summary>
    ///银行代理
    /// </summary>
    Bank = (byte)'1',
    /// <summary>
    ///交易前置
    /// </summary>
    Future = (byte)'2',
    /// <summary>
    ///银期转帐平台管理
    /// </summary>
    PlateForm = (byte)'9',
}
