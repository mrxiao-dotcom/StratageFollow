namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个有效标志类型
/// </summary>
public enum VirementAvailAbilityType : byte
{
    /// <summary>
    ///未确认
    /// </summary>
    NoAvailAbility = (byte)'0',
    /// <summary>
    ///有效
    /// </summary>
    AvailAbility = (byte)'1',
    /// <summary>
    ///冲正
    /// </summary>
    Repeal = (byte)'2',
}
