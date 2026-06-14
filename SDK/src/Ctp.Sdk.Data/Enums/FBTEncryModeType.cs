namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个加密方式类型
/// </summary>
public enum FBTEncryModeType : byte
{
    /// <summary>
    ///不加密
    /// </summary>
    NoEncry = (byte)'0',
    /// <summary>
    ///DES
    /// </summary>
    DES = (byte)'1',
    /// <summary>
    ///3DES
    /// </summary>
    _3DES = (byte)'2',
}
