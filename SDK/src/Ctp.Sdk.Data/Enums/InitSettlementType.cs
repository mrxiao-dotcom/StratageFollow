namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个结算初始化状态类型
/// </summary>
public enum InitSettlementType : byte
{
    /// <summary>
    ///结算初始化未开始
    /// </summary>
    UnInitialize = (byte)'0',
    /// <summary>
    ///结算初始化中
    /// </summary>
    Initialize = (byte)'1',
    /// <summary>
    ///结算初始化完成
    /// </summary>
    Initialized = (byte)'2',
}
