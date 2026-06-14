namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个联系人类型类型
/// </summary>
public enum PersonTypeType : byte
{
    /// <summary>
    ///指定下单人
    /// </summary>
    Order = (byte)'1',
    /// <summary>
    ///开户授权人
    /// </summary>
    Open = (byte)'2',
    /// <summary>
    ///资金调拨人
    /// </summary>
    Fund = (byte)'3',
    /// <summary>
    ///结算单确认人
    /// </summary>
    Settlement = (byte)'4',
    /// <summary>
    ///法人
    /// </summary>
    Company = (byte)'5',
    /// <summary>
    ///法人代表
    /// </summary>
    Corporation = (byte)'6',
    /// <summary>
    ///投资者联系人
    /// </summary>
    LinkMan = (byte)'7',
    /// <summary>
    ///分户管理资产负责人
    /// </summary>
    Ledger = (byte)'8',
    /// <summary>
    ///托（保）管人
    /// </summary>
    Trustee = (byte)'9',
    /// <summary>
    ///托（保）管机构法人代表
    /// </summary>
    TrusteeCorporation = (byte)'A',
    /// <summary>
    ///托（保）管机构开户授权人
    /// </summary>
    TrusteeOpen = (byte)'B',
    /// <summary>
    ///托（保）管机构联系人
    /// </summary>
    TrusteeContact = (byte)'C',
    /// <summary>
    ///境外自然人参考证件
    /// </summary>
    ForeignerRefer = (byte)'D',
    /// <summary>
    ///法人代表参考证件
    /// </summary>
    CorporationRefer = (byte)'E',
}
