namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个银期转帐划转结果标志类型
/// </summary>
public enum TxnEndFlagType : byte
{
    /// <summary>
    ///正常处理中
    /// </summary>
    NormalProcessing = (byte)'0',
    /// <summary>
    ///成功结束
    /// </summary>
    Success = (byte)'1',
    /// <summary>
    ///失败结束
    /// </summary>
    Failed = (byte)'2',
    /// <summary>
    ///异常中
    /// </summary>
    Abnormal = (byte)'3',
    /// <summary>
    ///已人工异常处理
    /// </summary>
    ManualProcessedForException = (byte)'4',
    /// <summary>
    ///通讯异常 ，请人工处理
    /// </summary>
    CommuFailedNeedManualProcess = (byte)'5',
    /// <summary>
    ///系统出错，请人工处理
    /// </summary>
    SysErrorNeedManualProcess = (byte)'6',
}
