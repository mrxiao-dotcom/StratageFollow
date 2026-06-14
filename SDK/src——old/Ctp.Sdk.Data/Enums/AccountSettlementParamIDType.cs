namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个投资者账户结算参数代码类型
/// </summary>
public enum AccountSettlementParamIdType : byte
{
    /// <summary>
    ///基础保证金
    /// </summary>
    BaseMargin = (byte)'1',
    /// <summary>
    ///最低权益标准
    /// </summary>
    LowestInterest = (byte)'2',
}
