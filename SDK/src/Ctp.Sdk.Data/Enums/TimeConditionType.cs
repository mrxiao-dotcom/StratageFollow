namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个有效期类型类型
/// </summary>
public enum TimeConditionType : byte
{
    /// <summary>
    /// 立即完成，否则撤销
    /// </summary>
    IOC = (byte)'1',
    /// <summary>
    ///本节有效
    /// </summary>
    GFS = (byte)'2',
    /// <summary>
    ///当日有效
    /// </summary>
    GFD = (byte)'3',
    /// <summary>
    ///指定日期前有效
    /// </summary>
    GTD = (byte)'4',
    /// <summary>
    ///撤销前有效
    /// </summary>
    GTC = (byte)'5',
    /// <summary>
    ///集合竞价有效
    /// </summary>
    GFA = (byte)'6'
}
