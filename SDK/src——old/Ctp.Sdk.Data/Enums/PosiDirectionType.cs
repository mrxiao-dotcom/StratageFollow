namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// TFtdcPosiDirectionType是一个持仓多空方向类型
/// </summary>
public enum PosiDirectionType : byte
{
    /// <summary>
    /// 净
    /// </summary>
    Net = (byte)'1',

    /// <summary>
    /// 多头
    /// </summary>
    Long = (byte)'2',

    /// <summary>
    /// 空头
    /// </summary>
    Short = (byte)'3'
}
