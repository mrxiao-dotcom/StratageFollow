using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 输入执行宣告操作
/// </summary>
public class InputExecOrderActionField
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
    /// 执行宣告操作引用
    /// </summary>
    public int ExecOrderActionRef { get; set; }
    /// <summary>
    /// 执行宣告引用
    /// </summary>
    public string ExecOrderRef { get; set; } = string.Empty;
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
    /// 执行宣告操作编号
    /// </summary>
    public string ExecOrderSysId { get; set; } = string.Empty;
    /// <summary>
    /// 操作标志
    /// </summary>
    public ActionFlagType ActionFlag { get; set; }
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
    public InputExecOrderActionField()
    {
    }

    /// <summary>
    /// 从CThostFtdcInputExecOrderActionField创建InputExecOrderActionField
    /// </summary>
    /// <param name="tradeVersion"></param>
    /// <param name="field">CThostFtdcInputExecOrderActionField</param>
    public InputExecOrderActionField(TradeVersion tradeVersion, CThostFtdcInputExecOrderActionField field)
    {
        BrokerId = field.BrokerId;
        InvestorId = field.InvestorId;
        ExecOrderActionRef = field.ExecOrderActionRef;
        ExecOrderRef = field.ExecOrderRef;
        RequestId = field.RequestId;
        FrontId = field.FrontId;
        SessionId = field.SessionId;
        ExchangeId = field.ExchangeId;
        ExecOrderSysId = field.ExecOrderSysId;
        ActionFlag = field.ActionFlag;
        UserId = field.UserId;
        InvestUnitId = field.InvestUnitId;
        MacAddress = field.MacAddress;
        InstrumentId = tradeVersion.PropertySelected(field.Reserve1, field.InstrumentId);
        IPAddress = tradeVersion.PropertySelected(field.Reserve2, field.IPAddress);
    }

    /// <summary>
    /// 获取映射字段
    /// </summary>
    /// <returns>映射字段</returns>
    public CThostFtdcInputExecOrderActionField GetMapField()
    {
        return new CThostFtdcInputExecOrderActionField
        {
            BrokerId = BrokerId,
            InvestorId = InvestorId,
            ExecOrderActionRef = ExecOrderActionRef,
            ExecOrderRef = ExecOrderRef,
            RequestId = RequestId,
            FrontId = FrontId,
            SessionId = SessionId,
            ExchangeId = ExchangeId,
            ExecOrderSysId = ExecOrderSysId,
            ActionFlag = ActionFlag,
            UserId = UserId,
            InvestUnitId = InvestUnitId,
            MacAddress = MacAddress,
            InstrumentId = InstrumentId,
            IPAddress = IPAddress,
            Reserve1 = InstrumentId,
            Reserve2 = IPAddress
        };
    }

}
