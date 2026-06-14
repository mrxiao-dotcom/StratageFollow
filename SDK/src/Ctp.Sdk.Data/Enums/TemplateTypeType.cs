namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个模型类型类型
/// </summary>
public enum TemplateTypeType : byte
{
    /// <summary>
    ///全量
    /// </summary>
    Full = (byte)'1',
    /// <summary>
    ///增量
    /// </summary>
    Increment = (byte)'2',
    /// <summary>
    ///备份
    /// </summary>
    BackUp = (byte)'3',
}
