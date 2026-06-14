namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个投资者结算参数代码类型
/// </summary>
public enum InvestorSettlementParamIdType : byte
{
    /// <summary>
    ///质押比例
    /// </summary>
    MortgageRatio = (byte)'4',
    /// <summary>
    ///保证金算法
    /// </summary>
    MarginWay = (byte)'5',
    /// <summary>
    ///结算单结存是否包含质押
    /// </summary>
    BillDeposit = (byte)'9',
}
