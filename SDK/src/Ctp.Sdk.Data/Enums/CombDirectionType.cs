namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个组合指令方向类型
/// </summary>
public enum CombDirectionType : byte
{
    /// <summary>
    ///申请组合
    /// </summary>
    Comb = (byte)'0',
    /// <summary>
    ///申请拆分
    /// </summary>
    UnComb = (byte)'1',
}
