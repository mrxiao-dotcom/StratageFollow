namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个文件状态类型
/// </summary>
public enum FileStatusType : byte
{
    /// <summary>
    ///未生成
    /// </summary>
    NoCreate = (byte)'0',
    /// <summary>
    ///已生成
    /// </summary>
    Created = (byte)'1',
    /// <summary>
    ///生成失败
    /// </summary>
    Failed = (byte)'2',
}
