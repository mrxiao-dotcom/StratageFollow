namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个合约生命周期状态类型
/// </summary>
public enum InstLifePhaseType : byte
{
    /// <summary>
    ///未上市
    /// </summary>
    NotStart = (byte)'0',
    /// <summary>
    ///上市
    /// </summary>
    Started = (byte)'1',
    /// <summary>
    ///停牌
    /// </summary>
    Pause = (byte)'2',
    /// <summary>
    ///到期
    /// </summary>
    Expired = (byte)'3',
}
