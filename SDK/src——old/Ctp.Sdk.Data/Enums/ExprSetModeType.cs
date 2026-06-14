namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个日期表达式设置类型类型
/// </summary>
public enum ExprSetModeType : byte
{
    /// <summary>
    ///相对已有规则设置
    /// </summary>
    Relative = (byte)'1',
    /// <summary>
    ///典型设置
    /// </summary>
    Typical = (byte)'2',
}
