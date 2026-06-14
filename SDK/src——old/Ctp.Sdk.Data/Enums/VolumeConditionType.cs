namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个成交量类型类型
/// </summary>
public enum VolumeConditionType : byte
{
    /// <summary>
    ///任何数量
    /// </summary>
    AV = (byte)'1',
    /// <summary>
    ///最小数量
    /// </summary>
    MV = (byte)'2',
    /// <summary>
    ///全部数量
    /// </summary>
    CV = (byte)'3'
}
