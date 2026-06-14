namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个资金处理算法编号类型
/// </summary>
public enum HandleTradingAccountAlgoIdType : byte
{
    /// <summary>
    ///基本
    /// </summary>
    Base = (byte)'1',
    /// <summary>
    ///大连商品交易所
    /// </summary>
    DCE = (byte)'2',
    /// <summary>
    ///郑州商品交易所
    /// </summary>
    CZCE = (byte)'3',
}
