namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个换汇类型类型
/// </summary>
public enum CurrExDirectionType : byte
{
    /// <summary>
    ///结汇
    /// </summary>
    Settlement = (byte)'0',
    /// <summary>
    ///售汇
    /// </summary>
    Sale = (byte)'1',
}
