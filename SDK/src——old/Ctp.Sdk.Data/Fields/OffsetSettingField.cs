using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 对冲设置
/// </summary>
public class OffsetSettingField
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
    /// 合约代码
    /// </summary>
    public string InstrumentId { get; set; } = string.Empty;
    /// <summary>
    /// 标的期货合约代码
    /// </summary>
    public string UnderlyingInstrId { get; set; } = string.Empty;
    /// <summary>
    /// 产品代码
    /// </summary>
    public string ProductId { get; set; } = string.Empty;
    /// <summary>
    /// 对冲类型
    /// </summary>
    public OffsetTypeType OffsetType { get; set; }
    /// <summary>
    /// 申请对冲的合约数量
    /// </summary>
    public int Volume { get; set; }
    /// <summary>
    /// 是否对冲
    /// </summary>
    public int IsOffset { get; set; }
    /// <summary>
    /// 请求编号
    /// </summary>
    public int RequestId { get; set; }
    /// <summary>
    /// 用户代码
    /// </summary>
    public string UserId { get; set; } = string.Empty;
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// IP地址
    /// </summary>
    public string IPAddress { get; set; } = string.Empty;
    /// <summary>
    /// Mac地址
    /// </summary>
    public string MacAddress { get; set; } = string.Empty;
    /// <summary>
    /// 交易所合约代码
    /// </summary>
    public string ExchangeInstId { get; set; } = string.Empty;
    /// <summary>
    /// 交易所期权系列号
    /// </summary>
    public string ExchangeSerialNo { get; set; } = string.Empty;
    /// <summary>
    /// 交易所产品代码
    /// </summary>
    public string ExchangeProductId { get; set; } = string.Empty;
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
    /// 对冲提交状态
    /// </summary>
    public OrderSubmitStatusType OrderSubmitStatus { get; set; }
    /// <summary>
    /// 交易日
    /// </summary>
    public string TradingDay { get; set; } = string.Empty;
    /// <summary>
    /// 结算编号
    /// </summary>
    public int SettlementId { get; set; }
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
    /// 对冲设置结果
    /// </summary>
    public ExecResultType ExecResult { get; set; }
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
    public int BrokerOffsetSettingSeq { get; set; }

    /// <summary>
    /// 默认构造函数
    /// </summary>
    public OffsetSettingField() { }
    /// <summary>
    /// 结构体转换构造函数
    /// </summary>
    /// <param name="field">CThostFtdcOffsetSettingField结构体</param>
    public OffsetSettingField(CThostFtdcOffsetSettingField field)
    {
        BrokerId = field.BrokerId;
        InvestorId = field.InvestorId;
        InstrumentId = field.InstrumentId;
        UnderlyingInstrId = field.UnderlyingInstrId;
        ProductId = field.ProductId;
        OffsetType = field.OffsetType;
        Volume = field.Volume;
        IsOffset = field.IsOffset;
        RequestId = field.RequestId;
        UserId = field.UserId;
        ExchangeId = field.ExchangeId;
        IPAddress = field.IPAddress;
        MacAddress = field.MacAddress;
        ExchangeInstId = field.ExchangeInstId;
        ExchangeSerialNo = field.ExchangeSerialNo;
        ExchangeProductId = field.ExchangeProductId;
        ParticipantId = field.ParticipantId;
        ClientId = field.ClientId;
        TraderId = field.TraderId;
        InstallId = field.InstallId;
        OrderSubmitStatus = field.OrderSubmitStatus;
        TradingDay = field.TradingDay;
        SettlementId = field.SettlementId;
        InsertDate = field.InsertDate;
        InsertTime = field.InsertTime;
        CancelTime = field.CancelTime;
        ExecResult = field.ExecResult;
        SequenceNo = field.SequenceNo;
        FrontId = field.FrontId;
        SessionId = field.SessionId;
        StatusMsg = field.StatusMsg;
        ActiveUserId = field.ActiveUserId;
        BrokerOffsetSettingSeq = field.BrokerOffsetSettingSeq;
    }

    /// <summary>
    /// 将当前对象转换为CThostFtdcOffsetSettingField对象
    /// </summary>
    /// <returns>转换后的CThostFtdcOffsetSettingField对象</returns>
    public CThostFtdcOffsetSettingField GetMapField()
    {
        return new CThostFtdcOffsetSettingField
        {
            BrokerId = BrokerId,
            InvestorId = InvestorId,
            InstrumentId = InstrumentId,
            UnderlyingInstrId = UnderlyingInstrId,
            ProductId = ProductId,
            OffsetType = OffsetType,
            Volume = Volume,
            IsOffset = IsOffset,
            RequestId = RequestId,
            UserId = UserId,
            ExchangeId = ExchangeId,
            IPAddress = IPAddress,
            MacAddress = MacAddress,
            ExchangeInstId = ExchangeInstId,
            ExchangeSerialNo = ExchangeSerialNo,
            ExchangeProductId = ExchangeProductId,
            ParticipantId = ParticipantId,
            ClientId = ClientId,
            TraderId = TraderId,
            InstallId = InstallId,
            OrderSubmitStatus = OrderSubmitStatus,
            TradingDay = TradingDay,
            SettlementId = SettlementId,
            InsertDate = InsertDate,
            InsertTime = InsertTime,
            CancelTime = CancelTime,
            ExecResult = ExecResult,
            SequenceNo = SequenceNo,
            FrontId = FrontId,
            SessionId = SessionId,
            StatusMsg = StatusMsg,
            ActiveUserId = ActiveUserId,
            BrokerOffsetSettingSeq = BrokerOffsetSettingSeq
        };
    }
} 