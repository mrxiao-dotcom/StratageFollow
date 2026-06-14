namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个文件格式类型
/// </summary>
public enum FileFormatType : byte
{
    /// <summary>
    ///文本文件(.txt)
    /// </summary>
    Txt = (byte)'0',
    /// <summary>
    ///压缩文件(.zip)
    /// </summary>
    Zip = (byte)'1',
    /// <summary>
    ///DBF文件(.dbf)
    /// </summary>
    DBF = (byte)'2',
}
