namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个开户客户地域类型
/// </summary>
public enum ClientRegionType : byte
{
    /// <summary>
    ///国内客户
    /// </summary>
    Domestic = (byte)'1',
    /// <summary>
    ///港澳台客户
    /// </summary>
    GMT = (byte)'2',
    /// <summary>
    ///国外客户
    /// </summary>
    Foreign = (byte)'3',
}
