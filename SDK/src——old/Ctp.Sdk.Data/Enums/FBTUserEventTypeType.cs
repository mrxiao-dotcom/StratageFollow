namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个银期转帐用户事件类型类型
/// </summary>
public enum FBTUserEventTypeType : byte
{
    /// <summary>
    ///签到
    /// </summary>
    SignIn = (byte)'0',
    /// <summary>
    ///银行转期货
    /// </summary>
    FromBankToFuture = (byte)'1',
    /// <summary>
    ///期货转银行
    /// </summary>
    FromFutureToBank = (byte)'2',
    /// <summary>
    ///开户
    /// </summary>
    OpenAccount = (byte)'3',
    /// <summary>
    ///销户
    /// </summary>
    CancelAccount = (byte)'4',
    /// <summary>
    ///变更银行账户
    /// </summary>
    ChangeAccount = (byte)'5',
    /// <summary>
    ///冲正银行转期货
    /// </summary>
    RepealFromBankToFuture = (byte)'6',
    /// <summary>
    ///冲正期货转银行
    /// </summary>
    RepealFromFutureToBank = (byte)'7',
    /// <summary>
    ///查询银行账户
    /// </summary>
    QueryBankAccount = (byte)'8',
    /// <summary>
    ///查询期货账户
    /// </summary>
    QueryFutureAccount = (byte)'9',
    /// <summary>
    ///签退
    /// </summary>
    SignOut = (byte)'A',
    /// <summary>
    ///密钥同步
    /// </summary>
    SyncKey = (byte)'B',
    /// <summary>
    ///预约开户
    /// </summary>
    ReserveOpenAccount = (byte)'C',
    /// <summary>
    ///撤销预约开户
    /// </summary>
    CancelReserveOpenAccount = (byte)'D',
    /// <summary>
    ///预约开户确认
    /// </summary>
    ReserveOpenAccountConfirm = (byte)'E',
    /// <summary>
    ///其他
    /// </summary>
    Other = (byte)'Z',
}
