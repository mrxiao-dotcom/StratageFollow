namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个启动模式类型
/// </summary>
public enum StartModeType : byte
{
    /// <summary>
    ///正常
    /// </summary>
    Normal = (byte)'1',
    /// <summary>
    ///应急
    /// </summary>
    Emerge = (byte)'2',
    /// <summary>
    ///恢复
    /// </summary>
    Restore = (byte)'3',
}
