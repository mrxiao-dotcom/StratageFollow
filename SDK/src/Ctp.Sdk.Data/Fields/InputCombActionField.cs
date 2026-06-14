using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 输入的申请组合
/// </summary>
public class InputCombActionField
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
    /// 组合引用
    /// </summary>
    public string CombActionRef { get; set; } = string.Empty;
    /// <summary>
    /// 用户代码
    /// </summary>
    public string UserId { get; set; } = string.Empty;
    /// <summary>
    /// 买卖方向
    /// </summary>
    public DirectionType Direction { get; set; }
    /// <summary>
    /// 数量
    /// </summary>
    public int Volume { get; set; }
    /// <summary>
    /// 组合指令方向
    /// </summary>
    public CombDirectionType CombDirection { get; set; }
    /// <summary>
    /// 投机套保标志
    /// </summary>
    public HedgeFlagType HedgeFlag { get; set; }
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// Mac地址
    /// </summary>
    public string MacAddress { get; set; } = string.Empty;
    /// <summary>
    /// 投资单元代码
    /// </summary>
    public string InvestUnitId { get; set; } = string.Empty;
    /// <summary>
    /// 前置编号
    /// </summary>
    public int FrontId { get; set; }
    /// <summary>
    /// 会话编号
    /// </summary>
    public int SessionId { get; set; }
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
    public InputCombActionField()
    {
    }

    /// <summary>
    /// 从CThostFtdcInputCombActionField创建InputCombActionField实例
    /// </summary>
    /// <param name="tradeVersion"></param>
    /// <param name="field">CThostFtdcInputCombActionField实例</param>
    public InputCombActionField(TradeVersion tradeVersion, CThostFtdcInputCombActionField field)
    {
        BrokerId = field.BrokerId;
        InvestorId = field.InvestorId;
        CombActionRef = field.CombActionRef;
        UserId = field.UserId;
        Direction = field.Direction;
        Volume = field.Volume;
        CombDirection = field.CombDirection;
        HedgeFlag = field.HedgeFlag;
        ExchangeId = field.ExchangeId;
        MacAddress = field.MacAddress;
        InvestUnitId = field.InvestUnitId;
        FrontId = field.FrontId;
        SessionId = field.SessionId;
        InstrumentId = tradeVersion.PropertySelected(field.Reserve1, field.InstrumentId);
        IPAddress = tradeVersion.PropertySelected(field.Reserve1, field.IPAddress);
    }

    /// <summary>
    /// 获取映射字段
    /// </summary>
    /// <returns>映射字段</returns>
    public CThostFtdcInputCombActionField GetMapField()
    {
        return new CThostFtdcInputCombActionField
        {
            BrokerId = BrokerId,
            InvestorId = InvestorId,
            CombActionRef = CombActionRef,
            UserId = UserId,
            Direction = Direction,
            Volume = Volume,
            CombDirection = CombDirection,
            HedgeFlag = HedgeFlag,
            ExchangeId = ExchangeId,
            MacAddress = MacAddress,
            InvestUnitId = InvestUnitId,
            FrontId = FrontId,
            SessionId = SessionId,
            InstrumentId = InstrumentId,
            IPAddress = IPAddress,
            Reserve1 = InstrumentId,
            Reserve2 = IPAddress
        };
    }
}
