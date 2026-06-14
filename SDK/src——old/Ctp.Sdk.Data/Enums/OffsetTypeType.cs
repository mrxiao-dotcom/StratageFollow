namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个对冲类型类型
/// </summary>
public enum OffsetTypeType : byte
{
    /// <summary>
    /// 期权对冲
    /// </summary>
    OptOffset = (byte)'0',
    /// <summary>
    /// 期货对冲
    /// </summary>
    FutOffset= (byte)'1',
    /// <summary>
    /// 行权后期货对冲
    /// </summary>
    ExecOffset= (byte)'2',
    /// <summary>
    /// 履约后期货对冲
    /// </summary>
    PerformOffset= (byte)'3',
}
