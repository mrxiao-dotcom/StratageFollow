namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个申请动作类型
/// </summary>
public enum ApplyOperateIdType : byte
{
    /// <summary>
    ///开户
    /// </summary>
    OpenInvestor = (byte)'1',
    /// <summary>
    ///修改身份信息
    /// </summary>
    ModifyIdCard = (byte)'2',
    /// <summary>
    ///修改一般信息
    /// </summary>
    ModifyNoIdCard = (byte)'3',
    /// <summary>
    ///申请交易编码
    /// </summary>
    ApplyTradingCode = (byte)'4',
    /// <summary>
    ///撤销交易编码
    /// </summary>
    CancelTradingCode = (byte)'5',
    /// <summary>
    ///销户
    /// </summary>
    CancelInvestor = (byte)'6',
    /// <summary>
    ///账户休眠
    /// </summary>
    FreezeAccount = (byte)'8',
    /// <summary>
    ///激活休眠账户
    /// </summary>
    ActiveFreezeAccount = (byte)'9',
}
