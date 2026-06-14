namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个银期换汇用户事件类型类型
/// </summary>
public enum FBEUserEventTypeType : byte
{
    /// <summary>
    ///签到
    /// </summary>
    SignIn = (byte)'0',
    /// <summary>
    ///换汇
    /// </summary>
    Exchange = (byte)'1',
    /// <summary>
    ///换汇重发
    /// </summary>
    ReExchange = (byte)'2',
    /// <summary>
    ///银行账户查询
    /// </summary>
    QueryBankAccount = (byte)'3',
    /// <summary>
    ///换汇明细查询
    /// </summary>
    QueryExchDetial = (byte)'4',
    /// <summary>
    ///换汇汇总查询
    /// </summary>
    QueryExchSummary = (byte)'5',
    /// <summary>
    ///换汇汇率查询
    /// </summary>
    QueryExchRate = (byte)'6',
    /// <summary>
    ///对账文件通知
    /// </summary>
    CheckBankAccount = (byte)'7',
    /// <summary>
    ///签退
    /// </summary>
    SignOut = (byte)'8',
    /// <summary>
    ///其他
    /// </summary>
    Other = (byte)'Z',
}
