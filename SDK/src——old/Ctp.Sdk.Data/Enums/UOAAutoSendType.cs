namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个统一开户申请自动发送类型
/// </summary>
public enum UOAAutoSendType : byte
{
    /// <summary>
    ///自动发送并接收
    /// </summary>
    ASR = (byte)'1',
    /// <summary>
    ///自动发送，不自动接收
    /// </summary>
    ASNR = (byte)'2',
    /// <summary>
    ///不自动发送，自动接收
    /// </summary>
    NSAR = (byte)'3',
    /// <summary>
    ///不自动发送，也不自动接收
    /// </summary>
    NSR = (byte)'4',
}
