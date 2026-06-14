namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个操作方法类型
/// </summary>
public enum EventModeType : byte
{
    /// <summary>
    ///增加
    /// </summary>
    ADD = (byte)'1',
    /// <summary>
    ///修改
    /// </summary>
    UPDATE = (byte)'2',
    /// <summary>
    ///删除
    /// </summary>
    DELETE = (byte)'3',
    /// <summary>
    ///复核
    /// </summary>
    CHECK = (byte)'4',
    /// <summary>
    ///复制
    /// </summary>
    COPY = (byte)'5',
    /// <summary>
    ///注销
    /// </summary>
    CANCEL = (byte)'6',
    /// <summary>
    ///冲销
    /// </summary>
    Reverse = (byte)'7',
}
