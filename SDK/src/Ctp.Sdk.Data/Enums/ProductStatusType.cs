namespace Ctp.Sdk.Data.Enums;
/// <summary>
/// 一个产品状态类型
/// </summary>
public enum ProductStatusType : byte
{
    /// <summary>
    /// 可交易
    /// </summary>
    Tradeable = (byte)'1',
    /// <summary>
    /// 不可交易
    /// </summary>
    Untradeable = (byte)'2'
}
