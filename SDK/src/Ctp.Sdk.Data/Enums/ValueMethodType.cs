namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个取值方式类型
/// </summary>
public enum ValueMethodType : byte
{
    /// <summary>
    ///按绝对值
    /// </summary>
    Absolute = (byte)'0',
    /// <summary>
    ///按比率
    /// </summary>
    Ratio = (byte)'1',
}
