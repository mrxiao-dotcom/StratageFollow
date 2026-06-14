namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个特殊的创建规则类型
/// </summary>
public enum SpecialCreateRuleType : byte
{
    /// <summary>
    ///没有特殊创建规则
    /// </summary>
    NoSpecialRule = (byte)'0',
    /// <summary>
    ///不包含春节
    /// </summary>
    NoSpringFestival = (byte)'1',
}
