using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 执行宣告
/// </summary>
public class ExecOrderField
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
    ///<summary>
    ///期权行权后是否保留期货头寸的标记,该字段已废弃
    ///</summary>
    public ExecOrderPositionFlagType ReservePositionFlag { get; set; }
    /// <summary>
    /// 期权行权后生成的头寸是否自动平仓
    /// </summary>
    public ExecOrderCloseFlagType CloseFlag { get; set; }
    /// <summary>
    /// 本地执行宣告编号
    /// </summary>
    public string ExecOrderLocalId { get; set; } = string.Empty;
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
    /// 执行宣告提交状态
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
    /// 执行宣告编号
    /// </summary>
    public string ExecOrderSysId { get; set; } = string.Empty;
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
    /// 执行结果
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
    public int BrokerExecOrderSeq { get; set; }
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
    /// 构造函数
    /// </summary>
    public ExecOrderField() { }

    /// <summary>
    /// 构造函数，根据交易版本从CThostFtdcExecOrderField映射数据
    /// </summary>
    /// <param name="tradeVersion">交易API版本</param>
    /// <param name="execOrder">CTP执行宣告数据</param>
    public ExecOrderField(TradeVersion tradeVersion, CThostFtdcExecOrderField execOrder)
    {
        BrokerId = execOrder.BrokerId;
        InvestorId = execOrder.InvestorId;
        ExecOrderRef = execOrder.ExecOrderRef;
        UserId = execOrder.UserId;
        Volume = execOrder.Volume;
        RequestId = execOrder.RequestId;
        BusinessUnit = execOrder.BusinessUnit;
        OffsetFlag = execOrder.OffsetFlag;
        HedgeFlag = execOrder.HedgeFlag;
        ActionType = execOrder.ActionType;
        PosiDirection = execOrder.PosiDirection;
        ReservePositionFlag = execOrder.ReservePositionFlag;
        CloseFlag = execOrder.CloseFlag;
        ExecOrderLocalId = execOrder.ExecOrderLocalId;
        ExchangeId = execOrder.ExchangeId;
        ParticipantId = execOrder.ParticipantId;
        ClientId = execOrder.ClientId;
        TraderId = execOrder.TraderId;
        InstallId = execOrder.InstallId;
        OrderSubmitStatus = execOrder.OrderSubmitStatus;
        NotifySequence = execOrder.NotifySequence;
        TradingDay = execOrder.TradingDay;
        SettlementId = execOrder.SettlementId;
        ExecOrderSysId = execOrder.ExecOrderSysId;
        InsertDate = execOrder.InsertDate;
        InsertTime = execOrder.InsertTime;
        CancelTime = execOrder.CancelTime;
        ExecResult = execOrder.ExecResult;
        ClearingPartId = execOrder.ClearingPartId;
        SequenceNo = execOrder.SequenceNo;
        FrontId = execOrder.FrontId;
        SessionId = execOrder.SessionId;
        UserProductInfo = execOrder.UserProductInfo;
        StatusMsg = execOrder.StatusMsg.BytesToString();
        ActiveUserId = execOrder.ActiveUserId;
        BrokerExecOrderSeq = execOrder.BrokerExecOrderSeq;
        BranchId = execOrder.BranchId;
        InvestUnitId = execOrder.InvestUnitId;
        AccountId = execOrder.AccountId;
        CurrencyId = execOrder.CurrencyId;
        MacAddress = execOrder.MacAddress;
        InstrumentId = tradeVersion.PropertySelected(execOrder.Reserve1, execOrder.InstrumentId);
        ExchangeInstId = tradeVersion.PropertySelected(execOrder.Reserve2, execOrder.ExchangeInstId);
        IPAddress = tradeVersion.PropertySelected(execOrder.Reserve3, execOrder.IPAddress);
    }
}
