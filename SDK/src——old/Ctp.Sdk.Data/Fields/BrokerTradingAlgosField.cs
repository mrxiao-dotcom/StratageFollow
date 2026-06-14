using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 经纪公司交易算法
/// </summary>
public class BrokerTradingAlgosField
{
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 持仓处理算法编号
    /// 1:基本
    /// 2:大连商品交易所
    /// 3:郑州商品交易所
    /// </summary>
    public HandlePositionAlgoIdType HandlePositionAlgoId { get; set; }
    /// <summary>
    /// 寻找保证金率算法编号
    /// 1:基本
    /// 2:大连商品交易所
    /// 3:郑州商品交易所
    /// </summary>
    public FindMarginRateAlgoIdType FindMarginRateAlgoId { get; set; }
    /// <summary>
    /// 资金处理算法编号
    /// 1:基本
    /// 2:大连商品交易所
    /// 3:郑州商品交易所
    /// </summary>
    public HandleTradingAccountAlgoIdType HandleTradingAccountAlgoId { get; set; }
    /// <summary>
    /// 合约代码
    /// </summary>
    public string InstrumentId { get; set; } = string.Empty;

    /// <summary>
    /// 默认构造函数
    /// </summary>
    public BrokerTradingAlgosField() { }

    /// <summary>
    /// 从CThostFtdcBrokerTradingAlgosField创建BrokerTradingAlgosField
    /// </summary>
    /// <param name="tradeVersion"></param>
    /// <param name="field">CThostFtdcBrokerTradingAlgosField</param>
    public BrokerTradingAlgosField(TradeVersion tradeVersion, CThostFtdcBrokerTradingAlgosField field)
    {
        BrokerId = field.BrokerId;
        ExchangeId = field.ExchangeId;
        HandlePositionAlgoId = field.HandlePositionAlgoId;
        FindMarginRateAlgoId = field.FindMarginRateAlgoId;
        HandleTradingAccountAlgoId = field.HandleTradingAccountAlgoId;
        InstrumentId = tradeVersion.PropertySelected(field.Reserve1, field.InstrumentId);
    }
}
