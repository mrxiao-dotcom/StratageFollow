namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个导出文件类型类型
/// </summary>
public enum ExportFileTypeType : byte
{
    /// <summary>
    ///CSV
    /// </summary>
    CSV = (byte)'0',
    /// <summary>
    ///Excel
    /// </summary>
    EXCEL = (byte)'1',
    /// <summary>
    ///DBF
    /// </summary>
    DBF = (byte)'2',
}
