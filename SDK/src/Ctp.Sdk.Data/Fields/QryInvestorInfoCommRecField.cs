using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 投资者申报费阶梯收取记录查询
/// </summary>
public class QryInvestorInfoCommRecField
{
    ///<summary>
    ///投资者代码
    ///</summary>
    public string InvestorId { get; set; } = string.Empty;
    /// <summary>
    /// 商品代码
    /// </summary>
    public string InstrumentId { get; set; } = string.Empty;
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;

    /// <summary>
    /// 将当前对象转换为CThostFtdcQryInvestorInfoCommRecField对象
    /// </summary>
    /// <returns>转换后的CThostFtdcQryInvestorInfoCommRecField对象</returns>
    public CThostFtdcQryInvestorInfoCommRecField GetMapField()
    {
        return new CThostFtdcQryInvestorInfoCommRecField
        {
            InvestorId = InvestorId,
            InstrumentId = InstrumentId,
            BrokerId = BrokerId
        };
    }
} 