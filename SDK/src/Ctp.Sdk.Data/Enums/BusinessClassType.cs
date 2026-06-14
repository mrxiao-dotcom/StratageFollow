namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个换汇类别类型
/// </summary>
public enum BusinessClassType : byte
{
    /// <summary>
    ///盈利
    /// </summary>
    Profit = (byte)'0',
    /// <summary>
    ///亏损
    /// </summary>
    Loss = (byte)'1',
    /// <summary>
    ///其他
    /// </summary>
    Other = (byte)'Z',
}
