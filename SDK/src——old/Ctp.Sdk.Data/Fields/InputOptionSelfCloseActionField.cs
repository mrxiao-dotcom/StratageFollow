using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 输入期权自对冲操作
/// </summary>
public class InputOptionSelfCloseActionField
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
    /// 期权自对冲操作引用
    /// </summary>
    public int OptionSelfCloseActionRef { get; set; }
    /// <summary>
    /// 期权自对冲引用
    /// </summary>
    public string OptionSelfCloseRef { get; set; } = string.Empty;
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
    /// 期权自对冲操作编号
    /// </summary>
    public string OptionSelfCloseSysId { get; set; } = string.Empty;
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
    public InputOptionSelfCloseActionField()
    {
    }

    /// <summary>
    /// 从CThostFtdcInputOptionSelfCloseActionField创建InputOptionSelfCloseActionField
    /// </summary>
    /// <param name="tradeVersion"></param>
    /// <param name="field">CThostFtdcInputOptionSelfCloseActionField</param>
    public InputOptionSelfCloseActionField(TradeVersion tradeVersion, CThostFtdcInputOptionSelfCloseActionField field)
    {
        BrokerId = field.BrokerId;
        InvestorId = field.InvestorId;
        OptionSelfCloseActionRef = field.OptionSelfCloseActionRef;
        OptionSelfCloseRef = field.OptionSelfCloseRef;
        RequestId = field.RequestId;
        FrontId = field.FrontId;
        SessionId = field.SessionId;
        ExchangeId = field.ExchangeId;
        OptionSelfCloseSysId = field.OptionSelfCloseSysId;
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
    public CThostFtdcInputOptionSelfCloseActionField GetMapField()
    {
        return new CThostFtdcInputOptionSelfCloseActionField
        {
            BrokerId = BrokerId,
            InvestorId = InvestorId,
            OptionSelfCloseActionRef = OptionSelfCloseActionRef,
            OptionSelfCloseRef = OptionSelfCloseRef,
            RequestId = RequestId,
            FrontId = FrontId,
            SessionId = SessionId,
            ExchangeId = ExchangeId,
            OptionSelfCloseSysId = OptionSelfCloseSysId,
            ActionFlag = ActionFlag,
            UserId = UserId,
            InvestUnitId = InvestUnitId,
            MacAddress = MacAddress,
            InstrumentId = InstrumentId,
            IPAddress = IPAddress,
            Reserve1 = InstrumentId,
            Reserve2 = IPAddress,
        };
    }
}
