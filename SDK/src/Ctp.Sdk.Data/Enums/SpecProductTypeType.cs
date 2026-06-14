namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个特殊产品类型类型
/// </summary>
public enum SpecProductTypeType : byte
{
    /// <summary>
    ///郑商所套保产品
    /// </summary>
    CzceHedge = (byte)'1',
    /// <summary>
    ///货币质押产品
    /// </summary>
    IneForeignCurrency = (byte)'2',
    /// <summary>
    ///大连短线开平仓产品
    /// </summary>
    DceOpenClose = (byte)'3',
}
