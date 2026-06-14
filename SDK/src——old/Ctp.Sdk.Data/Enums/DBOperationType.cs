namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个记录操作类型类型
/// </summary>
public enum DBOperationType : byte
{
    /// <summary>
    ///插入
    /// </summary>
    Insert = (byte)'0',
    /// <summary>
    ///更新
    /// </summary>
    Update = (byte)'1',
    /// <summary>
    ///删除
    /// </summary>
    Delete = (byte)'2',
}
