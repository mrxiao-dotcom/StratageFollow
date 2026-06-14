namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个返还标准类型
/// </summary>
public enum ReturnStandardType : byte
{
    /// <summary>
    ///分阶段返还
    /// </summary>
    ByPeriod = (byte)'1',
    /// <summary>
    ///按某一标准
    /// </summary>
    ByStandard = (byte)'2',
}
