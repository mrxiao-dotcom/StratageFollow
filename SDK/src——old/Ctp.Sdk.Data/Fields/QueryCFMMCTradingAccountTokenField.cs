using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 查询监控中心用户令牌
/// </summary>
public class QueryCFMMCTradingAccountTokenField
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
    /// 投资单元代码
    /// </summary>
    public string InvestUnitId { get; set; } = string.Empty;

    /// <summary>
    /// 构造函数
    /// </summary>
    public QueryCFMMCTradingAccountTokenField() { }

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="field"></param>
    public QueryCFMMCTradingAccountTokenField(CThostFtdcQueryCFMMCTradingAccountTokenField field)
    {
        BrokerId = field.BrokerId;
        InvestorId = field.InvestorId;
        InvestUnitId = field.InvestUnitId;
    }

    /// <summary>
    /// 获取映射字段
    /// </summary>
    /// <returns></returns>
    public CThostFtdcQueryCFMMCTradingAccountTokenField GetMapField()
    {
        return new CThostFtdcQueryCFMMCTradingAccountTokenField
        {
            BrokerId = BrokerId,
            InvestorId = InvestorId,
            InvestUnitId = InvestUnitId
        };
    }
}
