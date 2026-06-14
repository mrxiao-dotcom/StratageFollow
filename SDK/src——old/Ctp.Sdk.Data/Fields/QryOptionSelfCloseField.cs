using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 期权自对冲查询
/// </summary>
public class QryOptionSelfCloseField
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
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 期权自对冲编号
    /// </summary>
    public string OptionSelfCloseSysId { get; set; } = string.Empty;
    /// <summary>
    /// 开始时间
    /// </summary>
    public string InsertTimeStart { get; set; } = string.Empty;
    /// <summary>
    /// 结束时间
    /// </summary>
    public string InsertTimeEnd { get; set; } = string.Empty;
    /// <summary>
    /// 合约代码
    /// </summary>
    public string InstrumentId { get; set; } = string.Empty;

    /// <summary>
    /// 映射字段
    /// </summary>
    /// <returns></returns>
    public CThostFtdcQryOptionSelfCloseField GetMapField()
    {
        return new CThostFtdcQryOptionSelfCloseField
        {
            BrokerId = BrokerId,
            InvestorId = InvestorId,
            InstrumentId = InstrumentId,
            ExchangeId = ExchangeId,
            OptionSelfCloseSysId = OptionSelfCloseSysId,
            InsertTimeStart = InsertTimeStart,
            InsertTimeEnd = InsertTimeEnd,
            Reserve1 = InstrumentId
        };
    }
}
