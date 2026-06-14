namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个结算账户类型类型
/// </summary>
public enum CusAccountTypeType : byte
{
    /// <summary>
    ///期货结算账户
    /// </summary>
    Futures = (byte)'1',
    /// <summary>
    ///纯期货资管业务下的资管结算账户
    /// </summary>
    AssetmgrFuture = (byte)'2',
    /// <summary>
    ///综合类资管业务下的期货资管托管账户
    /// </summary>
    AssetmgrTrustee = (byte)'3',
    /// <summary>
    ///综合类资管业务下的资金中转账户
    /// </summary>
    AssetmgrTransfer = (byte)'4',
}
