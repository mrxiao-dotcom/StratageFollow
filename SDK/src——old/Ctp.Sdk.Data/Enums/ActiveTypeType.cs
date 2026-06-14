namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个生效类型类型
/// </summary>
public enum ActiveTypeType : byte
{
    /// <summary>
    ///仅当日生效
    /// </summary>
    Intraday = (byte)'1',
    /// <summary>
    ///长期生效
    /// </summary>
    Long = (byte)'2',
}
