namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个文件标识类型
/// </summary>
public enum FileIdType : byte
{
    /// <summary>
    ///资金数据
    /// </summary>
    SettlementFund = (byte)'F',
    /// <summary>
    ///成交数据
    /// </summary>
    Trade = (byte)'T',
    /// <summary>
    ///投资者持仓数据
    /// </summary>
    InvestorPosition = (byte)'P',
    /// <summary>
    ///投资者分项资金数据
    /// </summary>
    SubEntryFund = (byte)'O',
    /// <summary>
    ///组合持仓数据
    /// </summary>
    CZCECombinationPos = (byte)'C',
    /// <summary>
    ///上报保证金监控中心数据
    /// </summary>
    CSRCData = (byte)'R',
    /// <summary>
    ///郑商所平仓了结数据
    /// </summary>
    CZCEClose = (byte)'L',
    /// <summary>
    ///郑商所非平仓了结数据
    /// </summary>
    CZCENoClose = (byte)'N',
    /// <summary>
    ///持仓明细数据
    /// </summary>
    PositionDtl = (byte)'D',
    /// <summary>
    ///期权执行文件
    /// </summary>
    OptionStrike = (byte)'S',
    /// <summary>
    ///结算价比对文件
    /// </summary>
    SettlementPriceComparison = (byte)'M',
    /// <summary>
    ///上期所非持仓变动明细
    /// </summary>
    NonTradePosChange = (byte)'B',
}
