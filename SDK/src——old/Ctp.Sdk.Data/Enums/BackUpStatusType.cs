namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个备份数据状态类型
/// </summary>
public enum BackUpStatusType : byte
{
    /// <summary>
    ///未生成备份数据
    /// </summary>
    UnBak = (byte)'0',
    /// <summary>
    ///备份数据生成中
    /// </summary>
    BakUp = (byte)'1',
    /// <summary>
    ///已生成备份数据
    /// </summary>
    BakUped = (byte)'2',
    /// <summary>
    ///备份数据失败
    /// </summary>
    BakFail = (byte)'3',
}
