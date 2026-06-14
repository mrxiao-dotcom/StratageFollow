namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个系统日志操作方法类型
/// </summary>
public enum SysOperModeType : byte
{
    /// <summary>
    ///增加
    /// </summary>
    Add = (byte)'1',
    /// <summary>
    ///修改
    /// </summary>
    Update = (byte)'2',
    /// <summary>
    ///删除
    /// </summary>
    Delete = (byte)'3',
    /// <summary>
    ///复制
    /// </summary>
    Copy = (byte)'4',
    /// <summary>
    ///激活
    /// </summary>
    AcTive = (byte)'5',
    /// <summary>
    ///注销
    /// </summary>
    CanCel = (byte)'6',
    /// <summary>
    ///重置
    /// </summary>
    ReSet = (byte)'7',
}
