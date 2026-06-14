using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 输入的询价
/// </summary>
public class InputForQuoteField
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
    /// 询价引用
    /// </summary>
    public string ForQuoteRef { get; set; } = string.Empty;
    /// <summary>
    /// 用户代码
    /// </summary>
    public string UserId { get; set; } = string.Empty;
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 投资单元代码
    /// </summary>
    public string InvestUnitId { get; set; } = string.Empty;
    /// <summary>
    /// Mac地址
    /// </summary>
    public string MacAddress { get; set; } = string.Empty;
    /// <summary>
    /// 合约代码
    /// </summary>
    public string InstrumentId { get; set; } = string.Empty;
    /// <summary>
    /// IP地址
    /// </summary>
    public string IPAddress { get; set; } = string.Empty;

    /// <summary>
    /// 默认构造函数
    /// </summary>
    public InputForQuoteField()
    {
    }

    /// <summary>
    /// 从CThostFtdcInputForQuoteField创建InputForQuoteField
    /// </summary>
    /// <param name="tradeVersion">交易版本</param>
    /// <param name="field">CThostFtdcInputForQuoteField</param>
    public InputForQuoteField(TradeVersion tradeVersion, CThostFtdcInputForQuoteField field)
    {
        BrokerId = field.BrokerId;
        InvestorId = field.InvestorId;
        ForQuoteRef = field.ForQuoteRef;
        UserId = field.UserId;
        ExchangeId = field.ExchangeId;
        InvestUnitId = field.InvestUnitId;
        MacAddress = field.MacAddress;
        InstrumentId = tradeVersion.PropertySelected(field.Reserve1, field.InstrumentId);
        IPAddress = tradeVersion.PropertySelected(field.Reserve2, field.IPAddress);
    }

    /// <summary>
    /// 将当前对象映射为CThostFtdc结构体
    /// </summary>
    /// <returns>映射后的结构体</returns>
    public CThostFtdcInputForQuoteField GetMapField()
    {
        return new CThostFtdcInputForQuoteField
        {
            BrokerId = BrokerId,
            InvestorId = InvestorId,
            ForQuoteRef = ForQuoteRef,
            UserId = UserId,
            ExchangeId = ExchangeId,
            InvestUnitId = InvestUnitId,
            MacAddress = MacAddress,
            InstrumentId = InstrumentId,
            IPAddress = IPAddress,
            Reserve1 = InstrumentId,
            Reserve2 = IPAddress,
        };
    }
}
