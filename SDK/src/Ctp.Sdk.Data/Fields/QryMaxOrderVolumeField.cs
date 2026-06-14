using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 查询最大报单数量
/// </summary>
public class QryMaxOrderVolumeField
{
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 投资者代码
    /// </summary>
    public string InvestorId { get; set; } = string.Empty;
    /// <summary>
    /// 买卖方向
    /// </summary>
    public DirectionType Direction { get; set; }
    /// <summary>
    /// 开平标志
    /// </summary>
    public OffsetFlagType OffsetFlag { get; set; }
    /// <summary>
    /// 投机套保标志
    /// </summary>
    public HedgeFlagType HedgeFlag { get; set; }
    /// <summary>
    /// 最大允许报单数量
    /// </summary>
    public int MaxVolume { get; set; }
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 投资单元代码
    /// </summary>
    public string InvestUnitId { get; set; } = string.Empty;
    /// <summary>
    /// 合约代码
    /// </summary>
    public string InstrumentId { get; set; } = string.Empty;

    /// <summary>
    /// 默认构造函数
    /// </summary>
    public QryMaxOrderVolumeField()
    {
    }

    /// <summary>
    /// 从CThostFtdcQryMaxOrderVolumeField创建QryMaxOrderVolumeField实例
    /// </summary>
    /// <param name="tradeVersion"></param>
    /// <param name="field">CThostFtdcQryMaxOrderVolumeField实例</param>
    public QryMaxOrderVolumeField(TradeVersion tradeVersion, CThostFtdcQryMaxOrderVolumeField field)
    {
        BrokerId = field.BrokerId;
        InvestorId = field.InvestorId;
        InstrumentId = tradeVersion.PropertySelected(field.Reserve1, field.InstrumentId);
        Direction = field.Direction;
        OffsetFlag = field.OffsetFlag;
        HedgeFlag = field.HedgeFlag;
        MaxVolume = field.MaxVolume;
        ExchangeId = field.ExchangeId;
        InvestUnitId = field.InvestUnitId;
    }

    /// <summary>
    /// 获取映射字段
    /// </summary>
    /// <returns>CThostFtdcQryMaxOrderVolumeField</returns>
    public CThostFtdcQryMaxOrderVolumeField GetMapField()
    {
        return new CThostFtdcQryMaxOrderVolumeField
        {
            BrokerId = BrokerId,
            InvestorId = InvestorId,
            InstrumentId = InstrumentId,
            Reserve1 = InstrumentId,
            Direction = Direction,
            OffsetFlag = OffsetFlag,
            HedgeFlag = HedgeFlag,
            MaxVolume = MaxVolume,
            ExchangeId = ExchangeId,
            InvestUnitId = InvestUnitId
        };
    }
}
