namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个强平单类型类型
/// </summary>
public enum ForceCloseTypeType : byte
{
    /// <summary>
    ///手工强平
    /// </summary>
    Manual = (byte)'0',
    /// <summary>
    ///单一投资者辅助强平
    /// </summary>
    Single = (byte)'1',
    /// <summary>
    ///批量投资者辅助强平
    /// </summary>
    Group = (byte)'2',
}
