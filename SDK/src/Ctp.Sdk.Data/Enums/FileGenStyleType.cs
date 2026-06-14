namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个文件生成方式类型
/// </summary>
public enum FileGenStyleType : byte
{
    /// <summary>
    ///下发
    /// </summary>
    FileTransmit = (byte)'0',
    /// <summary>
    ///生成
    /// </summary>
    FileGen = (byte)'1',
}
