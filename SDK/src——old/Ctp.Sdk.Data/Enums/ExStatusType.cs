namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个修改状态类型
/// </summary>
public enum ExStatusType : byte
{
    /// <summary>
    ///修改前
    /// </summary>
    Before = (byte)'0',
    /// <summary>
    ///修改后
    /// </summary>
    After = (byte)'1',
}
