namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个Aml生成方式类型
/// </summary>
public enum AMLGenStatusType : byte
{
    /// <summary>
    ///程序生成
    /// </summary>
    Program = (byte)'0',
    /// <summary>
    ///人工生成
    /// </summary>
    HandWork = (byte)'1',
}
