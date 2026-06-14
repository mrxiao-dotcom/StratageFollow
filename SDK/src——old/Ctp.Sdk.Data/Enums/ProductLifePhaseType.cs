namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个产品生命周期状态类型
/// </summary>
public enum ProductLifePhaseType : byte
{
    /// <summary>
    ///活跃
    /// </summary>
    Active = (byte)'1',
    /// <summary>
    ///不活跃
    /// </summary>
    NonActive = (byte)'2',
    /// <summary>
    ///注销
    /// </summary>
    Canceled = (byte)'3',
}
