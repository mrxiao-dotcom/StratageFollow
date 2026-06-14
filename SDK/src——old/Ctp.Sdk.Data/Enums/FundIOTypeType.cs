namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个出入金类型类型
/// </summary>
public enum FundIOTypeType : byte
{
    /// <summary>
    ///出入金
    /// </summary>
    FundIO = (byte)'1',
    /// <summary>
    ///银期转帐
    /// </summary>
    Transfer = (byte)'2',
    /// <summary>
    ///银期换汇
    /// </summary>
    SwapCurrency = (byte)'3',
}
