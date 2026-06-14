namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个资金类型类型
/// </summary>
public enum FundTypeType : byte
{
    /// <summary>
    ///银行存款
    /// </summary>
    Deposite = (byte)'1',
    /// <summary>
    ///分项资金
    /// </summary>
    ItemFund = (byte)'2',
    /// <summary>
    ///公司调整
    /// </summary>
    Company = (byte)'3',
    /// <summary>
    ///资金内转
    /// </summary>
    InnerTransfer = (byte)'4',
}
