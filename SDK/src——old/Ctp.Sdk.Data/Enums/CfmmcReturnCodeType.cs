namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个监控中心返回码类型
/// </summary>
public enum CfmmcReturnCodeType : byte
{
    /// <summary>
    ///成功
    /// </summary>
    Success = (byte)'0',
    /// <summary>
    ///该客户已经有流程在处理中
    /// </summary>
    Working = (byte)'1',
    /// <summary>
    ///监控中客户资料检查失败
    /// </summary>
    InfoFail = (byte)'2',
    /// <summary>
    ///监控中实名制检查失败
    /// </summary>
    IdCardFail = (byte)'3',
    /// <summary>
    ///其他错误
    /// </summary>
    OtherFail = (byte)'4',
}
