namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个交易所结算参数代码类型
/// </summary>
public enum ExchangeSettlementParamIdType : byte
{
    /// <summary>
    ///质押比例
    /// </summary>
    MortgageRatio = (byte)'1',
    /// <summary>
    ///分项资金导入项
    /// </summary>
    OtherFundItem = (byte)'2',
    /// <summary>
    ///分项资金入交易所出入金
    /// </summary>
    OtherFundImport = (byte)'3',
    /// <summary>
    ///中金所开户最低可用金额
    /// </summary>
    CFFEXMinPrepa = (byte)'6',
    /// <summary>
    ///郑商所结算方式
    /// </summary>
    CZCESettlementType = (byte)'7',
    /// <summary>
    ///交易所交割手续费收取方式
    /// </summary>
    ExchDelivFeeMode = (byte)'9',
    /// <summary>
    ///投资者交割手续费收取方式
    /// </summary>
    DelivFeeMode = (byte)'0',
    /// <summary>
    ///郑商所组合持仓保证金收取方式
    /// </summary>
    CZCEComMarginType = (byte)'A',
    /// <summary>
    ///大商所套利保证金是否优惠
    /// </summary>
    DceComMarginType = (byte)'B',
    /// <summary>
    ///虚值期权保证金优惠比率
    /// </summary>
    OptOutDisCountRate = (byte)'a',
    /// <summary>
    ///最低保障系数
    /// </summary>
    OptMiniGuarantee = (byte)'b',
}
