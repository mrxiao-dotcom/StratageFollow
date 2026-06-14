namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个换汇文件标志类型
/// </summary>
public enum FBEFileFlagType : byte
{
    /// <summary>
    ///数据包
    /// </summary>
    DataPackage = (byte)'0',
    /// <summary>
    ///文件
    /// </summary>
    File = (byte)'1',
}
