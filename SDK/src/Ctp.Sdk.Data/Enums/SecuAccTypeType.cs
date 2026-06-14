namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个期货帐号类型类型
/// </summary>
public enum SecuAccTypeType : byte
{
    /// <summary>
    ///资金帐号
    /// </summary>
    AccountId = (byte)'1',
    /// <summary>
    ///资金卡号
    /// </summary>
    CardId = (byte)'2',
    /// <summary>
    ///上海股东帐号
    /// </summary>
    SHStockholderId = (byte)'3',
    /// <summary>
    ///深圳股东帐号
    /// </summary>
    SZStockholderId = (byte)'4',
}
