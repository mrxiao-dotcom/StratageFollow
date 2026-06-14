namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个资金管理操作类型类型
/// </summary>
public enum FundEventTypeType : byte
{
    /// <summary>
    ///转账限额
    /// </summary>
    Restriction = (byte)'0',
    /// <summary>
    ///当日转账限额
    /// </summary>
    TodayRestriction = (byte)'1',
    /// <summary>
    ///期商流水
    /// </summary>
    Transfer = (byte)'2',
    /// <summary>
    ///资金冻结
    /// </summary>
    Credit = (byte)'3',
    /// <summary>
    ///投资者可提资金比例
    /// </summary>
    InvestorWithdrawAlm = (byte)'4',
    /// <summary>
    ///单个银行帐户转账限额
    /// </summary>
    BankRestriction = (byte)'5',
    /// <summary>
    ///银期签约账户
    /// </summary>
    Accountregister = (byte)'6',
    /// <summary>
    ///交易所出入金
    /// </summary>
    ExchangeFundIO = (byte)'7',
    /// <summary>
    ///投资者出入金
    /// </summary>
    InvestorFundIO = (byte)'8',
}
