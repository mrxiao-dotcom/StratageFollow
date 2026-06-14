namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个按品种返还方式类型
/// </summary>
public enum ReturnStyleType : byte
{
    /// <summary>
    ///按所有品种
    /// </summary>
    All = (byte)'1',
    /// <summary>
    ///按品种
    /// </summary>
    ByProduct = (byte)'2',
}
