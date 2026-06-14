namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个执行类型类型
/// </summary>
public enum StrikeTypeType : byte
{
    /// <summary>
    ///自身对冲
    /// </summary>
    Hedge = (byte)'0',
    /// <summary>
    ///匹配执行
    /// </summary>
    Match = (byte)'1',
}
