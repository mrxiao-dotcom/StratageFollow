namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个结算配置类型类型
/// </summary>
public enum SettleManagerTypeType : byte
{
    /// <summary>
    ///结算前准备
    /// </summary>
    Before = (byte)'1',
    /// <summary>
    ///结算
    /// </summary>
    Settlement = (byte)'2',
    /// <summary>
    ///结算后核对
    /// </summary>
    After = (byte)'3',
    /// <summary>
    ///结算后处理
    /// </summary>
    Settlemented = (byte)'4',
}
