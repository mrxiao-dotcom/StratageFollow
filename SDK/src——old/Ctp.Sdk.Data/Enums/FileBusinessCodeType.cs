namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个文件业务功能类型
/// </summary>
public enum FileBusinessCodeType : byte
{
    /// <summary>
    ///其他
    /// </summary>
    Others = (byte)'0',
    /// <summary>
    ///转账交易明细对账
    /// </summary>
    TransferDetails = (byte)'1',
    /// <summary>
    ///客户账户状态对账
    /// </summary>
    CustAccStatus = (byte)'2',
    /// <summary>
    ///账户类交易明细对账
    /// </summary>
    AccountTradeDetails = (byte)'3',
    /// <summary>
    ///期货账户信息变更明细对账
    /// </summary>
    FutureAccountChangeInfoDetails = (byte)'4',
    /// <summary>
    ///客户资金台账余额明细对账
    /// </summary>
    CustMoneyDetail = (byte)'5',
    /// <summary>
    ///客户销户结息明细对账
    /// </summary>
    CustCancelAccountInfo = (byte)'6',
    /// <summary>
    ///客户资金余额对账结果
    /// </summary>
    CustMoneyResult = (byte)'7',
    /// <summary>
    ///其它对账异常结果文件
    /// </summary>
    OthersExceptionResult = (byte)'8',
    /// <summary>
    ///客户结息净额明细
    /// </summary>
    CustInterestNetMoneyDetails = (byte)'9',
    /// <summary>
    ///客户资金交收明细
    /// </summary>
    CustMoneySendAndReceiveDetails = (byte)'a',
    /// <summary>
    ///法人存管银行资金交收汇总
    /// </summary>
    CorporationMoneyTotal = (byte)'b',
    /// <summary>
    ///主体间资金交收汇总
    /// </summary>
    MainbodyMoneyTotal = (byte)'c',
    /// <summary>
    ///总分平衡监管数据
    /// </summary>
    MainPartMonitorData = (byte)'d',
    /// <summary>
    ///存管银行备付金余额
    /// </summary>
    PreparationMoney = (byte)'e',
    /// <summary>
    ///协办存管银行资金监管数据
    /// </summary>
    BankMoneyMonitorData = (byte)'f',
}
