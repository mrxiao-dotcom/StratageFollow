namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个货币质押类型类型
/// </summary>
public enum FundMortgageTypeType : byte
{
    /// <summary>
    ///质押
    /// </summary>
    Mortgage = (byte)'1',
    /// <summary>
    ///解质
    /// </summary>
    Redemption = (byte)'2',
}
