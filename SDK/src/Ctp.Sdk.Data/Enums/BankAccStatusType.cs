namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个银行账户状态类型
/// </summary>
public enum BankAccStatusType : byte
{
    /// <summary>
    ///正常
    /// </summary>
    Normal = (byte)'0',
    /// <summary>
    ///冻结
    /// </summary>
    Freeze = (byte)'1',
    /// <summary>
    ///挂失
    /// </summary>
    ReportLoss = (byte)'2',
}
