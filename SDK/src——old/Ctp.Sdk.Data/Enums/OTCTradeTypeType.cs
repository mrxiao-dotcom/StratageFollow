namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个OTC成交类型类型
/// </summary>
public enum OTCTradeTypeType : byte
{
    /// <summary>
    ///大宗交易
    /// </summary>
    Block = (byte)'0',
    /// <summary>
    ///期转现
    /// </summary>
    EFP = (byte)'1',
}
