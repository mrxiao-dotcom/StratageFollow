namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个期权行权后生成的头寸是否自动平仓类型
/// </summary>
public enum ExecOrderCloseFlagType : byte
{
    /// <summary>
    ///自动平仓
    /// </summary>
    AutoClose = (byte)'0',
    /// <summary>
    ///免于自动平仓
    /// </summary>
    NotToClose = (byte)'1',
}
