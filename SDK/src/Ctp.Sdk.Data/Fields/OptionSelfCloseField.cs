using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 期权自对冲
/// </summary>
public class OptionSelfCloseField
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
    /// 本地期权自对冲编号
    /// </summary>
    public string OptionSelfCloseLocalId { get; set; } = string.Empty;
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 会员代码
    /// </summary>
    public string ParticipantId { get; set; } = string.Empty;
    /// <summary>
    /// 客户代码
    /// </summary>
    public string ClientId { get; set; } = string.Empty;
    /// <summary>
    /// 交易所交易员代码
    /// </summary>
    public string TraderId { get; set; } = string.Empty;
    /// <summary>
    /// 安装编号
    /// </summary>
    public int InstallId { get; set; }
    /// <summary>
    /// 期权自对冲提交状态
    /// </summary>
    public OrderSubmitStatusType OrderSubmitStatus { get; set; }
    /// <summary>
    /// 报单提示序号
    /// </summary>
    public int NotifySequence { get; set; }
    /// <summary>
    /// 交易日
    /// </summary>
    public string TradingDay { get; set; } = string.Empty;
    /// <summary>
    /// 结算编号
    /// </summary>
    public int SettlementId { get; set; }
    /// <summary>
    /// 期权自对冲编号
    /// </summary>
    public string OptionSelfCloseSysId { get; set; } = string.Empty;
    /// <summary>
    /// 报单日期
    /// </summary>
    public string InsertDate { get; set; } = string.Empty;
    /// <summary>
    /// 插入时间
    /// </summary>
    public string InsertTime { get; set; } = string.Empty;
    /// <summary>
    /// 撤销时间
    /// </summary>
    public string CancelTime { get; set; } = string.Empty;
    /// <summary>
    /// 自对冲结果
    /// </summary>
    public ExecResultType ExecResult { get; set; }
    /// <summary>
    /// 结算会员编号
    /// </summary>
    public string ClearingPartId { get; set; } = string.Empty;
    /// <summary>
    /// 序号
    /// </summary>
    public int SequenceNo { get; set; }
    /// <summary>
    /// 前置编号
    /// </summary>
    public int FrontId { get; set; }
    /// <summary>
    /// 会话编号
    /// </summary>
    public int SessionId { get; set; }
    /// <summary>
    /// 用户端产品信息
    /// </summary>
    public string UserProductInfo { get; set; } = string.Empty;
    /// <summary>
    /// 状态信息
    /// </summary>
    public string StatusMsg { get; set; } = string.Empty;
    /// <summary>
    /// 操作用户代码
    /// </summary>
    public string ActiveUserId { get; set; } = string.Empty;
    /// <summary>
    /// 经纪公司报单编号
    /// </summary>
    public int BrokerOptionSelfCloseSeq { get; set; }
    /// <summary>
    /// 营业部编号
    /// </summary>
    public string BranchId { get; set; } = string.Empty;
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
    /// Mac地址
    /// </summary>
    public string MacAddress { get; set; } = string.Empty;
    /// <summary>
    /// 合约代码
    /// </summary>
    public string InstrumentId { get; set; } = string.Empty;
    /// <summary>
    /// 合约在交易所的代码
    /// </summary>
    public string ExchangeInstId { get; set; } = string.Empty;
    /// <summary>
    /// IP地址
    /// </summary>
    public string IPAddress { get; set; } = string.Empty;

    /// <summary>
    /// 初始化期权自对冲实例
    /// </summary>
    public OptionSelfCloseField()
    {
    }

    /// <summary>
    /// 从CThostFtdcOptionSelfCloseField创建期权自对冲实例
    /// </summary>
    /// <param name="tradeVersion"></param>
    /// <param name="optionSelfClose">CTP期权自对冲数据</param>
    public OptionSelfCloseField(TradeVersion tradeVersion, CThostFtdcOptionSelfCloseField optionSelfClose)
    {
        BrokerId = optionSelfClose.BrokerId;
        InvestorId = optionSelfClose.InvestorId;
        OptionSelfCloseRef = optionSelfClose.OptionSelfCloseRef;
        UserId = optionSelfClose.UserId;
        Volume = optionSelfClose.Volume;
        RequestId = optionSelfClose.RequestId;
        BusinessUnit = optionSelfClose.BusinessUnit;
        HedgeFlag = optionSelfClose.HedgeFlag;
        OptSelfCloseFlag = optionSelfClose.OptSelfCloseFlag;
        OptionSelfCloseLocalId = optionSelfClose.OptionSelfCloseLocalId;
        ExchangeId = optionSelfClose.ExchangeId;
        ParticipantId = optionSelfClose.ParticipantId;
        ClientId = optionSelfClose.ClientId;
        TraderId = optionSelfClose.TraderId;
        InstallId = optionSelfClose.InstallId;
        OrderSubmitStatus = optionSelfClose.OrderSubmitStatus;
        NotifySequence = optionSelfClose.NotifySequence;
        TradingDay = optionSelfClose.TradingDay;
        SettlementId = optionSelfClose.SettlementId;
        OptionSelfCloseSysId = optionSelfClose.OptionSelfCloseSysId;
        InsertDate = optionSelfClose.InsertDate;
        InsertTime = optionSelfClose.InsertTime;
        CancelTime = optionSelfClose.CancelTime;
        ExecResult = optionSelfClose.ExecResult;
        ClearingPartId = optionSelfClose.ClearingPartId;
        SequenceNo = optionSelfClose.SequenceNo;
        FrontId = optionSelfClose.FrontId;
        SessionId = optionSelfClose.SessionId;
        UserProductInfo = optionSelfClose.UserProductInfo;
        StatusMsg = optionSelfClose.StatusMsg.BytesToString();
        ActiveUserId = optionSelfClose.ActiveUserId;
        BrokerOptionSelfCloseSeq = optionSelfClose.BrokerOptionSelfCloseSeq;
        BranchId = optionSelfClose.BranchId;
        InvestUnitId = optionSelfClose.InvestUnitId;
        AccountId = optionSelfClose.AccountId;
        CurrencyId = optionSelfClose.CurrencyId;
        MacAddress = optionSelfClose.MacAddress;
        InstrumentId = tradeVersion.PropertySelected(optionSelfClose.Reserve1, optionSelfClose.InstrumentId);
        ExchangeInstId = tradeVersion.PropertySelected(optionSelfClose.Reserve2, optionSelfClose.ExchangeInstId);
        IPAddress = tradeVersion.PropertySelected(optionSelfClose.Reserve3, optionSelfClose.IPAddress);
    }
}
