using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 仓单折抵信息
/// </summary>
public class EWarrantOffsetField
{
    /// <summary>
    /// 交易日期
    /// </summary>
    public string TradingDay { get; set; } = string.Empty;
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 投资者代码
    /// </summary>
    public string InvestorId { get; set; } = string.Empty;
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 买卖方向
    /// </summary>
    public DirectionType Direction { get; set; }
    /// <summary>
    /// 投机套保标志
    /// </summary>
    public HedgeFlagType HedgeFlag { get; set; }
    /// <summary>
    /// 数量
    /// </summary>
    public int Volume { get; set; }
    /// <summary>
    /// 投资单元代码
    /// </summary>
    public string InvestUnitId { get; set; } = string.Empty;
    /// <summary>
    /// 合约代码
    /// </summary>
    public string InstrumentId { get; set; } = string.Empty;

    /// <summary>
    /// 构造函数
    /// </summary>
    public EWarrantOffsetField() { }

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="tradeVersion"></param>
    /// <param name="eWarrantOffset"></param>
    public EWarrantOffsetField(TradeVersion tradeVersion, CThostFtdcEWarrantOffsetField eWarrantOffset)
    {
        TradingDay = eWarrantOffset.TradingDay;
        BrokerId = eWarrantOffset.BrokerId;
        InvestorId = eWarrantOffset.InvestorId;
        ExchangeId = eWarrantOffset.ExchangeId;
        Direction = eWarrantOffset.Direction;
        HedgeFlag = eWarrantOffset.HedgeFlag;
        Volume = eWarrantOffset.Volume;
        InvestUnitId = eWarrantOffset.InvestUnitId;
        InstrumentId = tradeVersion.PropertySelected(eWarrantOffset.Reserve1, eWarrantOffset.InstrumentId);
    }
}
