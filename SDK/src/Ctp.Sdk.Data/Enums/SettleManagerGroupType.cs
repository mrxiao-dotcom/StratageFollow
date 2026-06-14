namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个模块分组类型
/// </summary>
public enum SettleManagerGroupType : byte
{
    /// <summary>
    ///交易所核对
    /// </summary>
    Exhcange = (byte)'1',
    /// <summary>
    ///内部核对
    /// </summary>
    ASP = (byte)'2',
    /// <summary>
    ///上报数据核对
    /// </summary>
    CSRC = (byte)'3',
}
