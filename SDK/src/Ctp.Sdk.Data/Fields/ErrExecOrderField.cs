using Ctp.Sdk.Data.Enums;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 错误执行宣告
/// </summary>
public class ErrExecOrderField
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
    /// 错误代码
    /// </summary>
    public int ErrorId { get; set; }
    /// <summary>
    /// 错误信息
    /// </summary>
    public string ErrorMsg { get; set; } = string.Empty;
    /// <summary>
    /// 合约代码
    /// </summary>
    public string InstrumentId { get; set; } = string.Empty;
    /// <summary>
    /// IP地址
    /// </summary>
    public string IPAddress { get; set; } = string.Empty;
}
