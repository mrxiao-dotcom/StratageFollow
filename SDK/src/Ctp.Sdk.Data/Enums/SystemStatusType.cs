namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个系统状态类型
/// </summary>
public enum SystemStatusType : byte
{
    /// <summary>
    ///不活跃
    /// </summary>
    NonActive = (byte)'1',
    /// <summary>
    ///启动
    /// </summary>
    Startup = (byte)'2',
    /// <summary>
    ///交易开始初始化
    /// </summary>
    Initialize = (byte)'3',
    /// <summary>
    ///交易完成初始化
    /// </summary>
    Initialized = (byte)'4',
    /// <summary>
    ///收市开始
    /// </summary>
    Close = (byte)'5',
    /// <summary>
    ///收市完成
    /// </summary>
    Closed = (byte)'6',
    /// <summary>
    ///结算
    /// </summary>
    Settlement = (byte)'7',
}
