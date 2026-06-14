namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个日历提示类型类型
/// </summary>
public enum PromptTypeType : byte
{
    /// <summary>
    ///合约上下市
    /// </summary>
    Instrument = (byte)'1',
    /// <summary>
    ///保证金分段生效
    /// </summary>
    Margin = (byte)'2',
}
