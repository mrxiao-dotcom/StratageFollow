namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个交易角色类型
/// </summary>
public enum TradingRoleType : byte
{
    /// <summary>
    /// 代理
    /// </summary>
    Broker = (byte)'1',
    /// <summary>
    /// 自营
    /// </summary>
    Host = (byte)'2',
    /// <summary>
    /// 做市商
    /// </summary>
    Maker = (byte)'3'
}
