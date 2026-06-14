namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个交易权限类型
/// </summary>
public enum TradingRightType : byte
{
    /// <summary>
    ///可以交易
    /// </summary>
    Allow = (byte)'0',
    /// <summary>
    ///只能平仓
    /// </summary>
    CloseOnly = (byte)'1',
    /// <summary>
    ///不能交易
    /// </summary>
    Forbidden = (byte)'2',
}
