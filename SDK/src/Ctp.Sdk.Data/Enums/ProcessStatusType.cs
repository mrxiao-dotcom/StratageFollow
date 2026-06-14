namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个银期转帐服务处理状态类型
/// </summary>
public enum ProcessStatusType : byte
{
    /// <summary>
    ///未处理
    /// </summary>
    NotProcess = (byte)'0',
    /// <summary>
    ///开始处理
    /// </summary>
    StartProcess = (byte)'1',
    /// <summary>
    ///处理完成
    /// </summary>
    Finished = (byte)'2',
}
