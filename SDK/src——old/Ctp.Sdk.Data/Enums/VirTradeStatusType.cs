namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个交易状态类型
/// </summary>
public enum VirTradeStatusType : byte
{
    /// <summary>
    ///正常处理中
    /// </summary>
    NaturalDeal = (byte)'0',
    /// <summary>
    ///成功结束
    /// </summary>
    SucceedEnd = (byte)'1',
    /// <summary>
    ///失败结束
    /// </summary>
    FailedEND = (byte)'2',
    /// <summary>
    ///异常中
    /// </summary>
    Exception = (byte)'3',
    /// <summary>
    ///已人工异常处理
    /// </summary>
    ManualDeal = (byte)'4',
    /// <summary>
    ///通讯异常 ，请人工处理
    /// </summary>
    MesException = (byte)'5',
    /// <summary>
    ///系统出错，请人工处理
    /// </summary>
    SysException = (byte)'6',
}
