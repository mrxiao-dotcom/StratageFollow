namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个保值额度使用类型类型
/// </summary>
public enum LimitUseTypeType : byte
{
    /// <summary>
    ///可重复使用
    /// </summary>
    Repeatable = (byte)'1',
    /// <summary>
    ///不可重复使用
    /// </summary>
    Unrepeatable = (byte)'2',
}
