namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个交易统计表按客户统计方式类型
/// </summary>
public enum ByGroupType : byte
{
    /// <summary>
    ///按投资者统计
    /// </summary>
    Investor = (byte)'2',
    /// <summary>
    ///按类统计
    /// </summary>
    Group = (byte)'1',
}
