namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个系统结算状态类型
/// </summary>
public enum SysSettlementStatusType : byte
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
    ///操作
    /// </summary>
    Operating = (byte)'3',
    /// <summary>
    ///结算
    /// </summary>
    Settlement = (byte)'4',
    /// <summary>
    ///结算完成
    /// </summary>
    SettlementFinished = (byte)'5',
}
