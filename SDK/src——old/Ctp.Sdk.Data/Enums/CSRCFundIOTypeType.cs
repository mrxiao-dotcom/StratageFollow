namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个出入金类型类型
/// </summary>
public enum CSRCFundIOTypeType : byte
{
    /// <summary>
    ///出入金
    /// </summary>
    FundIO = (byte)'0',
    /// <summary>
    ///银期换汇
    /// </summary>
    SwapCurrency = (byte)'1',
}
