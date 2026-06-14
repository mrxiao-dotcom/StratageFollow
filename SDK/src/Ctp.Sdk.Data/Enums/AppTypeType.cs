namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个用户App类型类型
/// </summary>
public enum AppTypeType : byte
{
    /// <summary>
    ///直连的投资者
    /// </summary>
    Investor = (byte)'1',
    /// <summary>
    ///为每个投资者都创建连接的中继
    /// </summary>
    InvestorRelay = (byte)'2',
    /// <summary>
    ///所有投资者共享一个操作员连接的中继
    /// </summary>
    OperatorRelay = (byte)'3',
    /// <summary>
    ///未知
    /// </summary>
    UnKnown = (byte)'4',
}
