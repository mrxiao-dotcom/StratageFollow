using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 输入的执行宣告
/// </summary>
public class InputExecOrderField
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
    /// 执行宣告引用
    /// </summary>
    public string ExecOrderRef { get; set; } = string.Empty;
    /// <summary>
    /// 用户代码
    /// </summary>
    public string UserId { get; set; } = string.Empty;
    /// <summary>
    /// 数量
    /// </summary>
    public int Volume { get; set; }
    /// <summary>
    /// 请求编号
    /// </summary>
    public int RequestId { get; set; }
    /// <summary>
    /// 业务单元
    /// </summary>
    public string BusinessUnit { get; set; } = string.Empty;
    /// <summary>
    /// 开平标志
    /// </summary>
    public OffsetFlagType OffsetFlag { get; set; }
    /// <summary>
    /// 投机套保标志
    /// </summary>
    public HedgeFlagType HedgeFlag { get; set; }
    /// <summary>
    /// 执行类型
    /// </summary>
    public ActionTypeType ActionType { get; set; }
    /// <summary>
    /// 保留头寸申请的持仓方向
    /// </summary>
    public PosiDirectionType PosiDirection { get; set; }
    /// <summary>
    /// 期权行权后生成的头寸是否自动平仓
    /// </summary>
    public ExecOrderCloseFlagType CloseFlag { get; set; }
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 投资单元代码
    /// </summary>
    public string InvestUnitId { get; set; } = string.Empty;
    /// <summary>
    /// 资金账号
    /// </summary>
    public string AccountId { get; set; } = string.Empty;
    /// <summary>
    /// 币种代码
    /// </summary>
    public string CurrencyId { get; set; } = string.Empty;
    /// <summary>
    /// 交易编码
    /// </summary>
    public string ClientId { get; set; } = string.Empty;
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
    public InputExecOrderField()
    {
    }

    /// <summary>
    /// 从CThostFtdcInputExecOrderField创建InputExecOrderField实例
    /// </summary>
    /// <param name="tradeVersion"></param>
    /// <param name="field">CThostFtdcInputExecOrderField实例</param>
    public InputExecOrderField(TradeVersion tradeVersion, CThostFtdcInputExecOrderField field)
    {
        BrokerId = field.BrokerId;
        InvestorId = field.InvestorId;
        ExecOrderRef = field.ExecOrderRef;
        UserId = field.UserId;
        Volume = field.Volume;
        RequestId = field.RequestId;
        BusinessUnit = field.BusinessUnit;
        OffsetFlag = field.OffsetFlag;
        HedgeFlag = field.HedgeFlag;
        ActionType = field.ActionType;
        PosiDirection = field.PosiDirection;
        CloseFlag = field.CloseFlag;
        ExchangeId = field.ExchangeId;
        InvestUnitId = field.InvestUnitId;
        AccountId = field.AccountId;
        CurrencyId = field.CurrencyId;
        ClientId = field.ClientId;
        MacAddress = field.MacAddress;
        InstrumentId = tradeVersion.PropertySelected(field.Reserve1, field.InstrumentId);
        IPAddress = tradeVersion.PropertySelected(field.Reserve2, field.IPAddress);
    }

    /// <summary>
    /// 获取映射字段
    /// </summary>
    /// <returns>映射字段</returns>
    public CThostFtdcInputExecOrderField GetMapField()
    {
        return new CThostFtdcInputExecOrderField
        {
            BrokerId = BrokerId,
            InvestorId = InvestorId,
            ExecOrderRef = ExecOrderRef,
            UserId = UserId,
            Volume = Volume,
            RequestId = RequestId,
            BusinessUnit = BusinessUnit,
            OffsetFlag = OffsetFlag,
            HedgeFlag = HedgeFlag,
            ActionType = ActionType,
            PosiDirection = PosiDirection,
            CloseFlag = CloseFlag,
            ExchangeId = ExchangeId,
            InvestUnitId = InvestUnitId,
            AccountId = AccountId,
            CurrencyId = CurrencyId,
            ClientId = ClientId,
            MacAddress = MacAddress,
            InstrumentId = InstrumentId,
            IPAddress = IPAddress,
            Reserve1 = InstrumentId,
            Reserve2 = IPAddress
        };
    }
}
