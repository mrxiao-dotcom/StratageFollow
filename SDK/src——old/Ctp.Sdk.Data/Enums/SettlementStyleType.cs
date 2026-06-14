namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个结算单方式类型
/// </summary>
public enum SettlementStyleType : byte
{
    /// <summary>
    ///逐日盯市
    /// </summary>
    Day = (byte)'1',
    /// <summary>
    ///逐笔对冲
    /// </summary>
    Volume = (byte)'2',
}
