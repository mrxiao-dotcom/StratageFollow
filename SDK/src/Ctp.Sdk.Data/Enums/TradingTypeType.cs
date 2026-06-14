namespace Ctp.Sdk.Data.Enums;
/// <summary>
/// 一个合约交易状态分类方式类型
/// </summary>
public enum TradingTypeType : byte
{
    /// <summary>
    ///所有合约
    /// </summary>
    ALL = (byte)'0',
    /// <summary>
    /// 交易
    /// </summary>
    TRADE = (byte)'1',
    /// <summary>
    /// 非交易
    /// </summary>
    UNTRADE = (byte)'2',
}
