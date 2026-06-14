namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个原有系统代码类型
/// </summary>
public enum OrgSystemIdType : byte
{
    /// <summary>
    ///综合交易平台
    /// </summary>
    Standard = (byte)'0',
    /// <summary>
    ///易盛系统
    /// </summary>
    ESunny = (byte)'1',
    /// <summary>
    ///金仕达V6系统
    /// </summary>
    KingStarV6 = (byte)'2',
}
