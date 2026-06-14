using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 输入批量报单操作
/// </summary>
public class InputBatchOrderActionField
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
    /// 报单操作引用
    /// </summary>
    public int OrderActionRef { get; set; }
    /// <summary>
    /// 请求编号
    /// </summary>
    public int RequestId { get; set; }
    /// <summary>
    /// 前置编号
    /// </summary>
    public int FrontId { get; set; }
    /// <summary>
    /// 会话编号
    /// </summary>
    public int SessionId { get; set; }
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 用户代码
    /// </summary>
    public string UserId { get; set; } = string.Empty;
    /// <summary>
    /// 投资单元代码
    /// </summary>
    public string InvestUnitId { get; set; } = string.Empty;
    /// <summary>
    /// Mac地址
    /// </summary>
    public string MacAddress { get; set; } = string.Empty;
    /// <summary>
    /// IP地址
    /// </summary>
    public string IPAddress { get; set; } = string.Empty;

    /// <summary>
    /// 获取映射字段
    /// </summary>
    /// <returns>映射字段</returns>
    /// <summary>
    /// 默认构造函数
    /// </summary>
    public InputBatchOrderActionField()
    {
    }

    /// <summary>
    /// 从CThostFtdcInputBatchOrderActionField创建InputBatchOrderActionField
    /// </summary>
    /// <param name="tradeVersion">交易版本</param>
    /// <param name="field">CThostFtdcInputBatchOrderActionField</param>
    public InputBatchOrderActionField(TradeVersion tradeVersion, CThostFtdcInputBatchOrderActionField field)
    {
        BrokerId = field.BrokerId;
        InvestorId = field.InvestorId;
        OrderActionRef = field.OrderActionRef;
        RequestId = field.RequestId;
        FrontId = field.FrontId;
        SessionId = field.SessionId;
        ExchangeId = field.ExchangeId;
        UserId = field.UserId;
        InvestUnitId = field.InvestUnitId;
        MacAddress = field.MacAddress;
        IPAddress = tradeVersion.PropertySelected(field.Reserve1, field.IPAddress);
    }

    /// <summary>
    /// 获取映射字段
    /// </summary>
    /// <returns>映射字段</returns>
    public CThostFtdcInputBatchOrderActionField GetMapField()
    {
        return new CThostFtdcInputBatchOrderActionField
        {
            BrokerId = BrokerId,
            InvestorId = InvestorId,
            OrderActionRef = OrderActionRef,
            RequestId = RequestId,
            FrontId = FrontId,
            SessionId = SessionId,
            ExchangeId = ExchangeId,
            UserId = UserId,
            InvestUnitId = InvestUnitId,
            MacAddress = MacAddress,
            IPAddress = IPAddress,
            Reserve1 = IPAddress
        };
    }
}
