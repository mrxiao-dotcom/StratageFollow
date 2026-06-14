namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个期权类型类型
/// </summary>
public enum OptionsTypeType : byte
{
    /// <summary>
    ///看涨
    /// </summary>
    CallOptions = (byte)'1',
    /// <summary>
    ///看跌
    /// </summary>
    PutOptions = (byte)'2',
}
