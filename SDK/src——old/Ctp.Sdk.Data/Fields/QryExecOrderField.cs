using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 执行宣告查询
/// </summary>
public class QryExecOrderField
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
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 执行宣告编号
    /// </summary>
    public string ExecOrderSysId { get; set; } = string.Empty;
    /// <summary>
    /// 开始时间
    /// </summary>
    public string InsertTimeStart { get; set; } = string.Empty;
    /// <summary>
    /// 结束时间
    /// </summary>
    public string InsertTimeEnd { get; set; } = string.Empty;

    /// <summary>
    /// 映射到CTP执行宣告查询结构体
    /// </summary>
    /// <returns>CTP执行宣告查询结构体</returns>
    public CThostFtdcQryExecOrderField GetMapField()
    {
        return new CThostFtdcQryExecOrderField
        {
            BrokerId = BrokerId,
            InvestorId = InvestorId,
            InstrumentId = InstrumentId,
            ExchangeId = ExchangeId,
            ExecOrderSysId = ExecOrderSysId,
            InsertTimeStart = InsertTimeStart,
            InsertTimeEnd = InsertTimeEnd
        };
    }
}
