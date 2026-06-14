using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 输入的期权自对冲
/// </summary>
public class InputOptionSelfCloseField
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
    /// 期权自对冲引用
    /// </summary>
    public string OptionSelfCloseRef { get; set; } = string.Empty;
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
    /// 投机套保标志
    /// </summary>
    public HedgeFlagType HedgeFlag { get; set; }
    /// <summary>
    /// 期权行权的头寸是否自对冲
    /// </summary>
    public OptSelfCloseFlagType OptSelfCloseFlag { get; set; }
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
    public InputOptionSelfCloseField()
    {
    }

    /// <summary>
    /// 从CThostFtdcInputOptionSelfCloseField创建InputOptionSelfCloseField实例
    /// </summary>
    /// <param name="tradeVersion"></param>
    /// <param name="field">CThostFtdcInputOptionSelfCloseField实例</param>
    public InputOptionSelfCloseField(TradeVersion tradeVersion, CThostFtdcInputOptionSelfCloseField field)
    {
        BrokerId = field.BrokerId;
        InvestorId = field.InvestorId;
        OptionSelfCloseRef = field.OptionSelfCloseRef;
        UserId = field.UserId;
        Volume = field.Volume;
        RequestId = field.RequestId;
        BusinessUnit = field.BusinessUnit;
        HedgeFlag = field.HedgeFlag;
        OptSelfCloseFlag = field.OptSelfCloseFlag;
        ExchangeId = field.ExchangeId;
        InvestUnitId = field.InvestUnitId;
        AccountId = field.AccountId;
        CurrencyId = field.CurrencyId;
        ClientId = field.ClientId;
        MacAddress = field.MacAddress;
        InstrumentId = tradeVersion.PropertySelected(field.Reserve1, field.InstrumentId);
        IPAddress = tradeVersion.PropertySelected(field.Reserve1, field.IPAddress);
    }

    /// <summary>
    /// 获取映射字段
    /// </summary>
    /// <returns>映射字段</returns>
    public CThostFtdcInputOptionSelfCloseField GetMapField()
    {
        return new CThostFtdcInputOptionSelfCloseField
        {
            BrokerId = BrokerId,
            InvestorId = InvestorId,
            OptionSelfCloseRef = OptionSelfCloseRef,
            UserId = UserId,
            Volume = Volume,
            RequestId = RequestId,
            BusinessUnit = BusinessUnit,
            HedgeFlag = HedgeFlag,
            OptSelfCloseFlag = OptSelfCloseFlag,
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
