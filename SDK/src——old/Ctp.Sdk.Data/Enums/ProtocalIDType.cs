namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个协议类型类型
/// </summary>
public enum ProtocalIdType : byte
{
    /// <summary>
    ///期商协议
    /// </summary>
    FutureProtocal = (byte)'0',
    /// <summary>
    ///工行协议
    /// </summary>
    ICBCProtocal = (byte)'1',
    /// <summary>
    ///农行协议
    /// </summary>
    ABCProtocal = (byte)'2',
    /// <summary>
    ///中国银行协议
    /// </summary>
    CBCProtocal = (byte)'3',
    /// <summary>
    ///建行协议
    /// </summary>
    CCBProtocal = (byte)'4',
    /// <summary>
    ///交行协议
    /// </summary>
    BOCOMProtocal = (byte)'5',
    /// <summary>
    ///银期转帐平台协议
    /// </summary>
    FBTPlateFormProtocal = (byte)'X',
}
